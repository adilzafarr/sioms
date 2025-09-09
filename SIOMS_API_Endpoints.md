# SIOMS API Endpoints Documentation

This document provides a comprehensive list of all API endpoints available in the SIOMS (Smart Inventory Order Management System) API.

## Table of Contents
- [Authentication Endpoints](#authentication-endpoints)
- [Customer Endpoints](#customer-endpoints)
- [Order Endpoints](#order-endpoints)
- [Product Endpoints](#product-endpoints)
- [Warehouse Endpoints](#warehouse-endpoints)

---

## Authentication Endpoints

### Base URL: `/api/auth`

| Method | Endpoint | Description | Authorization |
|--------|----------|-------------|---------------|
| POST | `/login` | Authenticates a user and returns a JWT token | Anonymous |
| POST | `/signup` | Registers a new user and returns a JWT token | Anonymous |
| GET | `/validate` | Validates the current JWT token and returns user information | Required |
| POST | `/refresh` | Refreshes an existing JWT token | Required |
| GET | `/me` | Gets the current authenticated user's information | Required |
| GET | `/users` | Gets all users in the system | Admin only |
| GET | `/users/{id}` | Gets a specific user by ID | Admin only |
| PUT | `/users/{id}/role` | Assigns a role to a user | Admin only |
| PUT | `/users/{id}/warehouse-manager` | Assigns a user as warehouse manager | Admin only |
| GET | `/warehouse-managers` | Gets all warehouse managers | Admin only |

---

## Customer Endpoints

### Base URL: `/api/customer`

| Method | Endpoint | Description | Authorization |
|--------|----------|-------------|---------------|
| POST | `/add-to-cart` | Adds a product to cart and checks if the desired quantity is available | Required |
| POST | `/place-order` | Places an order with the provided cart items | Required |

---

## Order Endpoints

### Base URL: `/api/order`

| Method | Endpoint | Description | Authorization |
|--------|----------|-------------|---------------|
| GET | `/pending/{warehouseId}` | Gets all pending orders for a specific warehouse | Admin, Manager, Sales |
| GET | `/all/{warehouseId}` | Gets all orders for a specific warehouse | Admin, Manager, Sales |
| PUT | `/confirm/{orderId}` | Confirms an order by updating its status | Admin, Manager |
| PUT | `/reject/{orderId}` | Rejects an order and restores inventory to warehouse stock | Admin, Manager |
| PUT | `/ship/{orderId}` | Ships an order by updating its status | Admin, Manager |

---

## Product Endpoints

### Base URL: `/api/product`

| Method | Endpoint | Description | Authorization |
|--------|----------|-------------|---------------|
| GET | `/` | Gets all products | Required |
| GET | `/{id}` | Gets a product by ID | Required |
| POST | `/` | Creates a new product | Admin, Manager |

---

## Warehouse Endpoints

### Base URL: `/api/warehouse`

### Warehouse CRUD Operations

| Method | Endpoint | Description | Authorization |
|--------|----------|-------------|---------------|
| GET | `/` | Gets all warehouses | Admin, Manager |
| GET | `/{id}` | Gets a warehouse by ID | Admin, Manager |
| POST | `/` | Creates a new warehouse | Admin only |
| PUT | `/{id}` | Updates an existing warehouse | Admin only |
| DELETE | `/{id}` | Deletes a warehouse | Admin only |

### Inventory Operations

| Method | Endpoint | Description | Authorization |
|--------|----------|-------------|---------------|
| GET | `/{id}/inventory` | Gets inventory for a specific warehouse | Admin, Manager |
| GET | `/inventory` | Gets inventory for all warehouses | Admin only |
| GET | `/{warehouseId}/stock/{productId}` | Gets stock for a specific product in a warehouse | Admin, Manager |
| PUT | `/{warehouseId}/stock/{productId}` | Updates stock for a specific product in a warehouse | Admin, Manager |
| GET | `/{id}/low-stock` | Gets low stock items for a warehouse | Admin, Manager |

### Stock Management

| Method | Endpoint | Description | Authorization |
|--------|----------|-------------|---------------|
| POST | `/{warehouseId}/stock/{productId}/add` | Adds stock to a warehouse for a specific product | Admin, Manager |
| POST | `/{warehouseId}/stock/{productId}/remove` | Removes stock from a warehouse for a specific product | Admin, Manager |
| GET | `/stock/product/{productId}/total` | Gets total stock for a product across all warehouses | Admin, Manager |

---

## Authorization Roles

The API uses the following authorization roles:

- **Anonymous**: No authentication required
- **Required**: Valid JWT token required
- **Admin**: Administrator role required
- **Manager**: Manager role required
- **Sales**: Sales role required

## Common Response Format

Most endpoints return responses in the following format:

```json
{
  "success": boolean,
  "message": "string",
  "data": object | array | null
}
```

## Error Handling

All endpoints include comprehensive error handling and return appropriate HTTP status codes:

- `200 OK`: Successful request
- `201 Created`: Resource created successfully
- `400 Bad Request`: Invalid input or request data
- `401 Unauthorized`: Authentication required or invalid token
- `403 Forbidden`: Insufficient permissions
- `404 Not Found`: Resource not found
- `409 Conflict`: Resource already exists
- `500 Internal Server Error`: Server error

## Notes

- All endpoints require HTTPS in production
- JWT tokens should be included in the Authorization header as `Bearer {token}`
- Request bodies should be sent as JSON with appropriate Content-Type headers
- Path parameters are validated for proper format and constraints
- Some endpoints have role-based access control restrictions