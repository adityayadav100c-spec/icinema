# ICinema

ICinema is a simple ASP.NET Core MVC movie catalog website built in C#.

## Overview

This repository contains a lightweight movie discovery frontend and an admin portal for managing movie listings without external database dependencies. The app uses an in-memory movie service for sample data, making it easy to run locally.

## Features

- Modern bluish cinema-themed UI
- Browse movie listings with filters for genre, category, rating, and year
- Featured picks and popular categories sections
- Admin interface for create, edit, delete, and details pages
- Uses ASP.NET Core MVC with Razor views

## Run locally

1. Open `ICinema.slnx` in Visual Studio, or run from the repository root.
2. From the command line:
   ```powershell
   cd "C:\Users\adity\OneDrive\Desktop\icinema"
   dotnet build
   dotnet run --project ICinema.Web\ICinema.Web.csproj
   ```
3. Open the browser at the displayed URL (`http://localhost:5086` by default).

## Project structure

- `ICinema.Web/` - ASP.NET Core MVC project
- `ICinema.Web/Views/` - Razor views for homepage and admin pages
- `ICinema.Web/Controllers/` - MVC controllers
- `ICinema.Web/Models/` - Movie models and view models
- `ICinema.Web/Services/` - In-memory movie service
- `ICinema.Web/wwwroot/css/site.css` - custom blue theme styling

## Notes

This repo is intended to be a simple, deployable .NET movie catalog starter app and can be extended with a real database later.
