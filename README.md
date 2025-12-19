# FlightOps - Live Flight Surveillance & Management System

FlightOps is a premium, high-performance web application designed for real-time flight surveillance, route management, and operational monitoring. Built with **ASP.NET Core 8**, **Entity Framework Core**, and **SignalR**, it delivers a seamless, theme-aware experience for aviation operations teams.

## 🚀 Key Features

- **Live Surveillance**: Real-time tracking of flights across a global network with automated updates.
- **Route Management**: Define fixed route baselines and dispatch flights with a single click.
- **Intelligent Data Simulation**: Background services automatically generate realistic flight telemetry and disruption events.
- **Advanced Security**: Role-Based Access Control (RBAC) with dedicated Admin and Standard User profiles.
- **Premium UI/UX**: Dynamic dark/light mode, glassmorphism aesthetics, and responsive charts.

---

## 🛠️ Prerequisites

Before running the application, ensure you have the following installed:

1.  **[.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)**
2.  **SQL Server (LocalDB)** - Usually installed automatically with Visual Studio.
3.  **Visual Studio 2022** (Recommended) or VS Code.

---

## 📦 Getting Started

### 1. Clone the Repository
```bash
git clone https://github.com/Shujah-Abdur-Rafay/FlightOps.git
cd FlightOps
```

### 2. Database Configuration
The application uses **SQL Server LocalDB**. By default, it expects a connection string pointing to `(localdb)\MSSQLLocalDB`.

**Automatic Migration:**
The application is configured to automatically attempt database migration and seeding on its first run. Simply run the app, and it will try to create the tables for you.

**Manual Database Setup (If Auto fails):**
If the application starts but encounters a "Table not found" or "Invalid object name" error, run the following script in your SQL Server instance (`(localdb)\MSSQLLocalDB` -> `FlightOpsDB`):

```sql
-- Create necessary tables and seed initial data
-- Refer to the 'Database Setup Script' section below for the full SQL.
```

### 3. Build & Run
**Using Visual Studio:**
- Open the `.slnx` or `.csproj` file.
- Press **F5** to start the application.

**Using Command Line:**
```bash
cd FlightOps
dotnet rebuild
dotnet run
```

---

## 🔐 Credentials

Use the following accounts to access the system:

| Username | Password | Role |
| :--- | :--- | :--- |
| **admin** | `admin123` | Administrator |
| **demo** | `demo123` | Standard User |

---

## 🧪 Database Setup Script

If the automatic migration fails, execute this script in **SQL Server Management Studio (SSMS)** or Visual Studio's **SQL Server Object Explorer**:

```sql
USE [FlightOpsDB];
GO

-- Create Tables
CREATE TABLE [Aircrafts] ( [AircraftId] INT IDENTITY(1,1) PRIMARY KEY, [Registration] NVARCHAR(20), [Type] NVARCHAR(50), [Capacity] INT, [Status] NVARCHAR(50) );
CREATE TABLE [Airports] ( [AirportCode] NVARCHAR(5) PRIMARY KEY, [Name] NVARCHAR(100) NOT NULL, [City] NVARCHAR(100) NOT NULL, [Country] NVARCHAR(100) NOT NULL, [Latitude] FLOAT, [Longitude] FLOAT, [TimeZone] NVARCHAR(50) NOT NULL );
CREATE TABLE [FixedRoutes] ( [Id] INT IDENTITY(1,1) PRIMARY KEY, [FlightNumber] NVARCHAR(10) NOT NULL UNIQUE, [Origin] NVARCHAR(5) NOT NULL, [Destination] NVARCHAR(5) NOT NULL, [StdDepartureTime] TIME(7) NULL, [StdArrivalTime] TIME(7) NULL );
CREATE TABLE [Flights] ( [Id] INT IDENTITY(1,1) PRIMARY KEY, [FlightNumber] NVARCHAR(10) NOT NULL, [AircraftId] INT FOREIGN KEY REFERENCES Aircrafts(AircraftId), [DepartureAirport] NVARCHAR(5) NOT NULL, [ArrivalAirport] NVARCHAR(5) NOT NULL, [ScheduledDeparture] DATETIME, [ScheduledArrival] DATETIME, [Status] NVARCHAR(50), [DelayMinutes] INT, [Remarks] NVARCHAR(500) );
CREATE TABLE [Users] ( [Id] INT IDENTITY(1,1) PRIMARY KEY, [Username] NVARCHAR(255) NOT NULL, [Password] NVARCHAR(MAX) NOT NULL, [Role] NVARCHAR(50) NOT NULL, [CreatedAt] DATETIME2 NOT NULL DEFAULT GETUTCDATE() );
GO

-- Insert Initial Data
INSERT INTO [Users] (Username, Password, Role) VALUES ('admin', 'admin123', 'Admin'), ('demo', 'demo123', 'User');
GO
```

---

## 📈 Technical Summary

- **Backend**: C# ASP.NET Core 8 Razor Pages & Web API
- **Database**: Entity Framework Core with SQL Server
- **Real-time**: SignalR for live telemetry updates
- **Frontend**: Vanilla JS with Chart.js, Leaflet.js, and Custom CSS-based Design System
- **Services**: Background Hosting Services for data simulation and flight status updates
