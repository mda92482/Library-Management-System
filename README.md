# Martin Alther-Jones's Library Management System Project

## What is it:

A mock library management system (duh!) with features ranging from book searching to user management.

## Screenshots

![Dashboard](dashboard.png)
![Book Profile Page](book-profile.png)
![Login Page](login.png)

## The tech stack used:

- .NET 10.0
- ASP.NET with C# and Blazor
- ADO.NET
- MS SQL Server with stored procedures
- Docker and Compose
- Azure (deployment in progress)

## Current Features:

 - A dashboard containing the most popular genre, total number of books, total late fee revenue, and current server load.
 - Book and member searching
 - Member account creation and removal
 - Book loan record creation
 - User authentication and account creation
 - A database of 500,000+ books and 300+ users
 - Book and member descriptions, book loan histories, late fees, etc.
 - Member roles ranging from "member" to "staff"

## To run with Docker:

Note: the database schema and data are not included yet, so the app won't work after a fresh clone until I've written a rebuild script.

1. Install Docker Desktop on your Windows laptop or desktop.

   Optional: run the commands from an Ubuntu terminal under WSL

2. Create a .env file with an SA_PASSWORD of your choice. The file's contents should simply be `SA_PASSWORD=YourStrongPassword1` (note: SQL Server will not accept passwords of fewer than eight characters or without at least three of these four categories: uppercase letters, lowercase letters, digits and symbols)
3. Create the volume with the following command: `docker volume create library-data`
4. Build and start the app and database from the folder containing `docker-compose.yml`, using the command `docker compose up --build` (note: SSMS can connect on `localhost,1433` with "sa" as your username and Encryption set to "Optional") (second note: use the "--build" parameter again if you've changed any code or changed the Dockerfile)
5. Open http://localhost:8080

## Configuration:

- To gather information from the backend database, the app reads ConnectionStrings:LibraryDb. The local default is in "appsettings.json", which Docker overrides through the ConnectionStrings__LibraryDb environment variable in "docker-compose.yml."

## Project Status:

- Working on moving the project to an Azure cloud system. Will likely add more dummy data to the database, once this is done.

## Coming Soon:

- A method for setting up a database outside my host computer (ie. a database rebuilding script)
- Role-restricted pages
- Password changing
- Book record creation and removal