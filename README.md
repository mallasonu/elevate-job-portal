# Elevate Job Portal

A job portal for Elevate Workforce Solutions, built with ASP.NET Core MVC (.NET 10), Entity Framework Core, ASP.NET Identity and SQLite.

## Features
- Register, log in and log out (roles: Job Seeker, Company)
- Public job list with pagination and job details
- Companies add, edit and delete their own jobs
- Job seekers apply with a cover letter and see their applications
- Company dashboard showing applications for its jobs

## Requirements
- .NET SDK 10
- Git

## How to run
1. `git clone https://github.com/mallasonu/elevate-job-portal.git`
2. `cd elevate-job-portal/ElevateJobPortal`
3. `dotnet run`
4. Open the address shown in the terminal (for example http://localhost:5226)

The database file is created and migrated automatically on first run.

## How to use
1. Register as a Company or as a Job Seeker, then log in.
2. Company: open **My jobs** to add, edit or delete jobs, and **Dashboard** to see applications.
3. Job Seeker: open **Browse jobs**, choose a job, click **Apply now**, and check **My applications**.
4. Click **Logout** when finished.

## Project structure
- `Models/` entities (ApplicationUser, Company, Job, JobApplication)
- `Data/` database context
- `Controllers/` Account, Jobs, Browse, Applications
- `Views/` Razor pages
- `ViewModels/` form and paging models
- `Migrations/` database migrations
- `docs/schema.sql` database script