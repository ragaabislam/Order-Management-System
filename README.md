# Order Management System 🛒

A comprehensive **Order Management System** built with **ASP.NET Core 8.0 Web API**, featuring JWT authentication, role-based access control, tiered discounts, automated invoice generation, and complete CRUD operations for managing customers, products, and orders.

## 🚀 Features

### Core Functionality
- ✅ **Customer Management**: Create customers and track their order history
- ✅ **Product Management**: Full CRUD operations with real-time stock tracking
- ✅ **Order Processing**: Create orders with automatic stock validation
- ✅ **Invoice Generation**: Automatic invoice creation for every order
- ✅ **Email Notifications**: Mock email service for order confirmations and status updates

### Security & Authentication
- 🔐 **JWT Authentication**: Secure token-based authentication
- 🛡️ **Role-Based Access Control (RBAC)**: Admin and Customer roles with different permissions
- 🔒 **Password Hashing**: BCrypt encryption for secure password storage

### Business Logic
- 💰 **Tiered Discounts**: 
  - 5% discount for orders over $100
  - 10% discount for orders over $200
- 💳 **Multiple Payment Methods**: Credit Card, PayPal, Bank Transfer, Cash on Delivery
- 📦 **Stock Management**: Real-time inventory tracking and validation

### Documentation
- 📚 **Swagger/OpenAPI**: Interactive API documentation
- ✅ **Unit Tests**: Comprehensive tests for critical business logic

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: Entity Framework Core with SQL Server (In-Memory for demo)
- **Authentication**: JWT Bearer Token
- **Password Security**: BCrypt.Net
- **Documentation**: Swagger/OpenAPI
- **Testing**: XUnit

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (optional - for production)

## 🔧 Installation & Setup

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/Order-Management-System.git
cd Order-Management-System
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Update Database (if using SQL Server)

```bash
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The API will be available at:
- **HTTPS**: `https://localhost:7173`
- **HTTP**: `http://localhost:5292`
- **Swagger UI**: `https://localhost:7173`

## 📖 API Documentation

### Authentication Endpoints

#### Register New User
```http
POST /api/users/register
Content-Type: application/json

{
  "username": "john_doe",
  "password": "SecurePass123",
  "role": "Customer"
}
```

#### Login
```http
POST /api/users/login
Content-Type: application/json

{
  "username": "john_doe",
  "password": "SecurePass123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "john_doe",
  "role": "Customer"
}
```

### Customer Endpoints

- `POST /api/customers` - Create a new customer (Authenticated)
- `GET /api/customers/{customerId}/orders` - Get customer's order history (Authenticated)

### Product Endpoints

- `GET /api/products` - Get all products (Public)
- `GET /api/products/{productId}` - Get product details (Authenticated)
- `POST /api/products` - Create new product (Admin only)
- `PUT /api/products/{productId}` - Update product (Admin only)

### Order Endpoints

- `POST /api/orders` - Create new order (Authenticated)
- `GET /api/orders/{orderId}` - Get order details (Authenticated)
- `GET /api/orders` - Get all orders (Admin only)
- `PUT /api/orders/{orderId}/status` - Update order status (Admin only)

### Invoice Endpoints

- `GET /api/invoices/{invoiceId}` - Get invoice details (Admin only)
- `GET /api/invoices` - Get all invoices (Admin only)

## 🔐 Authentication

All protected endpoints require JWT token authentication. Include the token in the Authorization header:

```http
Authorization: Bearer YOUR_JWT_TOKEN_HERE
```

### Using Swagger UI

1. Click the **Authorize** button (🔓) at the top
2. Enter: `Bearer YOUR_TOKEN`
3. Click **Authorize**
4. All requests will now include the token automatically

## 👥 User Roles

### Admin
- View all orders
- Update order status
- Create/update products
- View all invoices
- Full system access

### Customer
- Create orders
- View own orders
- View products
- Cannot access other customers' data
- Cannot modify products or view invoices

## 🗂️ Project Structure

```
Order-Management-System/
├── Controllers/          # API endpoints
├── Data/                 # DbContext and database configuration
├── DTOs/                 # Data Transfer Objects
├── Models/               # Entity models
├── Repositories/         # Data access layer
├── Services/             # Business logic layer
├── Migrations/           # EF Core migrations (if using SQL Server)
├── Program.cs            # Application entry point
└── appsettings.json      # Configuration settings
```

## 📦 Seed Data

The system comes pre-seeded with:

**Products:**
- Laptop - $1,200.00 (Stock: 50)
- Mouse - $25.00 (Stock: 200)
- Keyboard - $75.00 (Stock: 150)
- Monitor - $300.00 (Stock: 80)
- Headphones - $50.00 (Stock: 120)

**Default Admin User:**
- Username: `admin`
- Password: `Admin@123`
- Role: Admin

## 🧪 Running Tests

```bash
cd Order-Management-System.Tests
dotnet test
```

## 📝 Example Usage

### 1. Register and Login

```bash
# Register
curl -X POST https://localhost:7173/api/users/register \
  -H "Content-Type: application/json" \
  -d '{"username":"test_user","password":"Test@123","role":"Customer"}'

# Login
curl -X POST https://localhost:7173/api/users/login \
  -H "Content-Type: application/json" \
  -d '{"username":"test_user","password":"Test@123"}'
```

### 2. Create an Order

```bash
curl -X POST https://localhost:7173/api/orders \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": 1,
    "paymentMethod": "Credit Card",
    "orderItems": [
      {"productId": 1, "quantity": 2},
      {"productId": 2, "quantity": 3}
    ]
  }'
```

## 🔄 Configuration

### Database Connection

To use SQL Server instead of In-Memory database:

1. Update `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=OrderManagementDb;Trusted_Connection=True;"
  }
}
```

2. Update `Program.cs`:
```csharp
// Comment out InMemory and uncomment SQL Server
builder.Services.AddDbContext<OrderManagementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

3. Run migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 🚧 Future Enhancements

- [ ] Implement real email service (SendGrid/SMTP)
- [ ] Add order cancellation and refund logic
- [ ] Product categories and advanced search
- [ ] Order tracking system
- [ ] Payment gateway integration
- [ ] Admin dashboard UI
- [ ] Customer reviews and ratings
- [ ] Export orders to PDF/Excel

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is created for educational purposes.

## 👨‍💻 Author

Built with ❤️ using ASP.NET Core

## 📞 Support

For issues and questions, please use the [GitHub Issues](https://github.com/ragaabislam/Order-Management-System/issues) page.

---

⭐ **If you find this project helpful, please give it a star!** ⭐