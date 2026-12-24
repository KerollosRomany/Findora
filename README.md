<h1 align="center">Findora</h1>

<p align="center">
  Find the right place to study — cafés, libraries and workspaces — in one place.
</p>

<p align="center">
  <img alt=".NET 10.0" src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" />
  <img alt="ASP.NET Core MVC" src="https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white" />
  <img alt="EF Core 10.0" src="https://img.shields.io/badge/EF%20Core-10.0-512BD4?logo=nuget&logoColor=white" />
  <img alt="SQL Server code-first" src="https://img.shields.io/badge/SQL%20Server-code--first-CC2927?logo=microsoftsqlserver&logoColor=white" />
  <img alt="ASP.NET Identity role-based" src="https://img.shields.io/badge/ASP.NET%20Identity-role--based-0078D4?logo=dotnet&logoColor=white" />
  <img alt="Bootstrap 5.3" src="https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap&logoColor=white" />
  <img alt="Status in progress" src="https://img.shields.io/badge/status-in%20progress-ee5a00" />
</p>

---

## About

Students in Egypt usually look for a place to study by jumping between Google Maps, social media posts and friends' recommendations. **Findora** brings student-friendly places together in one searchable platform, so finding a quiet café with Wi-Fi or a library with printing takes a minute instead of an hour.

Visitors can browse and filter places. Registered students can review places, save favourites and suggest new ones. Admins manage the platform from a dedicated dashboard.

> **A note on how it was built:** the backend (models, EF Core configurations and migrations, services, view models and controllers) is designed and written by me. The front end (Razor views, CSS and JavaScript) was built with AI assistance, so I could focus on the application logic and data layer.

<!--
## Screenshots

Uncomment this section after adding the images to docs/screenshots/.

| Home | Explore |
|---|---|
| ![Home](docs/screenshots/home.png) | ![Explore](docs/screenshots/explore.png) |

| Place details | Suggest a place |
|---|---|
| ![Place details](docs/screenshots/details.png) | ![Suggest a place](docs/screenshots/suggest.png) |

| Admin dashboard |
|---|
| ![Admin dashboard](docs/screenshots/admin-dashboard.png) |
-->

## Features

**For everyone**
- Explore places with filters: name, governorate, city and amenities, with paging
- Place details: photos, address, opening hours with an "open now" indicator, amenities, average rating and student reviews

**For students**
- Register and log in with role-based access
- Write, edit and delete reviews (1–5 stars)
- Save places to a favourites list
- Suggest a new place and track its status (Pending, Approved, Rejected); approved suggestions link to the real place

**For admins**
- Admin area protected by role (`Admin`)
- Dashboard with platform numbers: places, students, reviews and suggestions by status
- Role-aware login: admins land on the dashboard, students on the site

## Tech stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC on .NET 10 |
| Data access | Entity Framework Core 10, code-first migrations |
| Database | SQL Server |
| Authentication | ASP.NET Core Identity (roles: `Admin`, `Student`) |
| UI | Razor views, Bootstrap 5.3, Bootstrap Icons, vanilla JavaScript |

## Architecture

The code follows a simple layered flow, so controllers stay thin and the logic is easy to test and change:

```
Request → Controller → Service → AppDbContext (EF Core) → SQL Server
                ↓
            ViewModel → Razor View
```

- **Controllers** handle HTTP only: validation state, redirects and choosing the view.
- **Services** (behind interfaces, registered with dependency injection) hold the business rules and queries.
- **ViewModels** shape the data for each page, so entities are never exposed to views or bound directly from forms.
- **Areas/Admin** keeps the admin controllers and views separate from the public site.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (Express, Developer or LocalDB)
- EF Core CLI tool: `dotnet tool install --global dotnet-ef`

### Run locally

```bash
# 1. Clone and enter the web project folder
git clone https://github.com/KerollosRomany/Findora.git
cd Findora/Findora

# 2. Choose your own admin password (stored in User Secrets, outside the repo)
dotnet user-secrets set "Admin:Password" "<your-password>"

# 3. Create the database
dotnet ef database update

# 4. Run
dotnet run --launch-profile https
```

Then open **https://localhost:7052**.

Notes:

- **Connection string:** `appsettings.Development.json` uses `Server=.;Database=FindoraDb;Trusted_Connection=True`. If your SQL Server instance has another name (for example `(localdb)\MSSQLLocalDB`), change the `DefaultConnection` value.
- **Admin password:** you choose it. It needs at least 8 characters, with an uppercase letter, a lowercase letter and a digit. The app will not start without `Admin:Password`, because it creates the admin account on first run. Passwords are never stored in the repository.
- **Seed data:** on startup the app creates the roles, the admin account, governorates and cities, amenities and a set of sample places with photos (`wwwroot/images/Seed`).
- **Admin login:** use the email `KerollosRomany@findora.com` with the password you set in step 2.
- **Visual Studio:** open `FindoraWebApp.slnx`, set `Findora` as the startup project and press F5.

## Roles

| Capability | Guest | Student | Admin |
|---|:---:|:---:|:---:|
| Browse and filter places | ✅ | ✅ | ✅ |
| View place details and reviews | ✅ | ✅ | ✅ |
| Write, edit and delete own reviews | | ✅ | |
| Favourite places | | ✅ | |
| Suggest places | | ✅ | |
| Admin dashboard | | | ✅ |

## Project structure

```
Findora/
├── Areas/Admin/          # Admin controllers and views
├── Configurations/       # EF Core entity configurations (Fluent API)
├── Controllers/          # Public site controllers
├── Data/                 # DbContext and seeders
├── Enums/
├── Migrations/
├── Models/               # Entities
├── Services/             # Business logic (+ Interfaces/)
├── ViewModels/           # Page and form models
├── Views/
└── wwwroot/              # CSS, JS and images
```

## Roadmap

- [x] Authentication with roles (Admin, Student)
- [x] Explore, filters and place details
- [x] Reviews and favourites
- [x] Place suggestions with status tracking
- [x] Admin dashboard
- [ ] Admin: manage places (add, edit, delete, photo upload)
- [ ] Admin: review and approve or reject suggestions
- [ ] Admin: moderate reviews and students (block and unblock)
- [ ] Custom 404 and 403 pages
- [ ] Live demo deployment

## Author

**Kerollos Romany** — .NET Backend Developer

[GitHub](https://github.com/KerollosRomany) · [LinkedIn](https://linkedin.com/in/kerollos-romany)
