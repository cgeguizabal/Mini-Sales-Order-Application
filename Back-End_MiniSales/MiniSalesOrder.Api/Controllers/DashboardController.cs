using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSalesOrder.Api.Data;
using MiniSalesOrder.Api.DTOs;
using MiniSalesOrder.Api.Models;

namespace MiniSalesOrder.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<DashboardDto>> Get()
        {
            var orders = await _context.Orders.ToListAsync();

            return Ok(new DashboardDto
            {
                TotalOrders = orders.Count,
                PendingOrders = orders.Count(o => o.Status == OrderStatus.Pending),
                ProcessingOrders = orders.Count(o => o.Status == OrderStatus.Processing),
                ShippedOrders = orders.Count(o => o.Status == OrderStatus.Shipped),
                InvoicedOrders = orders.Count(o => o.Status == OrderStatus.Invoiced),
                CompletedOrders = orders.Count(o => o.Status == OrderStatus.Completed),
                TotalRevenue = orders.Where(o => o.Status == OrderStatus.Completed || o.Status == OrderStatus.Invoiced).Sum(o => o.Total),
                TotalCustomers = await _context.Customers.CountAsync(),
                TotalProducts = await _context.Products.CountAsync()
            });
        }
    }
}
