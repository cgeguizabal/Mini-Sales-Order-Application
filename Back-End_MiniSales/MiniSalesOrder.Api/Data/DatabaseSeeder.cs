using Microsoft.EntityFrameworkCore;
using MiniSalesOrder.Api.Models;

namespace MiniSalesOrder.Api.Data
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (await context.Categories.AnyAsync())
                return;

            var categories = GetCategories();
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();

            var products = GetProducts(categories);
            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            var customers = GetCustomers();
            context.Customers.AddRange(customers);
            await context.SaveChangesAsync();
        }

        private static List<Category> GetCategories()
        {
            return new List<Category>
            {
                new() { Name = "Laptops & Notebooks", Description = "Portable computers for work and gaming" },
                new() { Name = "Smartphones & Tablets", Description = "Mobile devices and tablets" },
                new() { Name = "Computer Components", Description = "Hardware components for building PCs" },
                new() { Name = "Networking Equipment", Description = "Routers, switches, and networking gear" },
                new() { Name = "Peripherals & Accessories", Description = "Keyboards, mice, monitors, and more" },
                new() { Name = "Storage & Memory", Description = "SSDs, HDDs, RAM, and flash storage" }
            };
        }

        private static List<Product> GetProducts(List<Category> categories)
        {
            var laptops = categories.First(c => c.Name == "Laptops & Notebooks");
            var smartphones = categories.First(c => c.Name == "Smartphones & Tablets");
            var components = categories.First(c => c.Name == "Computer Components");
            var networking = categories.First(c => c.Name == "Networking Equipment");
            var peripherals = categories.First(c => c.Name == "Peripherals & Accessories");
            var storage = categories.First(c => c.Name == "Storage & Memory");

            return new List<Product>
            {
                // Laptops & Notebooks (15)
                new() { Name = "ProBook Ultra 15", Description = "15.6\" business laptop with Intel i7, 16GB RAM, 512GB SSD", Price = 1299.99m, StockQuantity = 50, Sku = "LAP-001", Category = laptops },
                new() { Name = "GamerX Titan 17", Description = "17.3\" gaming laptop with RTX 4080, 32GB RAM, 1TB SSD", Price = 2499.99m, StockQuantity = 30, Sku = "LAP-002", Category = laptops },
                new() { Name = "SlimBook Air 13", Description = "Ultra-thin 13.3\" laptop, 8GB RAM, 256GB SSD", Price = 899.99m, StockQuantity = 75, Sku = "LAP-003", Category = laptops },
                new() { Name = "WorkStation Pro 16", Description = "16\" workstation with Xeon processor, 64GB RAM, 2TB SSD", Price = 3499.99m, StockQuantity = 20, Sku = "LAP-004", Category = laptops },
                new() { Name = "ChromeBook Lite 14", Description = "14\" Chromebook for everyday tasks, 4GB RAM, 64GB eMMC", Price = 349.99m, StockQuantity = 100, Sku = "LAP-005", Category = laptops },
                new() { Name = "DevBook Code 15", Description = "15.6\" developer laptop, Ryzen 9, 32GB RAM, 1TB NVMe", Price = 1899.99m, StockQuantity = 40, Sku = "LAP-006", Category = laptops },
                new() { Name = "UltraNote Flex 14", Description = "14\" 2-in-1 convertible with touchscreen, 16GB RAM", Price = 1199.99m, StockQuantity = 55, Sku = "LAP-007", Category = laptops },
                new() { Name = "BudgetBook Essential 15", Description = "Affordable 15.6\" laptop, Intel i3, 8GB RAM, 256GB SSD", Price = 499.99m, StockQuantity = 120, Sku = "LAP-008", Category = laptops },
                new() { Name = "CreatorBook Studio 16", Description = "16\" creator laptop with OLED display, 32GB RAM, RTX 4070", Price = 2799.99m, StockQuantity = 25, Sku = "LAP-009", Category = laptops },
                new() { Name = "TravelMate Compact 12", Description = "Compact 12.5\" travel laptop, ultra-light, 10hr battery", Price = 749.99m, StockQuantity = 60, Sku = "LAP-010", Category = laptops },
                new() { Name = "GamerX Storm 15", Description = "15.6\" gaming laptop with RTX 4060, 16GB RAM, 512GB SSD", Price = 1599.99m, StockQuantity = 45, Sku = "LAP-011", Category = laptops },
                new() { Name = "ProBook Elite 14", Description = "14\" premium business laptop, vPro, 16GB RAM, fingerprint", Price = 1449.99m, StockQuantity = 35, Sku = "LAP-012", Category = laptops },
                new() { Name = "StudentBook Value 14", Description = "14\" student laptop, Ryzen 5, 8GB RAM, 512GB SSD", Price = 599.99m, StockQuantity = 90, Sku = "LAP-013", Category = laptops },
                new() { Name = "RuBook Tough 14", Description = "14\" rugged laptop, MIL-STD tested, 16GB RAM, IP65", Price = 1999.99m, StockQuantity = 15, Sku = "LAP-014", Category = laptops },
                new() { Name = "VisionBook AI 15", Description = "15.6\" AI-optimized laptop with NPU, 32GB RAM, 1TB SSD", Price = 1799.99m, StockQuantity = 30, Sku = "LAP-015", Category = laptops },

                // Smartphones & Tablets (15)
                new() { Name = "Galaxy Nova X1", Description = "6.7\" flagship smartphone, 256GB, 108MP camera", Price = 999.99m, StockQuantity = 80, Sku = "PHN-001", Category = smartphones },
                new() { Name = "PixelPrime 8", Description = "6.3\" smartphone with AI camera, 128GB, pure Android", Price = 799.99m, StockQuantity = 70, Sku = "PHN-002", Category = smartphones },
                new() { Name = "iPhone Ultra Max 16", Description = "6.9\" premium smartphone, titanium, 512GB, A19 chip", Price = 1399.99m, StockQuantity = 60, Sku = "PHN-003", Category = smartphones },
                new() { Name = "BudgetPhone SE", Description = "6.1\" budget smartphone, 64GB, dual camera", Price = 249.99m, StockQuantity = 150, Sku = "PHN-004", Category = smartphones },
                new() { Name = "FoldFlex Z5", Description = "Foldable smartphone, 7.6\" unfolded, 256GB", Price = 1799.99m, StockQuantity = 25, Sku = "PHN-005", Category = smartphones },
                new() { Name = "Galaxy Nova Lite", Description = "6.5\" mid-range phone, 128GB, 48MP camera", Price = 449.99m, StockQuantity = 100, Sku = "PHN-006", Category = smartphones },
                new() { Name = "TabPro 12.9", Description = "12.9\" professional tablet with M3 chip, 256GB", Price = 1099.99m, StockQuantity = 45, Sku = "TAB-001", Category = smartphones },
                new() { Name = "TabLite 10.5", Description = "10.5\" budget tablet, 64GB, great for media consumption", Price = 329.99m, StockQuantity = 85, Sku = "TAB-002", Category = smartphones },
                new() { Name = "Galaxy Tab Ultra", Description = "14.6\" premium Android tablet with S Pen, 512GB", Price = 1199.99m, StockQuantity = 30, Sku = "TAB-003", Category = smartphones },
                new() { Name = "KidsTab Safe 8", Description = "8\" kids tablet with parental controls, 32GB, rugged case", Price = 149.99m, StockQuantity = 120, Sku = "TAB-004", Category = smartphones },
                new() { Name = "eReader Pro 7", Description = "7\" e-ink tablet for reading, anti-glare, 16GB", Price = 199.99m, StockQuantity = 95, Sku = "TAB-005", Category = smartphones },
                new() { Name = "GamerPhone ROG 7", Description = "6.8\" gaming phone, 165Hz, 512GB, air triggers", Price = 1099.99m, StockQuantity = 35, Sku = "PHN-007", Category = smartphones },
                new() { Name = "FlipPhone Retro Z", Description = "Compact flip smartphone, 3.4\" cover display, 128GB", Price = 999.99m, StockQuantity = 40, Sku = "PHN-008", Category = smartphones },
                new() { Name = "RuPhone Armor X", Description = "Rugged smartphone, IP69K, 5000mAh, 128GB", Price = 599.99m, StockQuantity = 55, Sku = "PHN-009", Category = smartphones },
                new() { Name = "SeniorPhone Easy", Description = "Simple smartphone with large buttons, 32GB, SOS feature", Price = 179.99m, StockQuantity = 70, Sku = "PHN-010", Category = smartphones },

                // Computer Components (15)
                new() { Name = "Ryzen 9 9900X CPU", Description = "16-core, 32-thread desktop processor, 5.6GHz boost", Price = 549.99m, StockQuantity = 40, Sku = "CPU-001", Category = components },
                new() { Name = "Core i9-14900K CPU", Description = "24-core desktop processor, 6.0GHz boost, unlocked", Price = 599.99m, StockQuantity = 35, Sku = "CPU-002", Category = components },
                new() { Name = "GeForce RTX 5080 GPU", Description = "16GB GDDR7 graphics card, ray tracing, DLSS 4", Price = 999.99m, StockQuantity = 20, Sku = "GPU-001", Category = components },
                new() { Name = "Radeon RX 8800 XT GPU", Description = "16GB GDDR6 graphics card, high-performance gaming", Price = 749.99m, StockQuantity = 25, Sku = "GPU-002", Category = components },
                new() { Name = "ROG Maximus Z890 Motherboard", Description = "Intel Z890 ATX motherboard, DDR5, PCIe 5.0", Price = 449.99m, StockQuantity = 30, Sku = "MOB-001", Category = components },
                new() { Name = "X670E Aorus Master Motherboard", Description = "AMD X670E ATX motherboard, DDR5, Wi-Fi 7", Price = 399.99m, StockQuantity = 35, Sku = "MOB-002", Category = components },
                new() { Name = "HyperX Fury 32GB DDR5 RAM", Description = "32GB (2x16GB) DDR5-6000 desktop memory kit", Price = 129.99m, StockQuantity = 100, Sku = "RAM-001", Category = components },
                new() { Name = "Corsair Vengeance 64GB DDR5", Description = "64GB (2x32GB) DDR5-5600 desktop memory kit", Price = 219.99m, StockQuantity = 50, Sku = "RAM-002", Category = components },
                new() { Name = "EVGA SuperNova 850W PSU", Description = "850W 80+ Gold modular power supply", Price = 139.99m, StockQuantity = 60, Sku = "PSU-001", Category = components },
                new() { Name = "Corsair RM1000x PSU", Description = "1000W 80+ Gold fully modular power supply", Price = 189.99m, StockQuantity = 40, Sku = "PSU-002", Category = components },
                new() { Name = "NZXT H7 Flow Case", Description = "Mid-tower ATX case, airflow optimized, tempered glass", Price = 129.99m, StockQuantity = 55, Sku = "CAS-001", Category = components },
                new() { Name = "Fractal Torrent Case", Description = "High-airflow ATX case, open-grille design", Price = 189.99m, StockQuantity = 30, Sku = "CAS-002", Category = components },
                new() { Name = "Noctua NH-D15 CPU Cooler", Description = "Premium dual-tower CPU air cooler, silent", Price = 109.99m, StockQuantity = 70, Sku = "COL-001", Category = components },
                new() { Name = "Corsair H150i AIO Cooler", Description = "360mm AIO liquid CPU cooler, RGB", Price = 169.99m, StockQuantity = 45, Sku = "COL-002", Category = components },
                new() { Name = "GeForce RTX 4060 Ti GPU", Description = "8GB GDDR6 graphics card, mid-range gaming", Price = 449.99m, StockQuantity = 55, Sku = "GPU-003", Category = components },

                // Networking Equipment (15)
                new() { Name = "Wi-Fi 7 Pro Router", Description = "Tri-band Wi-Fi 7 router, 10Gbps, 8 antennas", Price = 399.99m, StockQuantity = 40, Sku = "NET-001", Category = networking },
                new() { Name = "Mesh Wi-Fi 6E System (3-pack)", Description = "Whole-home mesh system, 6000 sq ft coverage", Price = 349.99m, StockQuantity = 50, Sku = "NET-002", Category = networking },
                new() { Name = "24-Port Managed Switch", Description = "Gigabit managed switch with PoE+, rack-mountable", Price = 299.99m, StockQuantity = 25, Sku = "NET-003", Category = networking },
                new() { Name = "8-Port 2.5G Switch", Description = "8-port 2.5 Gigabit unmanaged desktop switch", Price = 79.99m, StockQuantity = 80, Sku = "NET-004", Category = networking },
                new() { Name = "Cat6a Ethernet Cable 50ft", Description = "50ft Cat6a shielded ethernet cable, 10Gbps", Price = 24.99m, StockQuantity = 200, Sku = "NET-005", Category = networking },
                new() { Name = "Outdoor Wi-Fi Access Point", Description = "IP67 outdoor wireless access point, Wi-Fi 6", Price = 199.99m, StockQuantity = 35, Sku = "NET-006", Category = networking },
                new() { Name = "VPN Gateway Firewall", Description = "Hardware VPN firewall, 1Gbps throughput, 50 tunnels", Price = 449.99m, StockQuantity = 20, Sku = "NET-007", Category = networking },
                new() { Name = "PoE Injector 60W", Description = "Single-port 802.3bt PoE++ injector, 60W output", Price = 49.99m, StockQuantity = 100, Sku = "NET-008", Category = networking },
                new() { Name = "Wi-Fi 6 Range Extender", Description = "Dual-band Wi-Fi 6 range extender, 1800Mbps", Price = 69.99m, StockQuantity = 90, Sku = "NET-009", Category = networking },
                new() { Name = "10G SFP+ Network Card", Description = "PCIe 10 Gigabit SFP+ network adapter", Price = 89.99m, StockQuantity = 45, Sku = "NET-010", Category = networking },
                new() { Name = "USB Wi-Fi 6E Adapter", Description = "USB 3.0 tri-band Wi-Fi 6E wireless adapter", Price = 39.99m, StockQuantity = 110, Sku = "NET-011", Category = networking },
                new() { Name = "48-Port Gigabit Switch", Description = "48-port unmanaged gigabit switch, rack-mountable", Price = 199.99m, StockQuantity = 20, Sku = "NET-012", Category = networking },
                new() { Name = "4G LTE Mobile Router", Description = "Portable 4G LTE router with battery, dual-band Wi-Fi", Price = 129.99m, StockQuantity = 55, Sku = "NET-013", Category = networking },
                new() { Name = "Network Attached Storage 4-Bay", Description = "4-bay NAS enclosure, dual-core CPU, 2GB RAM", Price = 349.99m, StockQuantity = 30, Sku = "NET-014", Category = networking },
                new() { Name = "Fiber Optic Media Converter", Description = "Gigabit fiber to ethernet media converter", Price = 34.99m, StockQuantity = 75, Sku = "NET-015", Category = networking },

                // Peripherals & Accessories (15)
                new() { Name = "Mechanical Keyboard RGB", Description = "Full-size mechanical keyboard, Cherry MX switches, RGB", Price = 149.99m, StockQuantity = 80, Sku = "PER-001", Category = peripherals },
                new() { Name = "Ergonomic Wireless Mouse", Description = "Vertical ergonomic mouse, 6 buttons, 4000 DPI", Price = 59.99m, StockQuantity = 100, Sku = "PER-002", Category = peripherals },
                new() { Name = "UltraWide Monitor 34\"", Description = "34\" curved ultrawide IPS, 3440x1440, 165Hz", Price = 599.99m, StockQuantity = 30, Sku = "PER-003", Category = peripherals },
                new() { Name = "4K Monitor 27\"", Description = "27\" 4K IPS monitor, HDR400, USB-C hub", Price = 449.99m, StockQuantity = 40, Sku = "PER-004", Category = peripherals },
                new() { Name = "Webcam 4K Pro", Description = "4K webcam with auto-focus, noise-cancelling mic", Price = 129.99m, StockQuantity = 65, Sku = "PER-005", Category = peripherals },
                new() { Name = "USB-C Docking Station", Description = "Universal USB-C dock, dual 4K display, 100W PD", Price = 199.99m, StockQuantity = 50, Sku = "PER-006", Category = peripherals },
                new() { Name = "Noise Cancelling Headset", Description = "Wireless ANC headset, 30hr battery, Hi-Res audio", Price = 249.99m, StockQuantity = 55, Sku = "PER-007", Category = peripherals },
                new() { Name = "Gaming Mouse Pad XL", Description = "Extended RGB mouse pad, 900x400mm, micro-texture", Price = 39.99m, StockQuantity = 120, Sku = "PER-008", Category = peripherals },
                new() { Name = "Streaming Microphone USB", Description = "USB condenser microphone, cardioid, pop filter", Price = 99.99m, StockQuantity = 70, Sku = "PER-009", Category = peripherals },
                new() { Name = "Laptop Stand Adjustable", Description = "Aluminum laptop stand, adjustable height, foldable", Price = 44.99m, StockQuantity = 90, Sku = "PER-010", Category = peripherals },
                new() { Name = "Wireless Presenter Remote", Description = "Bluetooth presenter with laser pointer, 30m range", Price = 29.99m, StockQuantity = 85, Sku = "PER-011", Category = peripherals },
                new() { Name = "Monitor Arm Dual", Description = "Dual monitor desk mount, 17\"-32\", gas spring", Price = 79.99m, StockQuantity = 45, Sku = "PER-012", Category = peripherals },
                new() { Name = "Drawing Tablet Pro", Description = "12\" pen display tablet, 8192 levels, tilt support", Price = 349.99m, StockQuantity = 30, Sku = "PER-013", Category = peripherals },
                new() { Name = "Desk Cable Management Kit", Description = "Complete cable management system with tray and clips", Price = 24.99m, StockQuantity = 150, Sku = "PER-014", Category = peripherals },
                new() { Name = "Bluetooth Speaker Portable", Description = "IPX7 portable speaker, 24hr battery, 360° sound", Price = 89.99m, StockQuantity = 75, Sku = "PER-015", Category = peripherals },

                // Storage & Memory (15)
                new() { Name = "NVMe SSD 2TB Gen4", Description = "2TB PCIe Gen4 NVMe M.2 SSD, 7000MB/s read", Price = 179.99m, StockQuantity = 80, Sku = "STO-001", Category = storage },
                new() { Name = "NVMe SSD 4TB Gen5", Description = "4TB PCIe Gen5 NVMe M.2 SSD, 12000MB/s read", Price = 449.99m, StockQuantity = 30, Sku = "STO-002", Category = storage },
                new() { Name = "SATA SSD 1TB", Description = "1TB 2.5\" SATA III SSD, 560MB/s read", Price = 69.99m, StockQuantity = 120, Sku = "STO-003", Category = storage },
                new() { Name = "External HDD 5TB", Description = "5TB USB 3.0 portable external hard drive", Price = 119.99m, StockQuantity = 60, Sku = "STO-004", Category = storage },
                new() { Name = "External SSD 2TB USB-C", Description = "2TB portable SSD, USB-C, 1050MB/s, IP55", Price = 189.99m, StockQuantity = 50, Sku = "STO-005", Category = storage },
                new() { Name = "microSD Card 512GB", Description = "512GB microSDXC UHS-I, A2 rated, with adapter", Price = 49.99m, StockQuantity = 150, Sku = "STO-006", Category = storage },
                new() { Name = "USB Flash Drive 256GB", Description = "256GB USB 3.2 flash drive, metal casing, 400MB/s", Price = 29.99m, StockQuantity = 200, Sku = "STO-007", Category = storage },
                new() { Name = "NAS HDD 8TB", Description = "8TB NAS-optimized 3.5\" hard drive, 7200RPM, CMR", Price = 199.99m, StockQuantity = 40, Sku = "STO-008", Category = storage },
                new() { Name = "DDR5 SODIMM 32GB Laptop", Description = "32GB DDR5-5600 laptop memory module", Price = 99.99m, StockQuantity = 70, Sku = "STO-009", Category = storage },
                new() { Name = "DDR4 Desktop 16GB Kit", Description = "16GB (2x8GB) DDR4-3200 desktop memory kit", Price = 44.99m, StockQuantity = 100, Sku = "STO-010", Category = storage },
                new() { Name = "M.2 SSD Enclosure", Description = "NVMe M.2 to USB-C enclosure, 10Gbps, aluminum", Price = 24.99m, StockQuantity = 90, Sku = "STO-011", Category = storage },
                new() { Name = "CFexpress Card 256GB", Description = "256GB CFexpress Type B card, 1700MB/s, for cameras", Price = 249.99m, StockQuantity = 25, Sku = "STO-012", Category = storage },
                new() { Name = "Tape Backup LTO-9", Description = "LTO-9 tape cartridge, 18TB native, for enterprise backup", Price = 129.99m, StockQuantity = 20, Sku = "STO-013", Category = storage },
                new() { Name = "SSD Cache 500GB", Description = "500GB NVMe SSD optimized for caching workloads", Price = 59.99m, StockQuantity = 55, Sku = "STO-014", Category = storage },
                new() { Name = "Thunderbolt SSD 4TB", Description = "4TB Thunderbolt 4 external SSD, 3000MB/s", Price = 599.99m, StockQuantity = 15, Sku = "STO-015", Category = storage },
            };
        }

        private static List<Customer> GetCustomers()
        {
            return new List<Customer>
            {
                new() { FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", Phone = "555-0101", Address = "123 Main St", City = "Austin", State = "TX", ZipCode = "73301" },
                new() { FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", Phone = "555-0102", Address = "456 Oak Ave", City = "Seattle", State = "WA", ZipCode = "98101" },
                new() { FirstName = "Robert", LastName = "Johnson", Email = "robert.j@example.com", Phone = "555-0103", Address = "789 Pine Rd", City = "Denver", State = "CO", ZipCode = "80201" },
                new() { FirstName = "Emily", LastName = "Williams", Email = "emily.w@example.com", Phone = "555-0104", Address = "321 Elm Blvd", City = "Portland", State = "OR", ZipCode = "97201" },
                new() { FirstName = "Michael", LastName = "Brown", Email = "michael.b@example.com", Phone = "555-0105", Address = "654 Cedar Ln", City = "Chicago", State = "IL", ZipCode = "60601" }
            };
        }
    }
}
