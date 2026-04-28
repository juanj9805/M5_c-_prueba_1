![ Banner](banner-readme.png)

# YourProjectName

A clean ASP.NET Core MVC application with a service layer, Entity Framework Core, and transactional email via MailKit/SMTP.

[![C#](https://img.shields.io/badge/C%23--blueviolet?logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core--green?logo=dotnet)](https://dotnet.microsoft.com/)
[![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework%20Core--blue?logo=dotnet)](https://learn.microsoft.com/en-us/ef/core/)
[![MailKit](https://img.shields.io/badge/MailKit--orange?logo=maildotru)](https://github.com/jstedfast/MailKit)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow)](LICENSE)
[![Build](https://img.shields.io/badge/build-passing-brightgreen)]()

---

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
    - [Prerequisites](#prerequisites)
    - [Installation](#installation)
    - [Configuration](#configuration)
- [Email Service](#email-service)
- [Contributing](#contributing)
- [License](#license)

---

## Features

- **MVC Pattern** — clear separation of concerns between Controllers, Views, and Models
- **Service Layer** — business logic isolated behind interfaces and registered via Dependency Injection
- **Entity Framework Core** — code-first migrations and repository access
- **Input Validation** — Data Annotations + server-side model validation

---

## Tech Stack

| Technology                   |
| ---------------------------- |
| ASP.NET Core MVC (.NET 10)   |
| C#                           |
| Entity Framework Core 9      |
| Pomelo.EntityFrameworkCore.MySql 9 |
| MySQL                        |

---

## Project Structure

```
YourProjectName/
│       ├── Controllers/
│       │   ├── BookingController.cs
│       │   ├── HomeController.cs
│       │   ├── SportSpaceController.cs
│       │   └─ UserController.cs
│       ├── Data/
│       │   ├── MysqlDbContext.cs
│       │   └── EmailService.cs
│       ├── Docs/
│       │   └── DOcs/
│       ├── Models/
│       │   └── ContactViewModel.cs
│       ├── Interfaces/
│       │   ├── ICruController.cs
│       │   └── ICruService.cs
│       ├── Migrations/
│       │   └── MIgrations.cs
│       ├── Models/
│       │   ├── User.cs
│       │   ├── Booking.cs
│       │   ├── SportSpace.cs
│       │   └── ErrorVIewModel.cs
│       ├── Services/
│       │   ├── BookingService.cs
│       │   ├── SportSpaceService.cs
│       │   └── UserService.cs
│       ├── Views/
│       │   ├── Home/
│       │   ├── User/
│       │   ├── Booking/
│       │   ├── SportSpace/
│       │   └── Shared/
│       ├── appsettings.json
│       └── Program.cs
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- An SMTP account (Gmail, Outlook, Mailtrap, etc.)
- MySQL server (adjust connection string as needed)

### Installation

```bash
git clone https://github.com/juanj9805/M5_c-_prueba_1
cd M5_c-_prueba_1
dotnet ef database update --project src/YourProjectName.Web
dotnet run --project src/YourProjectName.Web
```

### NuGet Packages

```bash
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 9.*
dotnet add package Microsoft.EntityFrameworkCore --version 9.*
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.*
```

### Configuration

Copy the template and fill in your credentials. **Never commit real secrets.**

```jsonc
// appsettings.json
{
    "ConnectionStrings": {
      "MysqlConnection": "Server=204.168.212.239;Port=3390;Database=test;User=root;Password=password"
    }
}
```
