# Generic Base Repository Pattern Implementation

This document explains the generic base repository pattern implemented in the SIOMS project to eliminate code duplication for common CRUD operations.

## Overview

The generic base repository pattern provides a standardized way to implement common database operations (GetById, GetAll, Create, Exists) across all entities while maintaining flexibility for entity-specific operations.

## Architecture Components

### 1. Core Interfaces

#### IEntity
```csharp
public interface IEntity
{
    int Id { get; set; }
}
```
- Standardized interface that all entities must implement
- Provides a common `Id` property for generic operations

#### IBaseRepository<T>
```csharp
public interface IBaseRepository<T> where T : class, IEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> CreateAsync(T entity);
    Task<bool> ExistsAsync(int id);
}
```
- Generic interface providing common CRUD operations
- Constrains T to classes that implement IEntity

#### IRepositoryConfiguration<T>
```csharp
public interface IRepositoryConfiguration<T>
{
    string GetByIdStoredProcedure { get; }
    string GetAllStoredProcedure { get; }
    string CreateStoredProcedure { get; }
    string IdParameterName { get; }
    T MapFromReader(SqlDataReader reader);
    void AddCreateParameters(SqlCommand command, T entity);
}
```
- Configuration interface for entity-specific stored procedures and mapping

### 2. Base Implementation

#### BaseRepository<T>
```csharp
public abstract class BaseRepository<T> : IBaseRepository<T> where T : class, IEntity
{
    // Common implementation for all CRUD operations
    // Uses IRepositoryConfiguration<T> for entity-specific details
}
```
- Abstract base class implementing common CRUD operations
- Uses dependency injection for configuration
- Provides protected helper methods for derived classes

### 3. Entity Models

All entity models now implement `IEntity`:

#### User Model
```csharp
public class User : IEntity
{
    public int Id { get; set; }  // Direct implementation
    // Other properties...
}
```

#### Product Model
```csharp
public class Product : IEntity
{
    public int ProductId { get; set; }
    public int Id { get => ProductId; set => ProductId = value; }  // Property mapping
    // Other properties...
}
```

#### Warehouse Model
```csharp
public class Warehouse : IEntity
{
    public int WarehouseId { get; set; }
    public int Id { get => WarehouseId; set => WarehouseId = value; }  // Property mapping
    // Other properties...
}
```

## Usage Examples

### 1. Using Generic Base Repository Directly

```csharp
public class SomeService
{
    private readonly IBaseRepository<Product> _productRepository;
    
    public SomeService(IBaseRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }
    
    public async Task<Product?> GetProductAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id);
    }
    
    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        return await _productRepository.GetAllAsync();
    }
    
    public async Task<Product> CreateProductAsync(Product product)
    {
        return await _productRepository.CreateAsync(product);
    }
}
```

### 2. Using Specific Repository (Recommended)

```csharp
public class ProductService
{
    private readonly IProductRepository _productRepository;
    
    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }
    
    // Use both generic methods (inherited) and specific methods
    public async Task<Product?> GetProductAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id);  // From IBaseRepository
    }
    
    public async Task<Product?> GetProductBySkuAsync(string sku)
    {
        return await _productRepository.GetProductBySKUAsync(sku);  // Product-specific
    }
}
```

### 3. Creating a New Entity Repository

To add a new entity repository:

1. **Create the entity model implementing IEntity:**
```csharp
public class Category : IEntity
{
    public int CategoryId { get; set; }
    public int Id { get => CategoryId; set => CategoryId = value; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
```

2. **Create the repository configuration:**
```csharp
public class CategoryRepositoryConfiguration : IRepositoryConfiguration<Category>
{
    public string GetByIdStoredProcedure => "dbo.usp_Category_GetById";
    public string GetAllStoredProcedure => "dbo.usp_Category_GetAll";
    public string CreateStoredProcedure => "dbo.usp_Category_Create";
    public string IdParameterName => "@CategoryId";

    public Category MapFromReader(SqlDataReader reader)
    {
        return new Category
        {
            CategoryId = reader.GetInt32("categoryId"),
            Name = reader.GetString("name"),
            Description = reader.GetString("description")
        };
    }

    public void AddCreateParameters(SqlCommand command, Category entity)
    {
        command.Parameters.Add("@Name", SqlDbType.VarChar, 255).Value = entity.Name;
        command.Parameters.Add("@Description", SqlDbType.VarChar, 500).Value = entity.Description;
    }
}
```

