# Mini Sales Order Application

A full-stack sales order management application built with **.NET 9** (backend) and **React 19** (frontend).

---

## Prerequisites

- **.NET 9 SDK** — [Download](https://dotnet.microsoft.com/download/dotnet/9.0)
- **Node.js 18+** — [Download](https://nodejs.org/)
- **SQL Server** (any edition: Express, Developer, or full) running and accessible

---

## Project Structure

```
MiniSalesOrderApp/
├── Back-End_MiniSales/
│   └── MiniSalesOrder.Api/
│       ├── Controllers/          # API controllers (Setup, Orders, Products, etc.)
│       ├── Data/                 # DbContext and seeder
│       ├── DTOs/                 # Data transfer objects
│       ├── Models/               # Entity models
│       ├── Migrations/            # EF Core migrations (pre-built)
│       ├── Services/             # Credential & database services
│       ├── Properties/           # Launch settings
│       ├── Program.cs            # Application entry point
│       └── MiniSalesOrder.Api.csproj
│
└── Front-End_MiniSales/
    ├── src/
    │   ├── components/           # Reusable components (SetupModal)
    │   ├── pages/                # Page components (Dashboard, Orders, etc.)
    │   ├── styles/               # CSS stylesheets
    │   ├── api.js                # API client
    │   ├── App.jsx               # Root component with routing
    │   └── main.jsx              # Entry point
    ├── index.html
    ├── vite.config.js
    └── package.json
```

---

## First-Time Setup & Running

### Step 1: Start the Backend

```bash
cd Back-End_MiniSales/MiniSalesOrder.Api

# Restore packages
dotnet restore

# Run the API (migrations are already included — the app applies them automatically)
dotnet run
```

The backend starts at **http://localhost:5155**.

### Step 2: Start the Frontend

```bash
cd Front-End_MiniSales

# Install dependencies
npm install

# Start dev server
npm run dev
```

The frontend starts at **http://localhost:3000**.

### Step 3: Configure the Database

1. Open **http://localhost:3000** in your browser
2. A **Setup Modal** will appear asking for SQL Server credentials
3. Enter your SQL Server address (e.g., `localhost`, `.\SQLEXPRESS`, `localhost,1433`)
4. Choose **Windows Authentication** or enter SQL credentials
5. Click **Connect & Initialize Database**
6. The app will:
   - Validate the SQL connection
   - Create the `MiniSalesOrderApp_Products` database if it doesn't exist
   - Run migrations to create all tables
   - Seed the database with categories, products, and sample customers

> **Note:** On subsequent starts, the app remembers your credentials (encrypted via DPAPI) and automatically initializes the database — the Setup Modal will not appear again.

---

## How the Application Works

### Order Workflow

Orders move through these stages:

```
Pending → Processing → Shipped → Invoiced → Completed
                 ↘
              Cancelled (from Pending or Processing)
```

1. **Create Order**: Select a customer, add products, submit
2. **Process**: Move order to Processing status
3. **Ship**: Add shipping details (carrier, tracking, address)
4. **Invoice**: Generate an invoice for shipped orders
5. **Complete**: Mark invoiced orders as completed

### Features

- **Dashboard** — Overview of order counts, revenue, and key metrics
- **Orders** — List, filter by status, create new orders, manage workflow
- **Products** — Browse 90+ technology products across 6 categories
- **Customers** — View and create customers

### Database Tables

| Table                | Purpose                                |
| -------------------- | -------------------------------------- |
| Categories           | Product categories (6 tech categories) |
| Products             | 90+ tech products (15 per category)    |
| Customers            | Customer records                       |
| Orders               | Sales orders with totals and status    |
| OrderItems           | Line items for each order              |
| OrderStatusHistories | Audit trail of status changes          |
| ShippingDetails      | Shipping info per order                |
| Invoices             | Invoice records per order              |

### Seeded Data

- **6 Categories**: Laptops & Notebooks, Smartphones & Tablets, Computer Components, Networking Equipment, Peripherals & Accessories, Storage & Memory
- **90 Products**: 15 per category, all technology-related
- **5 Sample Customers**: Pre-loaded for quick testing

---

## API Endpoints

| Method | Endpoint                    | Description                     |
| ------ | --------------------------- | ------------------------------- |
| GET    | `/api/setup/status`         | Check if DB is configured       |
| POST   | `/api/setup/connect`        | Submit SQL credentials          |
| POST   | `/api/setup/reset`          | Clear stored credentials        |
| GET    | `/api/dashboard`            | Dashboard statistics            |
| GET    | `/api/categories`           | List all categories             |
| GET    | `/api/categories/{id}`      | Get category by ID              |
| GET    | `/api/products?categoryId=` | List products (optional filter) |
| GET    | `/api/products/{id}`        | Get product by ID               |
| GET    | `/api/customers`            | List customers                  |
| GET    | `/api/customers/{id}`       | Get customer by ID              |
| POST   | `/api/customers`            | Create customer                 |
| GET    | `/api/orders?status=`       | List orders (optional filter)   |
| GET    | `/api/orders/{id}`          | Order details                   |
| POST   | `/api/orders`               | Create order                    |
| PUT    | `/api/orders/{id}/status`   | Update order status             |
| POST   | `/api/orders/{id}/shipping` | Add shipping details            |
| POST   | `/api/orders/{id}/invoice`  | Create invoice                  |

---

## Security Notes

- SQL credentials are encrypted using **Windows DPAPI** (`ProtectedData`) and stored in the user's local app data directory
- Non-setup API endpoints return **503** until the database is configured
- Connection strings are never logged or exposed via API
