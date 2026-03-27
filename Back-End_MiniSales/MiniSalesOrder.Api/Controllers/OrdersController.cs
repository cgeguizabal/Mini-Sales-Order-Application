using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSalesOrder.Api.Data;
using MiniSalesOrder.Api.DTOs;
using MiniSalesOrder.Api.Models;

namespace MiniSalesOrder.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private const decimal TaxRate = 0.08m;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrderDto>>> GetAll([FromQuery] string? status)
        {
            var query = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, true, out var parsedStatus))
                query = query.Where(o => o.Status == parsedStatus);

            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerId = o.CustomerId,
                    CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                    Status = o.Status.ToString(),
                    SubTotal = o.SubTotal,
                    Tax = o.Tax,
                    Total = o.Total,
                    Notes = o.Notes,
                    OrderDate = o.OrderDate,
                    Items = o.OrderItems.Select(i => new OrderItemDto
                    {
                        Id = i.Id,
                        ProductId = i.ProductId,
                        ProductName = i.Product.Name,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        LineTotal = i.LineTotal
                    }).ToList()
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                .Include(o => o.StatusHistory)
                .Include(o => o.ShippingDetail)
                .Include(o => o.Invoice)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            return Ok(MapToDto(order));
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                return BadRequest(new { message = "Order must contain at least one item" });

            var customer = await _context.Customers.FindAsync(dto.CustomerId);
            if (customer == null)
                return BadRequest(new { message = "Customer not found" });

            var productIds = dto.Items.Select(i => i.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            if (products.Count != productIds.Distinct().Count())
                return BadRequest(new { message = "One or more products not found" });

            var order = new Order
            {
                OrderNumber = GenerateOrderNumber(),
                CustomerId = dto.CustomerId,
                Status = OrderStatus.Pending,
                Notes = dto.Notes,
                OrderDate = DateTime.UtcNow
            };

            decimal subTotal = 0;
            foreach (var itemDto in dto.Items)
            {
                var product = products[itemDto.ProductId];
                if (itemDto.Quantity <= 0)
                    return BadRequest(new { message = $"Invalid quantity for product {product.Name}" });
                if (product.StockQuantity < itemDto.Quantity)
                    return BadRequest(new { message = $"Insufficient stock for {product.Name}. Available: {product.StockQuantity}" });

                var lineTotal = product.Price * itemDto.Quantity;
                subTotal += lineTotal;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = product.Price,
                    LineTotal = lineTotal
                });

                product.StockQuantity -= itemDto.Quantity;
            }

            order.SubTotal = subTotal;
            order.Tax = Math.Round(subTotal * TaxRate, 2);
            order.Total = order.SubTotal + order.Tax;

            order.StatusHistory.Add(new OrderStatusHistory
            {
                FromStatus = OrderStatus.Pending,
                ToStatus = OrderStatus.Pending,
                ChangedBy = "System",
                Notes = "Order created"
            });

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Reload with navigation properties
            var created = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                .Include(o => o.StatusHistory)
                .FirstAsync(o => o.Id == order.Id);

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, MapToDto(created));
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<OrderDto>> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            if (!Enum.TryParse<OrderStatus>(dto.Status, true, out var newStatus))
                return BadRequest(new { message = "Invalid status" });

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                .Include(o => o.StatusHistory)
                .Include(o => o.ShippingDetail)
                .Include(o => o.Invoice)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            if (!IsValidTransition(order.Status, newStatus))
                return BadRequest(new { message = $"Cannot transition from {order.Status} to {newStatus}" });

            var oldStatus = order.Status;
            order.Status = newStatus;
            order.UpdatedAt = DateTime.UtcNow;

            order.StatusHistory.Add(new OrderStatusHistory
            {
                FromStatus = oldStatus,
                ToStatus = newStatus,
                ChangedBy = string.IsNullOrEmpty(dto.ChangedBy) ? "User" : dto.ChangedBy,
                Notes = dto.Notes
            });

            await _context.SaveChangesAsync();
            return Ok(MapToDto(order));
        }

        [HttpPost("{id}/shipping")]
        public async Task<ActionResult<OrderDto>> AddShipping(int id, [FromBody] CreateShippingDto dto)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                .Include(o => o.StatusHistory)
                .Include(o => o.ShippingDetail)
                .Include(o => o.Invoice)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            if (order.Status != OrderStatus.Processing && order.Status != OrderStatus.Shipped)
                return BadRequest(new { message = "Order must be in Processing status to add shipping" });

            order.ShippingDetail = new ShippingDetail
            {
                Carrier = dto.Carrier,
                TrackingNumber = dto.TrackingNumber,
                ShippingAddress = dto.ShippingAddress,
                City = dto.City,
                State = dto.State,
                ZipCode = dto.ZipCode,
                ShippedDate = DateTime.UtcNow,
                EstimatedDelivery = dto.EstimatedDelivery
            };

            if (order.Status == OrderStatus.Processing)
            {
                order.Status = OrderStatus.Shipped;
                order.UpdatedAt = DateTime.UtcNow;
                order.StatusHistory.Add(new OrderStatusHistory
                {
                    FromStatus = OrderStatus.Processing,
                    ToStatus = OrderStatus.Shipped,
                    ChangedBy = "System",
                    Notes = "Shipping details added"
                });
            }

            await _context.SaveChangesAsync();
            return Ok(MapToDto(order));
        }

        [HttpPost("{id}/invoice")]
        public async Task<ActionResult<OrderDto>> CreateInvoice(int id, [FromBody] CreateInvoiceDto dto)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                .Include(o => o.StatusHistory)
                .Include(o => o.ShippingDetail)
                .Include(o => o.Invoice)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            if (order.Status != OrderStatus.Shipped)
                return BadRequest(new { message = "Order must be in Shipped status to create an invoice" });

            if (order.Invoice != null)
                return BadRequest(new { message = "Invoice already exists for this order" });

            order.Invoice = new Invoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{order.Id:D5}",
                SubTotal = order.SubTotal,
                Tax = order.Tax,
                Total = order.Total,
                DueDate = dto.DueDate ?? DateTime.UtcNow.AddDays(30)
            };

            order.Status = OrderStatus.Invoiced;
            order.UpdatedAt = DateTime.UtcNow;
            order.StatusHistory.Add(new OrderStatusHistory
            {
                FromStatus = OrderStatus.Shipped,
                ToStatus = OrderStatus.Invoiced,
                ChangedBy = "System",
                Notes = "Invoice created"
            });

            await _context.SaveChangesAsync();
            return Ok(MapToDto(order));
        }

        [HttpPut("{id}/invoice/pay")]
        public async Task<ActionResult<OrderDto>> MarkInvoicePaid(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                .Include(o => o.StatusHistory)
                .Include(o => o.ShippingDetail)
                .Include(o => o.Invoice)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            if (order.Invoice == null)
                return BadRequest(new { message = "No invoice exists for this order" });

            if (order.Invoice.IsPaid)
                return BadRequest(new { message = "Invoice is already paid" });

            order.Invoice.IsPaid = true;
            order.Invoice.PaidDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(MapToDto(order));
        }

        private static bool IsValidTransition(OrderStatus from, OrderStatus to)
        {
            return (from, to) switch
            {
                (OrderStatus.Pending, OrderStatus.Processing) => true,
                (OrderStatus.Processing, OrderStatus.Shipped) => true,
                (OrderStatus.Shipped, OrderStatus.Invoiced) => true,
                (OrderStatus.Invoiced, OrderStatus.Completed) => true,
                (OrderStatus.Pending, OrderStatus.Cancelled) => true,
                (OrderStatus.Processing, OrderStatus.Cancelled) => true,
                _ => false
            };
        }

        private static string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }

        private static OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer.FirstName + " " + order.Customer.LastName,
                Status = order.Status.ToString(),
                SubTotal = order.SubTotal,
                Tax = order.Tax,
                Total = order.Total,
                Notes = order.Notes,
                OrderDate = order.OrderDate,
                Items = order.OrderItems.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductName = i.Product.Name,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList(),
                StatusHistory = order.StatusHistory
                    .OrderByDescending(h => h.ChangedAt)
                    .Select(h => new OrderStatusHistoryDto
                    {
                        Id = h.Id,
                        FromStatus = h.FromStatus.ToString(),
                        ToStatus = h.ToStatus.ToString(),
                        ChangedBy = h.ChangedBy,
                        Notes = h.Notes,
                        ChangedAt = h.ChangedAt
                    }).ToList(),
                ShippingDetail = order.ShippingDetail == null ? null : new ShippingDetailDto
                {
                    Id = order.ShippingDetail.Id,
                    OrderId = order.ShippingDetail.OrderId,
                    Carrier = order.ShippingDetail.Carrier,
                    TrackingNumber = order.ShippingDetail.TrackingNumber,
                    ShippingAddress = order.ShippingDetail.ShippingAddress,
                    City = order.ShippingDetail.City,
                    State = order.ShippingDetail.State,
                    ZipCode = order.ShippingDetail.ZipCode,
                    ShippedDate = order.ShippingDetail.ShippedDate,
                    EstimatedDelivery = order.ShippingDetail.EstimatedDelivery,
                    ActualDelivery = order.ShippingDetail.ActualDelivery
                },
                Invoice = order.Invoice == null ? null : new InvoiceDto
                {
                    Id = order.Invoice.Id,
                    OrderId = order.Invoice.OrderId,
                    InvoiceNumber = order.Invoice.InvoiceNumber,
                    SubTotal = order.Invoice.SubTotal,
                    Tax = order.Invoice.Tax,
                    Total = order.Invoice.Total,
                    InvoiceDate = order.Invoice.InvoiceDate,
                    DueDate = order.Invoice.DueDate,
                    PaidDate = order.Invoice.PaidDate,
                    IsPaid = order.Invoice.IsPaid
                }
            };
        }
    }
}
