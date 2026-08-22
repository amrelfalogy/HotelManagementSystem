# Hotel Management System

Simple ASP.NET Core Web API and Angular application for managing hotel rooms and reservations.

## Requirements

- .NET 8 SDK
- SQL Server LocalDB or SQL Server Express
- Node.js and npm

## Run the API

From `backend/HotelManagementSystem`:

```bash
dotnet run --project HotelManagementSystem.Api --launch-profile https
```

The API base URL is `https://localhost:7222`. Swagger is available at `/swagger`.
On startup, EF Core applies migrations and the application seeds rooms, reservations, and a demo user.

## Run Angular

From `frontend/hotelManagementSystem`:

```bash
npm install
npm start
```

Open `http://localhost:4200`.

## Demo account

- Email: `admin@hotel.com`
- Password: `Admin@123`

## Main features

- JWT registration and login with protected API routes and SignalR.
- CQRS with MediatR: commands handle writes and queries handle reads.
- EF Core SQL Server code-first migrations.
- Room CRUD and date-range availability checks.
- Transactional reservation creation with overlap validation, calculated totals, and audit logging.
- Reservation cancellation and live SignalR updates.
- LINQ reports for top rooms, revenue, and occupancy.
- Angular route guard, JWT HTTP interceptor, forms, filters, and report screens.

## SignalR test

1. Start the API and Angular application.
2. Open two browser windows at `http://localhost:4200`.
3. Log in with the demo account in both windows.
4. Create or cancel a reservation in one window.
5. The other window refreshes its reservation/dashboard data and displays a toast.

## Design decisions

- Reservation dates use a half-open interval: check-in is included and check-out is excluded.
- A reservation overlaps another reservation when `newCheckIn < existingCheckOut` and `newCheckOut > existingCheckIn`.
- Reservation totals are calculated by the API from the room price and number of nights.
- The reservation and its audit row are added to the same EF Core transaction and saved together. SignalR broadcasts only after the transaction commits.
- The current user ID is taken from the JWT `NameIdentifier` claim, never from the request body.
