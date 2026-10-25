# FlightReservationSystem.Presentation

This folder contains a console presentation layer that calls the Business service interfaces.

## Before using
1. Copy `Program.cs` into your existing `FlightReservationSystem.Presentation` project.
2. Copy the `Menus` folder into that project.
3. Keep your existing `.csproj` and `appsettings.json`.
4. Ensure the Presentation project references Business and DataAccess.
5. Ensure the appsettings.json connection string key is `DefaultConnection`.
6. Build the solution and correct any mismatches between the actual DTO/interface names and the assumptions in this sample.

## Important
The menu assumes the service interfaces and DTO namespaces shown in the code. The project was generated from the interface signatures discussed in chat, not compiled against your local repository. In particular, check:
- IAirportService method names and return types.
- DTO property names and namespaces.
- Whether AddAutoMapper is supported by your installed AutoMapper package.
- Whether the service registrations use the exact implementation class names.
- Your actual AppDbContext and GenericRepository namespaces.

The generic DTO reader prompts for simple writable DTO properties. It intentionally skips nested properties; reservation ticket requests are handled explicitly.
