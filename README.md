First run the migration:
```
dotnet ef migrations add InitialCreate --project Infrastructure --startup-project API
```
Then run this:
```
dotnet ef database update --project Infrastructure --startup-project API
```
Make Postly project and API project as startup projects. Then run it.

Or run with CLI:
```
- dotnet run --project "Postly" --urls "http://localhost:5167;https://localhost:7121"
- dotnet run --project "API" --urls "http://localhost:5054;https://localhost:7107"
```
