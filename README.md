# Contact Management System

An ASP.NET MVC 5 website for managing employees. Visitors register, confirm their email address and log in;
then they can add, edit and delete employees with a picture.

## Run it

You need Windows with Visual Studio 2022 or newer, the "ASP.NET and web development" workload and SQL Server LocalDB
(it comes with that workload).

1. Create the database:

   ```
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -i database\create-database.sql
   ```

2. Open `ContactManagementSystem.sln` in Visual Studio and press F5.

To use another SQL Server, change `data source` in the `CMSEntities` connection string in `ContactManagementSystem/Web.config`.

## Email

Without any setup, emails are not sent. They are saved in `ContactManagementSystem/App_Data/Mail` as `.eml` files, so you
can open the verification link yourself.

To really send them, copy `ContactManagementSystem/AppSecrets.config.example` to `AppSecrets.config` in the same folder
and fill in your mail account. Git ignores that file. Never put a password in `Web.config` or in the code.

## Test it

```
dotnet test ContactManagementSystem.Tests
```

## Layout

- `Controllers/HomeController.cs`: the employee page and its Ajax calls (login required)
- `Controllers/UserController.cs`: registration, email confirmation, login and logout
- `Services/AccountMailer.cs`: sends the emails
- `Crypto.cs`: password hashing
- `Scripts/app/employees.js`: everything the employee page does in the browser
- `Models`: the Entity Framework model, generated from the database
- `database/create-database.sql`: creates the database
