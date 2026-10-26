<<<<<<< HEAD
Content from GitHub
=======
Your local README content
>>>>>>> 79517b4 (add readme file)<<<<<<< HEAD

=======
# ✈️ Flight Reservation System

A console-based flight reservation application built with **C# (.NET 9)**, **Entity Framework Core**, and **SQL Server**. It lets an operator manage aircraft, airports, flights, passengers, price rules, reservations, and tickets, and generate revenue reports.

The project is organized in a clean **layered architecture** with dependency injection, a generic repository, DTOs, and AutoMapper.

---

## Features

- **Aircraft management**: add, update, remove, filter by status, view an aircraft's flights
- **Airport management**: CRUD, find by code, search
- **Flight management**: create, update, cancel, search by route/date/class/price, view available seats
- **Passenger management**: register and manage passengers
- **Price rules**: per-flight, per-class (Economy / Business) base price and discount percentage
- **Reservations**: create with multiple tickets, confirm, cancel, expire, look up by code, passenger, flight, status, or date range
- **Tickets**: book additional tickets, cancel, seat availability check
- **Reports**: revenue per flight, total revenue, sold ticket count, available seats

## Business rules

- A flight can only be booked while its status is `Scheduled` or `Boarding`.
- A seat cannot be booked twice on the same flight (cancelled tickets free the seat).
- Seat capacity per class is checked against the aircraft's Economy / Business seat counts.
- Only `Active` aircraft can be assigned to flights; departure and arrival airports must differ; arrival must be after departure; flight numbers are unique.
- Reservation lifecycle: `Pending` → `Confirmed`, or `Cancelled` / `Expired`.
- Final ticket price = `BasePrice × (1 − DiscountPercentage / 100)`. Both base and final price are stored on the ticket.
- Reservation creation and cancellation run inside **database transactions** (rollback on failure).
- Cancelled tickets are excluded from revenue and seat counts.

## Architecture

```
FlightReservationSystem
├── FlightReservationSystem.Entity         # Entities, enums, base/audit classes
├── FlightReservationSystem.DataAccess     # DbContext, EF configurations, migrations, generic repository
├── FlightReservationSystem.Business       # Services, interfaces, DTOs, AutoMapper profile
└── FlightReservationSystem.Presentation   # Console UI, DI setup (Program.cs)
```

Dependencies flow one way: **Presentation → Business → DataAccess → Entity**. The UI only talks to service interfaces (e.g. `IReservationService`), never directly to the database.

### Data model

```
Aircraft 1───* Flight *───1 Airport (departure)
                  │    *───1 Airport (arrival)
                  ├──* FlightPriceRule
                  └──* Reservation *───1 Passenger
                            └──* Ticket
```

| Entity | Key fields |
|---|---|
| Aircraft | Model, RegistrationNumber, Capacity, BusinessClassSeats, EconomyClassSeats, Status |
| Airport | Name, Code, City, Country |
| Flight | FlightNumber (unique), Aircraft, Departure/Arrival airport and time, Status |
| FlightPriceRule | Flight, ClassType, BasePrice, AvailableSeatLimit, DiscountPercentage |
| Passenger | FullName, PassportNumber, Email, PhoneNumber, DateOfBirth |
| Reservation | ReservationCode, Passenger, Flight, TotalPrice, Status |
| Ticket | Reservation, SeatNumber, ClassType, BasePrice, FinalPrice, Status |

## Tech stack

| Area | Technology |
|---|---|
| Language / runtime | C#, .NET 9 |
| ORM | Entity Framework Core 9 (SQL Server provider, Fluent API, migrations) |
| Mapping | AutoMapper 16 |
| Hosting / DI | Microsoft.Extensions.Hosting |
| Database | Microsoft SQL Server |

## Getting started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local install, or Docker)
- Optional: Visual Studio 2022+ or JetBrains Rider

### 1. Clone the repository

```bash
git clone <your-repository-url>
cd FlightReservationSystem
```

### 2. Start SQL Server (Docker example)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=<YourStrong!Password>" \
  -p 1434:1433 --name flight-sql -d mcr.microsoft.com/mssql/server:2022-latest
```

### 3. Configure the connection string

Edit `FlightReservationSystem.Presentation/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1434;Database=FlightReservationSystem;User Id=sa;Password=<YourPassword>;TrustServerCertificate=True;"
  }
}
```

> ⚠️ **Do not commit real passwords.** Use [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) or environment variables for your own setup.

### 3. Create the database

```bash
dotnet tool install --global dotnet-ef   # once, if not installed

dotnet ef database update \
  --project FlightReservationSystem.DataAccess \
  --startup-project FlightReservationSystem.Presentation
```

### 4. Run the application

```bash
dotnet run --project FlightReservationSystem.Presentation
```

## Usage

The main menu offers:

```
1. Aircraft Management
2. Airport Management
3. Flight Management
4. Passenger Management
5. Reservation Management
6. Ticket Management
7. Flight Price Rule Management
8. Reports
0. Exit
```

### Typical workflow

1. Add an **aircraft** and two **airports**.
2. Create a **flight** and add **price rules** for Economy and/or Business.
3. Register a **passenger**.
4. Create a **reservation** with one or more seats (status: `Pending`).
5. **Confirm** the reservation.
6. View **reports** (revenue, sold tickets, available seats).

## Key code to look at

| File | Why it's interesting |
|---|---|
| `Business/Services/Implementations/ReservationService.cs` | Validation, transactions, seat and capacity checks, pricing |
| `Business/Services/Implementations/FlightService.cs` | Dynamic flight search with optional filters |
| `DataAccess/Repositories/Implementation/GenericRepository.cs` | One reusable repository for every entity |
| `DataAccess/Configurations/` | Fluent API: unique indexes, restricted deletes, decimal precision |
| `Presentation/Program.cs` | Dependency injection and app startup |

## Known limitations / future improvements

- Seat booking is not fully protected against two simultaneous requests; adding a unique index on (flight, seat number) would close this gap.
- The price calculation is repeated in several services and could be centralized.
- Console UI only; a Web API or web front end could reuse the Business layer unchanged.
- No automated tests yet; service interfaces make unit testing with mocks straightforward.
- No authentication or user roles.

## Author

Your Name · Your University / Course · 2026
>>>>>>> 79517b4 (add readme file)