3. **Create the repository interface:**
```csharp
public interface ICategoryRepository : IBaseRepository<Category>
{
    // Add any category-specific methods here
    Task<IEnumerable<Category>> GetCategoriesByNameAsync(string name);
}
```

4. **Create the repository implementation:**
```csharp
public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
{
    public CategoryRepository(IConfiguration configuration, IRepositoryConfiguration<Category> repositoryConfiguration) 
        : base(configuration, repositoryConfiguration)
    {
    }

    // GetById, GetAll, Create, Exists are automatically available from BaseRepository
    
    // Implement category-specific methods
    public async Task<IEnumerable<Category>> GetCategoriesByNameAsync(string name)
    {
        // Implementation here
    }
}
```

5. **Register in DI container:**
```csharp
services.AddSingleton<IRepositoryConfiguration<Category>, CategoryRepositoryConfiguration>();
services.AddScoped<ICategoryRepository, CategoryRepository>();
```

## Dependency Injection Setup

In your `Program.cs` or `Startup.cs`:

```csharp
using SIOMS.Data.Extensions;

// Add repository services
builder.Services.AddRepositoryServices();
```

This registers all repository configurations and implementations.

## Benefits

✅ **Eliminates Code Duplication**: Common operations implemented once  
✅ **Consistent Error Handling**: Centralized exception management  
✅ **Maintainable**: Changes to common operations affect all repositories  
✅ **Extensible**: Easy to add new entities with minimal code  
✅ **Testable**: Generic base can be easily mocked/tested  
✅ **Backward Compatible**: Existing code continues to work  
✅ **Type Safe**: Generic constraints ensure compile-time safety  
✅ **Configurable**: Entity-specific stored procedures and mapping  

## Migration Guide

### For Existing Code

Existing code will continue to work without changes. The specific repository methods (`GetUserByIdAsync`, `GetAllProductsAsync`, etc.) are still available and functional.

### For New Code

Use the generic methods from `IBaseRepository<T>` for common operations:
- `GetByIdAsync(int id)` instead of `GetEntityByIdAsync(int id)`
- `GetAllAsync()` instead of `GetAllEntitiesAsync()`
- `CreateAsync(T entity)` instead of `CreateEntityAsync(T entity)`
- `ExistsAsync(int id)` for existence checks

## Performance Considerations

- **No Performance Impact**: The generic base repository uses the same stored procedures and SQL patterns as the original implementations
- **Memory Efficient**: Single base implementation reduces code size
- **Optimized Queries**: Entity-specific configurations ensure optimal SQL execution

## Testing

The generic base repository pattern makes testing easier:

```csharp
[Test]
public async Task GetByIdAsync_ValidId_ReturnsEntity()
{
    // Arrange
    var mockConfig = new Mock<IRepositoryConfiguration<Product>>();
    var repository = new ProductRepository(configuration, mockConfig.Object);
    
    // Act
    var result = await repository.GetByIdAsync(1);
    
    // Assert
    Assert.IsNotNull(result);
}
```

## Troubleshooting

### Common Issues

1. **Entity doesn't implement IEntity**: Ensure your entity implements the `IEntity` interface
2. **Missing repository configuration**: Register `IRepositoryConfiguration<T>` in DI container
3. **Stored procedure not found**: Verify stored procedure names in configuration
4. **Parameter mapping issues**: Check `AddCreateParameters` implementation

### Debug Tips

- Enable SQL logging to see generated queries
- Use breakpoints in repository configuration methods
- Verify dependency injection registrations