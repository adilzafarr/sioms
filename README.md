# SIOMS - Smart Inventory Order Management System

A comprehensive .NET 9.0 Web API solution for managing inventory, orders, warehouses, and customers with role-based authentication and authorization. This project implements the Repository Design Pattern to ensure a clean, maintainable, and testable data access layer.

## 🌟 Features

- **Multi-Warehouse Inventory Management** - Track inventory across multiple warehouse locations
- **Order Management System** - Place, confirm, reject, and ship orders
- **Role-Based Access Control** - Admin, Manager, Sales, and Customer roles
- **JWT Authentication** - Secure token-based authentication
- **RESTful API** - Clean and well-documented API endpoints
- **Generic Repository Pattern** - Maintainable data access layer with code reuse
- **Real-time Stock Tracking** - Monitor stock levels and low-stock alerts
- **Shopping Cart Functionality** - Add products to cart and place orders

## 🏗️ Architecture

The solution follows a clean architecture pattern with the following projects:

```
SIOMS/
├── SIOMS.API/          # Web API controllers and configuration
├── SIOMS.Services/     # Business logic layer
├── SIOMS.Data/         # Data access layer with repositories
├── SIOMS.Models/       # Domain models, DTOs, and requests/responses
└── SIOMS.Utilities/    # Shared utilities (JWT, Password helpers)
```

### Key Architectural Patterns

- **Repository Pattern** - Generic base repository with entity-specific implementations
- **Dependency Injection** - Built-in .NET DI container
- **Service Layer** - Separation of business logic from controllers
- **DTO Pattern** - Data transfer objects for API communication

## 🚀 Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (or SQL Server Express)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/SIOMS.git
   cd SIOMS
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Configure the database connection**
   
   Update the connection string in [`SIOMS.API/appsettings.json`](SIOMS.API/appsettings.json):
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "your-connection-string-here"
     }
   }
   ```

4. **Configure JWT settings**
   
   Update JWT configuration in [`SIOMS.API/appsettings.json`](SIOMS.API/appsettings.json):
   ```json
   {
     "Jwt": {
       "Secret": "your-secret-key-here",
       "Issuer": "SIOMS-API",
       "Audience": "SIOMS-Client",
       "ExpirationInMinutes": 60
     }
   }
   ```

5. **Set up the database**
   
   Run the required stored procedures and database schema setup scripts (stored procedures referenced in the repository configurations).

6. **Build and run the application**
   ```bash
   dotnet build
   dotnet run --project SIOMS.API
   ```

The API will be available at `https://localhost:5001` (HTTPS) or `http://localhost:5000` (HTTP).

## 📖 API Documentation

### Swagger UI

Once the application is running, you can access the interactive API documentation at:
- **Swagger UI**: `https://localhost:5001/swagger`

### API Endpoints Overview

The API provides the following main endpoint categories:

#### 🔐 Authentication (`/api/auth`)
- User registration and login
- JWT token management
- Role-based user management
- Warehouse manager assignments

#### 👥 Customer Management (`/api/customer`)
- Shopping cart functionality
- Order placement

#### 📦 Order Management (`/api/order`)
- View pending and all orders by warehouse
- Confirm, reject, and ship orders
- Role-based order management

#### 🏷️ Product Management (`/api/product`)
- Product CRUD operations
- Product information retrieval

#### 🏪 Warehouse Management (`/api/warehouse`)
- Warehouse CRUD operations
- Inventory management
- Stock operations (add/remove)
- Low stock alerts

For detailed endpoint documentation, see [`SIOMS_API_Endpoints.md`](SIOMS_API_Endpoints.md).

### Authorization Roles

| Role | Description | Permissions |
|------|-------------|-------------|
| **Admin** | System administrator | Full system access |
| **Manager** | Warehouse manager | Warehouse and inventory management |
| **Sales** | Sales representative | View orders and products |
| **Customer** | End user | Place orders, manage cart |

## 🛠️ Development

### Project Structure

- **[`SIOMS.API/`](SIOMS.API/)** - ASP.NET Core Web API
  - Controllers for handling HTTP requests
  - Program.cs with service configuration
  - JWT authentication setup

