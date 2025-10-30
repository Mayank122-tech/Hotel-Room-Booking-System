# Hotel Room Booking System (ASP.NET Core MVC) - Demo

## What this is
A minimal ASP.NET Core MVC demo project for managing hotel rooms and bookings. It uses in-memory services (no database) for easy testing.

## Run locally (recommended)
Requirements: .NET 7 SDK or later.

1. Unzip the project.
2. Open a terminal in `HotelBooking` folder.
3. Run:
   ```
   dotnet restore
   dotnet run
   ```
4. Open `http://localhost:5000` or the URL shown in console.

## Notes
- Data is stored in-memory and resets when app restarts.
- Booking total price is computed from room price and nights.
- To add persistence, replace services with EF Core + a database.
