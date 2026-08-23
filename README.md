# Hotel Management System

Simple hotel management application built with ASP.NET Core Web API, Entity Framework Core, MediatR/CQRS, JWT authentication, SQL Server, SignalR, and Angular.

## Requirements

- .NET 8 SDK
- SQL Server LocalDB, SQL Server Express, or SQL Server
- Node.js and npm
- A modern browser

## Project Structure

```text
backend/HotelManagementSystem
  HotelManagementSystem.Api            HTTP API, authentication, middleware, SignalR hub
  HotelManagementSystem.Application   CQRS commands, queries, DTOs, and hub contracts
  HotelManagementSystem.Domain        Domain entities
  HotelManagementSystem.Infrastructure EF Core context, migrations, and seed data
  HotelManagementSystem.Tests         Backend business-rule tests

frontend/hotelManagementSystem         Angular application
```

## Database Configuration

The local development connection string is in:

```text
backend/HotelManagementSystem/HotelManagementSystem.Api/appsettings.json
```

The default connection uses LocalDB:

```text
Server=(localdb)\mssqllocaldb;Database=HotelManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

The API applies EF Core migrations on startup and seeds the database when required. The seed data includes rooms, sample reservations, and this demo account:

- Email: `admin@hotel.com`
- Password: `Admin@123`

The JWT secret in `appsettings.json` is for local assessment/demo use. Use user secrets or environment variables for a deployed environment.

## Run the API

From `backend/HotelManagementSystem`:

```bash
dotnet restore HotelManagementSystem.slnx
dotnet run --project HotelManagementSystem.Api --launch-profile https
```

API base URL:

```text
https://localhost:7222
```

Swagger:

```text
https://localhost:7222/swagger
```

## Run Angular

From `frontend/hotelManagementSystem`:

```bash
npm install
npm start
```

Open:

```text
http://localhost:4200
```

The Angular development environment uses:

```text
API: https://localhost:7222
SignalR: https://localhost:7222/hotelHub
```

## Main Features

- User registration and login with JWT.
- Protected API routes and Angular route guard.
- Room create, update, delete, list, and details.
- Room availability search by type, price, and date range.
- Reservation create, list, filtering, details, and cancellation.
- Server-side reservation total calculation.
- Overlap prevention for confirmed reservations.
- Adjacent reservation dates are allowed.
- Cancelled reservations do not block room availability.
- Audit logs for room and reservation changes.
- Top-room, revenue, and occupancy reports.
- SignalR live updates for rooms and reservations.
- Angular live refresh and toast notifications.

## Business Rules

- Check-in cannot be in the past.
- Check-out must be after check-in.
- Reservation dates use a half-open interval: check-in is included and check-out is excluded.
- Reservations overlap when `newCheckIn < existingCheckOut` and `newCheckOut > existingCheckIn`.
- A confirmed reservation blocks a room for its selected dates.
- A cancelled reservation does not block a room.
- Reservation totals are calculated by the API from nights multiplied by room price.
- A room with future confirmed reservations cannot be deleted.
- The current user ID is read from the JWT `NameIdentifier` claim.

## SignalR Two-Browser Verification

1. Start the API and Angular application.
2. Open two browser windows at http://localhost:4200.
3. Log in with the demo account in both windows, or two users in differet windows.
4. Create or cancel a reservation in one window.
5. The other window refreshes its reservation/dashboard data and displays a toast.

## Build and Test

Backend build:

```bash
dotnet build HotelManagementSystem.slnx --no-restore
```

Backend tests:

```bash
dotnet test HotelManagementSystem.slnx --no-restore
```

Frontend build:

```bash
cd ../../frontend/hotelManagementSystem
npm run build
```

Frontend tests:

```bash
npm test -- --watch=false --browsers=ChromeHeadless --reporters=progress
```

The backend test project currently covers the main availability rules. The Angular tests cover authentication/services, reports, and date-based availability behavior.

## Design Decisions

- CQRS is implemented with MediatR: commands handle writes and queries handle reads.
- API validation uses data annotations for request shape validation and handler checks for business rules.
- Business changes and audit records are saved together before SignalR events are broadcast.
- Reservation creation uses a serializable transaction and checks overlaps inside the transaction.
- Angular uses constructor injection, RxJS observables, normal subscriptions, `ngOnInit`, and `ngOnDestroy`.
