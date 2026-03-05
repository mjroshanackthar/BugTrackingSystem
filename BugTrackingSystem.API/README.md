# 🐛 Bug Tracking System API

A production-ready ASP.NET Core Web API for bug tracking with JWT authentication, role-based authorization, and advanced filtering capabilities.

## 📋 Project Overview

This is a Mini Jira-like bug tracking system built with .NET 8, Entity Framework Core, and SQL Server. It features secure JWT authentication, role-based access control, and comprehensive CRUD operations with filtering and pagination.

## 🛠 Tech Stack

- **.NET 8** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core** - ORM for database operations
- **SQL Server** - Database backend
- **JWT Authentication** - Secure token-based authentication
- **BCrypt.Net-Next** - Password hashing
- **Swagger/OpenAPI** - API documentation
- **AutoMapper** - Object mapping (if needed)

## 🏗 Architecture

```
BugTrackingSystem.API/
├── Controllers/          # API Controllers
│   ├── AuthController.cs
│   └── IssuesController.cs
├── Data/                # Database context
│   └── ApplicationDbContext.cs
├── DTOs/                # Data Transfer Objects
│   ├── AuthDTOs.cs
│   └── IssueDTOs.cs
├── Helpers/             # Utility classes
│   └── JwtTokenGenerator.cs
├── Middleware/          # Custom middleware
│   └── GlobalExceptionMiddleware.cs
├── Models/              # Database entities
│   ├── User.cs
│   └── Issue.cs
└── Migrations/          # EF Core migrations
```

## 🚀 Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (SQLEXPRESS or any SQL Server instance)
- Visual Studio 2022 or VS Code

### Database Setup

1. **Update Connection String**
   
   Edit `appsettings.json` and update the connection string:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER_NAME\\SQLEXPRESS;Database=BugTrackingSystemDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
   }
   ```

2. **Run Database Migrations**
   
   ```bash
   dotnet ef database update
   ```

### Running the Application

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd BugTrackingSystem.API
   ```

2. **Install dependencies**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Access Swagger UI**
   
   Open your browser and navigate to:
   ```
   https://localhost:5000/swagger
   ```

## 📚 API Documentation

### Authentication Endpoints

#### Register User
```http
POST /api/auth/register
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john@example.com",
  "password": "Password123!"
}
```

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "Password123!"
}
```

#### Get Current User
```http
GET /api/auth/me
Authorization: Bearer {token}
```

### Issue Endpoints

#### Get All Issues (with Filtering & Pagination)
```http
GET /api/issues?pageNumber=1&pageSize=10&status=Open&priority=High&search=bug&sortBy=createdAt
Authorization: Bearer {token}
```

**Query Parameters:**
- `pageNumber` (default: 1) - Page number for pagination
- `pageSize` (default: 10) - Number of items per page
- `status` - Filter by issue status (Open, InProgress, Closed)
- `priority` - Filter by priority (Low, Medium, High)
- `search` - Search in issue titles
- `sortBy` - Sort by field (title, status, priority, createdAt)

#### Get Issue by ID
```http
GET /api/issues/{id}
Authorization: Bearer {token}
```

#### Create Issue
```http
POST /api/issues
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Login page not working",
  "description": "Users cannot login with valid credentials",
  "priority": "High"
}
```

#### Update Issue
```http
PUT /api/issues/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Updated issue title",
  "description": "Updated description",
  "status": "InProgress",
  "priority": "Medium"
}
```

#### Delete Issue
```http
DELETE /api/issues/{id}
Authorization: Bearer {token}
```

## 🔐 Authorization & Security

### Role-Based Access Control

- **User**: Can only access their own issues
- **Admin**: Can access all issues and perform any operation

### JWT Token Structure

The JWT token contains the following claims:
- `sub` - User ID
- `email` - User email
- `role` - User role (User/Admin)
- `name` - User name
- `exp` - Token expiration (1 hour)

### Security Features

- **Password Hashing**: BCrypt for secure password storage
- **JWT Authentication**: Token-based authentication with 1-hour expiration
- **Role Authorization**: Role-based access control on endpoints
- **Input Validation**: Data annotations on DTOs
- **Global Exception Handling**: Centralized error handling

## 🎯 Sample API Flow

### 1. Register a New User
```bash
curl -X POST "https://localhost:5000/api/auth/register" \
-H "Content-Type: application/json" \
-d '{
  "name": "Alice Johnson",
  "email": "alice@example.com",
  "password": "SecurePass123!"
}'
```

### 2. Login and Get Token
```bash
curl -X POST "https://localhost:5000/api/auth/login" \
-H "Content-Type: application/json" \
-d '{
  "email": "alice@example.com",
  "password": "SecurePass123!"
}'
```

### 3. Create an Issue
```bash
curl -X POST "https://localhost:5000/api/issues" \
-H "Content-Type: application/json" \
-H "Authorization: Bearer YOUR_JWT_TOKEN" \
-d '{
  "title": "Dashboard loading slowly",
  "description": "The main dashboard takes more than 10 seconds to load",
  "priority": "High"
}'
```

### 4. Get Issues with Filtering
```bash
curl -X GET "https://localhost:5000/api/issues?pageNumber=1&pageSize=5&status=Open&priority=High" \
-H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## 📊 Swagger UI Screenshots