- **[`SIOMS.Services/`](SIOMS.Services/)** - Business Logic Layer
  - Service interfaces and implementations
  - Business rules and validations

- **[`SIOMS.Data/`](SIOMS.Data/)** - Data Access Layer
  - Generic repository pattern implementation
  - Entity-specific repositories
  - Database configuration

- **[`SIOMS.Models/`](SIOMS.Models/)** - Domain Models
  - Entity models ([`User`](SIOMS.Models/Models/User.cs), [`Product`](SIOMS.Models/Models/Product.cs), [`Warehouse`](SIOMS.Models/Models/Warehouse.cs))
  - DTOs for API communication
  - Request/Response models

- **[`SIOMS.Utilities/`](SIOMS.Utilities/)** - Shared Utilities
  - JWT token handling
  - Password hashing utilities

### Key Features

#### Generic Repository Pattern
The project implements a sophisticated generic repository pattern that eliminates code duplication:

```csharp
public interface IBaseRepository<T> where T : class, IEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> CreateAsync(T entity);
    Task<bool> ExistsAsync(int id);
}
```

See [`SIOMS.Data/README.md`](SIOMS.Data/README.md) for detailed documentation on the repository pattern implementation.

#### JWT Authentication
Secure authentication using JWT tokens with configurable expiration and role-based claims.

#### Role-Based Authorization
Fine-grained access control with different permission levels for different user roles.

### Adding New Features

1. **New Entity**: Follow the pattern in [`SIOMS.Data/README.md`](SIOMS.Data/README.md)
2. **New Endpoint**: Add controller methods with appropriate authorization attributes
3. **New Business Logic**: Implement in the Services layer with dependency injection

## 🧪 Testing

### Running Tests

```bash
dotnet test
```

### API Testing

Use the included [`SIOMS.API.http`](SIOMS.API/SIOMS.API.http) file with VS Code REST Client extension, or import into Postman for API testing.

## 📦 Dependencies

### Main Dependencies
- **Microsoft.AspNetCore.Authentication.JwtBearer** (9.0.8) - JWT authentication
- **Swashbuckle.AspNetCore** (9.0.3) - Swagger documentation
- **.NET 9.0** - Latest .NET framework

### Development Tools
- **Visual Studio 2022** or **VS Code**
- **SQL Server Management Studio** (optional)
- **Postman** or **VS Code REST Client** (for API testing)

## 🔧 Configuration

### Environment-Specific Settings

The application supports different configurations for different environments:

- **Development**: [`appsettings.Development.json`](SIOMS.API/appsettings.Development.json)
- **Production**: [`appsettings.json`](SIOMS.API/appsettings.json)

### Key Configuration Sections

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=SIOMS;Trusted_Connection=true;TrustServerCertificate=true;"
  },
  "Jwt": {
    "Secret": "your-secret-key-minimum-32-characters",
    "Issuer": "SIOMS-API",
    "Audience": "SIOMS-Client",
    "ExpirationInMinutes": 60
  }
}
```

## 🚀 Deployment

### Production Deployment

1. **Build for production**
   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. **Configure production settings**
   - Update connection strings
   - Set secure JWT secrets
   - Configure HTTPS certificates

3. **Deploy to your hosting platform**
   - Azure App Service
   - IIS
   - Docker containers
   - Linux servers with reverse proxy

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

### Coding Standards

- Follow C# naming conventions
- Use async/await for asynchronous operations
- Implement proper error handling
- Add XML documentation for public APIs
- Write unit tests for new features

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 📞 Support

For support and questions:

- Create an issue on GitHub
- Check the [`SIOMS_API_Endpoints.md`](SIOMS_API_Endpoints.md) for API documentation
- Review the [`SIOMS.Data/README.md`](SIOMS.Data/README.md) for repository pattern details

## 🎯 Roadmap

- [ ] Unit test coverage improvement
- [ ] Docker containerization
- [ ] CI/CD pipeline setup
- [ ] Performance monitoring and logging
- [ ] API versioning
- [ ] Rate limiting
- [ ] Caching implementation
- [ ] Email notifications for orders
- [ ] Reporting and analytics dashboard

---

**SIOMS** - Smart Inventory Order Management System
Built with ❤️ using .NET 9.0