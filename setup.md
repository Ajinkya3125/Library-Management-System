# LibrarySystem Backend - Developer Setup Guide

Welcome to the **LibrarySystem** backend project! This guide will walk you through the steps to get the project up and running on your local machine using Visual Studio 2026.

## Prerequisites

Before getting started, ensure you have the following installed on your system:
1. **Visual Studio 2026**: Make sure the **ASP.NET and web development** workload is selected during installation.
2. **.NET 8.0 SDK** (Installed by default with VS 2026).
3. **PostgreSQL**: Install PostgreSQL on your machine (or use a Docker container/cloud instance).
4. **pgAdmin** (Optional but recommended): For managing your PostgreSQL databases visually.

---

## 1. Getting Started

1. **Clone the Repository**: Clone this repository to your local machine.
2. **Open the Project**: Navigate to the cloned folder and open the `LibrarySystem.slnx` (or `LibrarySystem.sln`) file in **Visual Studio 2026**.
3. Visual Studio will automatically start restoring the NuGet packages for both the `LibrarySystem.API` and `LibrarySystem.Shared` projects.

---

## 2. Database Configuration

The application requires a PostgreSQL database to run.

1. In Visual Studio, expand the **LibrarySystem.API** project in the Solution Explorer.
2. Open the `appsettings.json` file.
3. Locate the `ConnectionStrings` section:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Database=LibrarySystem;Username=postgres;Password=root"
   }
   ```
4. Update the `Username` and `Password` to match your local PostgreSQL credentials.

---

## 3. Entity Framework Core Setup

We use Entity Framework Core for our database operations. You need to apply the database migrations to create the tables in your local PostgreSQL instance.

### Option A: Using the Package Manager Console (PMC) in Visual Studio
1. In Visual Studio, go to **Tools** > **NuGet Package Manager** > **Package Manager Console**.
2. At the top of the console window, set the **Default project** dropdown to `LibrarySystem.Shared`.
3. Run the following command to update the database:
   ```powershell
   Update-Database
   ```

### Option B: Using the .NET CLI
If you prefer the command line, open a terminal in the `LibrarySystem.API` directory.
1. First, ensure you have the global `dotnet-ef` tool installed:
   ```bash
   dotnet tool install --global dotnet-ef
   ```
2. Run the database update command (ensure your current directory is `LibrarySystem.API`):
   ```bash
   dotnet ef database update --project ../LibrarySystem.Shared --startup-project .
   ```

Both options will connect to your PostgreSQL instance, create a database called `LibrarySystem`, and populate it with tables and default seed data (including the `admin` user).

---

## 4. Running the Application

1. In Visual Studio, ensure that **LibrarySystem.API** is set as your **Startup Project** (it should be bold in the Solution Explorer. If not, right-click it and select "Set as Startup Project").
2. Click the **Start** button (the green play button) or press `F5` to run the application in Debug mode.
3. Your default web browser should open automatically displaying the **Swagger UI**, which provides interactive documentation and allows you to test the API endpoints easily.

### Default Seed Data
When the database is created, it seeds the following Superintendent account:
- **Username**: `admin`
- **Password**: `root`

You can use these credentials to get a JWT token from the `/api/auth/login` endpoint.

Happy Coding!
