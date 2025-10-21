# User Management API v1

## Overview
The **User Management API** provides CRUD functionality for managing users within TechHive Solutions.  
It supports features such as:
- Creating, updating, retrieving, and deleting user records
- Centralized error handling and logging via middleware
- Token-based authentication for secured endpoints
- API documentation and testing through Swagger
- Health check endpoint for monitoring application status

## System Requirements
- .NET 8.0 SDK or later
- Visual Studio Code or Visual Studio
- Swagger/OpenAPI enabled via `Swashbuckle.AspNetCore`

## Running the Application
1. Clone this repository  
2. Run the application: ```dotnet run```
4. The API will start (by default) on :`https://localhost:5210/`.


## How to Access and Test the API via Swagger

### Token Requirement

All API requests require a valid authentication token.
For testing purposes, the accepted token is:
```
Bearer my-secure-token
```

### Access the Swagger Interface

Run the application:
```
dotnet run
```

Then open your browser and go to:
```
https://localhost:5210/swagger
```
(`5210` is the app's default port, so if you have changes it, please make sure to access that one)

You’ll see now the Swagger UI.

## Authorize Swagger to Access the API

In Swagger, click the Authorize button (usually at the top right).

In the popup, enter your token like this:
```
Bearer my-secure-token
```
Click Authorize, then Close.

Swagger is now authenticated — you can send requests to all endpoints.

## Testing Examples

### Get all users
```
GET /api/users
```

### Get user by ID
```
GET /api/users/1
```

### Add a new user
```
POST /api/users
{
  "firstName": "Alice",
  "lastName": "Smith",
  "email": "alice@techhive.com",
  "department": "HR"
}
```

### Invalid Token Example

If you enter an incorrect token (e.g. `Bearer wrong-token`), the API will return:
```json
{
  "error": "Unauthorized"
}
```

## Health Check Endpoint
A lightweight endpoint for monitoring application health:
```
GET /health
```

This endpoint does not require authentication.

**Example response:**
```json
{
  "status": "Healthy",
  "timestamp": "2025-10-21T14:00:00Z",
  "environment": "Development"
}
```


## Logs and Errors

Every request/response is logged to the debug console.

Any unexpected exceptions return:
```json
{
  "error": "Internal server error."
}
```