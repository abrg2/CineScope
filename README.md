# CineScope

Netflix-inspired movie discovery platform.

![Screenshot](https://i.imgur.com/7bmdodg.png)

## Tech Stack
- ASP.NET Core 10 MVC
- SQL Server
- Entity Framework Core
- ASP.NET Identity
- Razor views (basic MVC)
- Razor pages (Identity scaffold)
- Bootstrap 5

## Features

- Add, view, edit, delete, favorite movies
- Add, view, edit, delete movie reviews
- Search movies by title
- Search movies by genre/category
- Role-based authorization control (RBAC)
- User management
- Dark mode

## Usage

1. Run `Update-Database` in Package Manager Console
1. Run the application (CLI: `dotnet run`)

## Entity Relations

![Entity Relation Diagram](https://i.imgur.com/foncOoh.png)

## Roles

**Guest (implicit):**
- Browse movies
- Search
- View reviews

**Member:**
- Favorites
- Reviews
- Ratings

**Admin:**
- Everything guests and members can do, plus:
- Create, edit and delete movies
- Create, edit and delete reviews
- Manage users (change username and email)

## API Architecture

The project uses MVC and ASP.NET Identity architecture. Following controllers exist:

| Controller               | URL base     | Type                                       | Purpose                                    |
|--------------------------|--------------|--------------------------------------------|--------------------------------------------|
| Areas/Identity (pages)   | /Identity    | Razor pages (ASP.NET Identity scaffold)    | handles user authentication and sessions   |
| Favorites                | /Favorites   | Razor view/MVC                             | handles logged in user's movie favorites   |
| Movies                   | /Movies      | Razor view/MVC                             | handles movie details                      |
| Reviews                  | /Reviews     | Razor view/MVC                             | handles movie reviews                      |
| Users                    | /Users       | Razor view/MVC                             | handles users                              |