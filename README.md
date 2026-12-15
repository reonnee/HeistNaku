# HeistNaku

Timed heist game built with ASP.NET Core (.NET 10), EF Core and SQL Server.

## Setup in VS Code (Windows)

1. Install the .NET 10 SDK.
2. Install SQL Server Express LocalDB.
3. Install the **C# Dev Kit** extension in VS Code.
4. Open a terminal in the folder that contains `HeistNaku.slnx` and run:

```
dotnet tool install --global dotnet-ef
cd HeistNaku
dotnet restore
dotnet ef database update
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

5. Open the `https://localhost:...` address shown in the terminal.

If `dotnet-ef` is already installed, the first command reports that. Continue with the next one.

## Group workflow

```
git checkout main
git pull
git checkout -b feature/your-feature-name
# make changes, then check that it builds
dotnet build HeistNaku
git add .
git commit -m "Describe your change"
git push -u origin feature/your-feature-name
```

Then open a Pull Request on GitHub and ask a groupmate to review it.
