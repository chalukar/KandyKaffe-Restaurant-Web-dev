# 🍰 KandyKaffe Restaurant Management System

A full-stack microservices-based restaurant management system built with .NET 8, featuring a comprehensive web application for managing menu items, orders, customers, and more.

## 🎯 Project Overview

KandyKaffe is a modern restaurant management platform that demonstrates enterprise-level architecture patterns and best practices. The system is built using a microservices architecture, allowing for scalability, maintainability, and independent deployment of services.

## ✨ Key Features

- **🔐 Authentication & Authorization**: Secure JWT-based authentication with role-based access control
- **🍕 Product Management**: Comprehensive product catalog with categories and subcategories
- **🛒 Shopping Cart**: Real-time cart management with product customization
- **🎟️ Coupon System**: Flexible discount and promotion management
- **📦 Order Processing**: Complete order lifecycle management from placement to fulfillment
- **📧 Email Notifications**: Automated email notifications for order updates
- **🎁 Reward System**: Customer loyalty and rewards program
- **🌐 API Gateway**: Centralized API gateway using Ocelot for routing and load balancing
- **📊 Responsive Web UI**: Modern ASP.NET Core MVC web application

## 🏗️ Architecture

This project follows a **microservices architecture** pattern with the following services:

```
KandyKaffe/
├── KandyKaffe.GatewaySolution/          # API Gateway (Ocelot)
├── KandyKaffe.Services.AuthAPI/         # Authentication & User Management
├── KandyKaffe.Service.ProductAPI/       # Product Catalog
├── KandyKaffe.Service.CategoryAPI/      # Category Management
├── KandyKaffe.Services.CartAPI/         # Shopping Cart
├── KandyKaffe.Services.CouponAPI/       # Coupon & Discounts
├── KandyKaffe.Services.OrderAPI/        # Order Processing
├── KandyKaffe.Services.EmailAPI/        # Email Notifications
├── KandyKaffe.Services.RewardAPI/       # Customer Rewards
├── KandyKaffe.MessageBus/               # Service Bus Integration
└── KandyKaffeWeb_/                      # Web Application (MVC)
```

### Architecture Highlights

- **Microservices**: Each service is independently deployable and scalable
- **API Gateway**: Ocelot gateway for unified API access and routing
- **Service Bus**: Azure Service Bus for asynchronous messaging between services
- **Database per Service**: Each microservice has its own database for data isolation
- **RESTful APIs**: All services expose RESTful APIs with Swagger documentation

## 🛠️ Technology Stack

### Backend
- **.NET 8** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API development
- **Entity Framework Core** - ORM for database access
- **SQL Server** - Relational database
- **Azure Service Bus** - Message queue for inter-service communication
- **Ocelot** - API Gateway
- **AutoMapper** - Object-to-object mapping
- **JWT Bearer Authentication** - Secure token-based authentication

### Frontend
- **ASP.NET Core MVC** - Server-side rendering
- **Bootstrap 5** - Responsive UI framework
- **jQuery** - JavaScript library
- **DataTables** - Advanced table management

### DevOps & Tools
- **Swagger/OpenAPI** - API documentation
- **Azure App Service** - Cloud hosting
- **Git** - Version control
- **PowerShell** - Automation scripts

## 📋 Prerequisites

Before running this project, ensure you have:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or higher)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/)

### Optional
- [Azure Subscription](https://azure.microsoft.com/) (for Azure Service Bus)
- [Stripe Account](https://stripe.com/) (for payment processing)

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/chalukar/KandyKaffe-Restaurant-Web-dev.git
cd KandyKaffe-Restaurant-Web-dev
```

### 2. Configure Application Settings

Each microservice requires configuration. Follow the [SECURITY_SETUP.md](SECURITY_SETUP.md) guide to:

1. Copy example configuration files
2. Update connection strings
3. Configure JWT secrets
4. Set up external API keys (optional)

**Quick setup example:**

```powershell
# Copy example configurations
Copy-Item "KandyKaffe.Services.AuthAPI\appsettings.example.json" "KandyKaffe.Services.AuthAPI\appsettings.json"
# Repeat for other services...

# Edit appsettings.json files with your SQL Server connection string
```

### 3. Apply Database Migrations

Use the provided PowerShell script to create databases:

```powershell
.\apply-migrations.ps1
```

Or manually for each service:

```bash
cd KandyKaffe.Services.AuthAPI
dotnet ef database update
```

### 4. Run the Application

You can run all services using Visual Studio or individually:

**Option A: Visual Studio**
1. Open `KandyKaffeWeb.sln`
2. Set multiple startup projects (right-click solution → Properties)
3. Select all API projects + Gateway + Web
4. Press F5 to run

**Option B: Command Line**

```bash
# Run each service in separate terminals
cd KandyKaffe.Services.AuthAPI
dotnet run

cd KandyKaffe.Service.ProductAPI
dotnet run

# ... repeat for other services

cd KandyKaffeWeb_
dotnet run
```

### 5. Access the Application

- **Web Application**: `https://localhost:7777` (check launchSettings.json for actual port)
- **API Gateway**: `https://localhost:7000` (check Ocelot configuration)
- **Swagger UI**: Available for each API service (e.g., `https://localhost:7001/swagger`)

## 📁 Project Structure

```
├── KandyKaffe.GatewaySolution/
│   ├── Ocelot.json              # API Gateway routing configuration
│   └── Program.cs
│
├── KandyKaffe.Services.AuthAPI/
│   ├── Controllers/             # API endpoints
│   ├── Models/                  # Data models
│   ├── Data/                    # DbContext
│   ├── Services/                # Business logic
│   └── appsettings.example.json
│
├── KandyKaffeWeb_/
│   ├── Controllers/             # MVC controllers
│   ├── Views/                   # Razor views
│   ├── Models/                  # View models
│   ├── Service/                 # API service clients
│   └── wwwroot/                 # Static files
│
└── KandyKaffe.MessageBus/
    └── MessageBus.cs            # Service Bus implementation
```

## 🔒 Security

This repository follows security best practices:

- ✅ No secrets or API keys in source control
- ✅ Configuration via example files with placeholders
- ✅ Sensitive data excluded via `.gitignore`
- ✅ JWT-based authentication
- ✅ Role-based authorization

See [SECURITY_SETUP.md](SECURITY_SETUP.md) for detailed security configuration.

## 🧪 Testing

To build and verify the solution:

```bash
dotnet build
dotnet test
```

## 📚 API Documentation

Each microservice provides Swagger documentation:

- AuthAPI: `/swagger`
- ProductAPI: `/swagger`
- CartAPI: `/swagger`
- OrderAPI: `/swagger`
- etc.

## 🤝 Contributing

This is a portfolio/learning project. Feel free to:

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## 📄 License

This project is for educational and portfolio purposes. Feel free to use it as a reference for your own projects.

## 👤 Author

**Chaluka Rathnayake**

- LinkedIn: [linkedin.com/in/chalukar](https://linkedin.com/in/chalukar)
- GitHub: [@chalukar](https://github.com/chalukar)

## 🙏 Acknowledgments

- Built as a comprehensive demonstration of microservices architecture
- Inspired by real-world restaurant management systems
- Uses modern .NET practices and patterns

---

⭐ If you find this project helpful, please give it a star!