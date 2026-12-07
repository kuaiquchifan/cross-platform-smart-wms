[![English](https://img.shields.io/badge/README-English-2ea44f?style=for-the-badge)](README.md)
[![中文](https://img.shields.io/badge/README-中文-ffb703?style=for-the-badge)](README_zh.md)

# Cross-Platform Smart WMS

A cross-platform smart warehouse management system prototype built with **.NET 9, .NET MAUI, ASP.NET Core, Entity Framework Core, and PostgreSQL**. The project uses a front-end/back-end separation architecture, combining a MAUI desktop client, RESTful Web API, JWT authentication, and a relational database to provide a unified solution for user management, inventory inquiries, inbound and outbound operations, master data maintenance, statistical reports, and message notifications.

The project uses a front-end/back-end separation architecture:

- `myclient`: .NET MAUI Windows client
- `myserver`: ASP.NET Core Web API
- PostgreSQL: business data storage
- JWT: user authentication and API authorization

## Features

### Client（Frontend）

- User registration, login, and logout
- User profile viewing and updating
- User password modification
- WMS dashboard
- Real-time inventory overview
- Inbound operations dashboard
- Outbound operations dashboard
- Master data for warehouses, locations, materials, and business partners
- Report statistics and operation log queries
- Message center, message filtering, and read status management
- Local persistence of JWT tokens

### Back End

- PostgreSQL data persistence
- Entity Framework Core migrations
- JWT Bearer authentication
- ASP.NET Core Identity password hashing
- User and role model
- Models for warehouses, locations, materials, inventory, and inventory transactions
- Models for inbound orders, shelving, outbound orders, and picking
- Models for stock counting, transfers, inventory warnings, messages, scanning records, and operation logs
- Demo business data initialization

## Technology Stack

| Module                              | Technology                                     |
| ----------------------------------- | ---------------------------------------------- |
| Client                              | .NET MAUI 9                                    |
| UI Architecture                     | MVVM                                           |
| Navigation and Dependency Injection | Prism.DryIoc.Maui                              |
| UI Components                       | CommunityToolkit.Maui, Syncfusion.Maui.Toolkit |
| Back End                            | ASP.NET Core 9                                 |
| ORM                                 | Entity Framework Core 9                        |
| Database                            | PostgreSQL                                     |
| Authentication                      | JWT Bearer                                     |
| Password Protection                 | ASP.NET Core PasswordHasher                    |
| API Documentation Format            | OpenAPI                                        |

## Project Structure

```text
cross-platform-smart-wms
├── myclient                          # MAUI client
│   ├── Dtos                          # Client request and response models
│   ├── Models                        # Client models such as menu items
│   ├── Platforms                     # Platform code for Windows, Android, iOS, etc.
│   ├── Resources                     # Images, fonts, styles, and resources
│   ├── Services                      # API, authentication, storage, and warehouse services
│   ├── ViewModels                    # MVVM view models
│   ├── Views                         # Login, dashboard, and business pages
│   ├── MauiProgram.cs                # Dependency injection and application startup configuration
│   └── myclient.csproj
├── myserver                          # ASP.NET Core server
│   ├── Authentication                # JWT configuration and token service
│   ├── Controllers                   # Web API controllers
│   ├── Data                          # DbContext and demo data initialization
│   ├── Dtos                          # API request and response models
│   ├── Migrations                    # EF Core migrations
│   ├── Models                        # WMS domain models
│   ├── appsettings.json
│   ├── Program.cs                    # Service registration and startup entry point
│   └── myserver.csproj
└── cross-platform-smart-wms.sln
```

## Prerequisites

.NET 9 SDK
PostgreSQL
Visual Studio 2022 or Visual Studio 2026
.NET MAUI workload
Windows 10 version 1809 or later
Visual Studio Code

### Install the MAUI Workload

```shell
dotnet workload install maui-windows
```

### Database Migrations

Navigate to the server directory and restore the local EF Core tool:

```shell
cd myserver
dotnet tool restore
dotnet ef database update
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Initialize Demo Data

The project provides a --seed-demo argument for creating a complete set of WMS demo data.

```shell
cd myserver
dotnet run --launch-profile http -- --seed-demo
```

## Run the Project

### Start the Back End

```shell
cd myserver
dotnet restore
dotnet run --launch-profile http
```

### Start the Windows Client (Front End)

Run the following commands in another terminal:

```shell
cd myclient
dotnet restore
dotnet run -f net9.0-windows10.0.19041.0
```

## License

This project is open source and is distributed under the **Apache 2.0** license.

## Author and Acknowledgements

Author: Junliang Li   
Email: 940747544@qq.com
