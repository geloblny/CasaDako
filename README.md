# Casa Dako – Resort Management & Booking System
C# Windows Forms (.NET 8) + MongoDB.Driver

## Setup
1. Install **Visual Studio 2022** (".NET desktop development" workload) and the **.NET 8 SDK**.
2. Install **MongoDB Community Server** (https://www.mongodb.com/try/download/community) – it runs on `mongodb://localhost:27017`.
   (Optional: MongoDB Compass to browse the data.)
3. Open `CasaDako.csproj` in Visual Studio. NuGet restores `MongoDB.Driver` and `BCrypt.Net-Next` automatically
   (or: `dotnet add package MongoDB.Driver` / `dotnet add package BCrypt.Net-Next`).
4. Edit `appsettings.json` if your MongoDB is elsewhere (Atlas string, different port, etc.).
5. Press **F5**. On first run the database `CasaDako` and all 9 collections are created and seeded automatically
   (rates, amenities, resort info, sample reviews, one promo, and the admin account).

## Admin login
Username `admin` / Password `admin123` (stored as a BCrypt hash). Change it after first login by replacing the hash in `Admins`.

## Photos
Drop images in `Resources/` and set the path (e.g. `Resources\hero.jpg`) in Admin > Resort Information (hero photo)
or in Admin > Prices & Deals > Edit (offer photos).
