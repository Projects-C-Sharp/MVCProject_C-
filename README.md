# MVCProject

A simple ASP.NET Core MVC application for managing users, built with Entity Framework Core and MySQL.

## Description

This project is a basic web application that demonstrates CRUD (Create, Read, Update, Delete) operations for user management. It uses ASP.NET Core MVC for the web framework, Entity Framework Core for data access, and MySQL as the database.

## Features

- User management with full CRUD operations
- Responsive UI using Bootstrap
- MySQL database integration
- Entity Framework Core for ORM
- MVC architecture with separate controllers, models, and views

## Technologies Used

- **Framework**: ASP.NET Core 10.0
- **ORM**: Entity Framework Core 9.0.0
- **Database**: MySQL with Pomelo.EntityFrameworkCore.MySql 9.0.0
- **Frontend**: Razor Views, Bootstrap, jQuery
- **Language**: C# 10.0+

## Prerequisites

Before running this application, ensure you have the following installed:

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [MySQL Server](https://dev.mysql.com/downloads/mysql/)
- A code editor like Visual Studio Code or Visual Studio

## Installation

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd MVCProject
   ```

2. Restore the NuGet packages:
   ```bash
   dotnet restore
   ```

## Database Setup

1. Ensure MySQL Server is running and you have a database created.

2. Update the connection string in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "server=your-server;port=your-port;database=your-database;user=your-username;password=your-password"
   }
   ```

3. Apply the database migrations:
   ```bash
   dotnet ef database update
   ```

## Running the Application

1. Start the application:
   ```bash
   dotnet run
   ```

2. Open your browser and navigate to `https://localhost:5001` (or the URL shown in the console).

The default route will take you to the User Index page where you can view, add, edit, and delete users.

## Project Structure

```
MVCProject/
├── Controllers/
│   ├── HomeController.cs
│   └── UserController.cs
├── Models/
│   ├── User.cs
│   └── ErrorViewModel.cs
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   ├── User/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Destroy.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       └── ...
├── Data/
│   └── MysqlDbContext.cs
├── Migrations/
│   └── ... (EF Core migrations)
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/ (Bootstrap, jQuery)
├── appsettings.json
├── Program.cs
└── MVCProject.csproj
```

## Usage

- **Home**: Basic home and privacy pages.
- **Users**: Manage users through the web interface.
  - View all users on the Index page.
  - Create new users via the Create form.
  - Edit existing users.
  - View user details.
  - Delete users.

## API Endpoints

This is an MVC application, so interactions are through web pages. The main routes are:

- `GET /` or `GET /User` - List all users
- `GET /User/Details/{id}` - View user details
- `GET /User/Create` - Show create user form
- `POST /User/Create` - Create a new user
- `GET /User/Edit/{id}` - Show edit user form
- `POST /User/Edit` - Update a user
- `GET /User/Destroy/{id}` - Show delete confirmation
- `POST /User/DeleteConfirmed/{id}` - Delete a user

## Contributing

1. Fork the repository.
2. Create a feature branch.
3. Make your changes.
4. Test thoroughly.
5. Submit a pull request.

## License

This project is licensed under the MIT License. See the LICENSE file for details.

## Troubleshooting

- If you encounter database connection issues, verify your MySQL server is running and the connection string is correct.
- Ensure all NuGet packages are restored with `dotnet restore`.
- For migration issues, try `dotnet ef migrations remove` and re-add if necessary.