### 1. Swagger Interface
![Swagger UI](https://via.placeholder.com/800x400/1e3a8a/ffffff?text=Swagger+UI+Interface)

### 2. JWT Authorization
![JWT Auth](https://via.placeholder.com/800x400/059669/ffffff?text=JWT+Authorization+in+Swagger)

### 3. API Endpoints
![API Endpoints](https://via.placeholder.com/800x400/047857/ffffff?text=API+Endpoints+Documentation)

## 🔧 Development

### Adding New Features

1. **Create new entity** in `Models/` folder
2. **Add DbSet** to `ApplicationDbContext`
3. **Create migration**: `dotnet ef migrations add MigrationName`
4. **Apply migration**: `dotnet ef database update`
5. **Create controller** with proper authorization
6. **Add DTOs** for data transfer
7. **Update Swagger** documentation

### Database Migrations

```bash
# Create new migration
dotnet ef migrations add MigrationName

# Apply migration
dotnet ef database update

# Remove last migration
dotnet ef migrations remove
```

## 🧪 Testing

### Running Tests

```bash
dotnet test
```

### Testing with Swagger

1. Open Swagger UI at `https://localhost:5000/swagger`
2. Click "Authorize" button
3. Enter `Bearer YOUR_JWT_TOKEN`
4. Test endpoints directly from Swagger

## 🚀 Deployment

### Environment Variables

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=PROD_SERVER;Database=BugTrackingSystemDb;User ID=USERNAME;Password=PASSWORD;"
  },
  "Jwt": {
    "Key": "YOUR_SUPER_SECRET_PRODUCTION_KEY",
    "Issuer": "BugTrackingSystem",
    "Audience": "BugTrackingSystemUsers"
  }
}
```

### Docker Deployment

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["BugTrackingSystem.API.csproj", "."]
RUN dotnet restore "./BugTrackingSystem.API.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "BugTrackingSystem.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "BugTrackingSystem.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BugTrackingSystem.API.dll"]
```

## 📝 Error Handling

The API includes comprehensive error handling:

- **400 Bad Request**: Invalid input data
- **401 Unauthorized**: Missing or invalid token
- **403 Forbidden**: Insufficient permissions
- **404 Not Found**: Resource not found
- **500 Internal Server Error**: Server-side errors

All errors return structured JSON responses:
```json
{
  "status": 400,
  "message": "Invalid argument provided",
  "details": "Title is required",
  "timestamp": "2024-03-05T12:00:00Z",
  "path": "/api/issues"
}
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 📞 Support

For questions or support, please open an issue in the GitHub repository.

---

**Built with ❤️ using .NET 8**
