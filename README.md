# UserManagement
User Management API built using ASP.NET Core and Entity Framework Core. This API allows to perform CRUD (Create, Read, Update, Delete) operations on user records stored in a SQL Server database.

---

# Project Overview
This Project provides APIs to

- Create a new user
- Displays all users
- Display a user by Id
- Update the User data
- Delete user 
- Prevents Duplicate Email
- Validates requested Data
- Returns appropriate Http Status codes

---

# Technologies Used

- ASP.NET Core (.NET)
- Entity Framework Core
- SQL Server
- SQL Server Management Studio (SSMS)
- Swagger 
- Visual Studio 2026

---

# Prerequisites

Before running this project make sure that the following Softwares are installed:

- .NET SDK (Latest Version)
- Visual Studio 2022/2026
- SQL Server
- SQL Server Management Studio (SSMS)
- Git

Verify the installation:

```bash
dotnet --version
```
---

# Database Setup Instructions

## 1. Clone the Repository

```bash
git clone https://github.com/Adheebdpz/UserManagementApi.git
```

Navigate to the Project folder
```bash
cd UserManagementAPI
```
---

## 2. Configure the Database Connection

Open **appsettings.json** and update the connection string:

```json
"ConnectionStrings":{
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=UserManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
---

Replace the server name if your SQL Server instance is different.
---

## 3. Create the Database

Run the following command:

```bash
dotnet ef database update
```

This will automatically create the database and required tables.
---

# Entity Framework Migration Commands

## Create a Migration

```bash
dotnet ef migrations add InitialCreate
```

## Update the Database

```bash
dotnet ef database update
```

## Remove the Last Migration

```bash
dotnet ef migrations remove
```

## List Existing Migrations

```bash
dotnet ef migrations list
```

---

# Steps to run the API

## Restore Packages

```bash 
dotnet restore
```
## Build the Project

```bash
dotnet build
```

## Run the API

```bash
dotnet run
```

Alternatively, open the project in Visual Studio and Run the API. It will automatically restore packages, build and run.
---

# Swagger URL

Once the application is running, open:

```
http://localhost:5053/swagger
```

**Note:** Replace the port number with the one that displayed in your terminal or `launchSettings.json`.
---

