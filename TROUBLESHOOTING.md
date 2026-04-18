# Troubleshooting Guide - FoodConnect

## Common Issues and Solutions

### 1. Unable to Register or Login

#### Check if API Gateway is Running
1. Open a terminal and navigate to the API Gateway project:
   ```bash
   cd src/FoodConnect.API.Gateway
   dotnet run
   ```
2. Verify the API is running by opening: `https://localhost:7000/swagger` or `http://localhost:5000/swagger`
3. You should see the Swagger UI with all API endpoints

#### Check if Blazor UI is Running
1. Open a **new** terminal and navigate to the UI project:
   ```bash
   cd src/FoodConnect.UI
   dotnet run
   ```
2. The UI should open at: `https://localhost:7001` or `http://localhost:5001`

#### Check Browser Console for Errors
1. Open browser Developer Tools (F12)
2. Check the Console tab for CORS errors or connection errors
3. Check the Network tab to see if API calls are being made

#### Common Error Messages and Solutions

**"Connection error: ... Please ensure the API is running"**
- **Solution**: Make sure the API Gateway is running on port 7000 (HTTPS) or 5000 (HTTP)

**CORS Error**
- **Solution**: 
  1. Ensure CORS is configured in `Program.cs` of the API Gateway
  2. Make sure the UI origin matches what's in CORS configuration
  3. Restart both API and UI after changing CORS settings

**"Invalid email or password"**
- **Solution**: 
  1. Use the default test accounts:
     - Admin: `admin@foodconnect.com` / `Admin123!`
     - Restaurant: `restaurant@foodconnect.com` / `Restaurant123!`
     - Customer: `customer@foodconnect.com` / `Customer123!`
  2. If these don't work, the database might not be seeded. Check the API logs.

**"Email already exists" (Registration)**
- **Solution**: The email is already registered. Try a different email or use the login page.

### 2. Database Connection Issues

**Error: "Cannot open database 'FoodConnectDB'"**
- **Solution**:
  1. Ensure SQL Server is running
  2. Check connection string in `appsettings.json`
  3. Verify SQL Server instance: `DESKTOP-SJA6685\SQLEXPRESS`
  4. Create database manually if needed:
     ```sql
     CREATE DATABASE FoodConnectDB;
     ```

### 3. Migration Issues

**Error: "No migrations found"**
- **Solution**: Run migrations:
  ```bash
  cd src/FoodConnect.API.Gateway
  dotnet ef migrations add InitialCreate --project ../FoodConnect.Infrastructure --startup-project .
  dotnet ef database update --project ../FoodConnect.Infrastructure --startup-project .
  ```

### 4. Port Conflicts

**Error: "Address already in use"**
- **Solution**: 
  1. Find and kill the process using the port:
     ```bash
     # Windows PowerShell
     netstat -ano | findstr :7000
     taskkill /PID <PID> /F
     ```
  2. Or change the port in `launchSettings.json`

### 5. Build Errors

**Circular Dependency Error**
- **Solution**: This should be fixed. If you see this, ensure:
  1. Repository interfaces are in `FoodConnect.Application.Interfaces.Repositories`
  2. Repository implementations are in `FoodConnect.Infrastructure.Repositories`
  3. Application project does NOT reference Infrastructure project

**Missing Package Errors**
- **Solution**: Restore packages:
  ```bash
  dotnet restore
  ```

### 6. Authentication Token Issues

**Token not being saved**
- **Solution**: 
  1. Check browser console for JavaScript errors
  2. Verify `AuthService.SetToken()` is being called
  3. Check that the API is returning a valid token in the response

### 7. Testing the API Directly

Use Swagger UI or Postman to test:
1. Open `https://localhost:7000/swagger`
2. Try the `/api/auth/login` endpoint with:
   ```json
   {
     "email": "admin@foodconnect.com",
     "password": "Admin123!"
   }
   ```

### 8. Verifying Database Seeding

Check if default users exist:
```sql
USE FoodConnectDB;
SELECT * FROM Users;
SELECT * FROM Coins;
```

If empty, the seeding might have failed. Check API logs on startup.

## Quick Diagnostic Steps

1. **Check API is running**: Open `https://localhost:7000/swagger`
2. **Check UI is running**: Open `https://localhost:7001`
3. **Check browser console**: Look for errors (F12)
4. **Check API logs**: Look at the terminal where API is running
5. **Test API directly**: Use Swagger to test login endpoint
6. **Check database**: Verify users exist in the database

## Getting Help

If issues persist:
1. Check the API Gateway terminal for error messages
2. Check the Blazor UI terminal for error messages
3. Check browser Developer Tools (F12) for console/network errors
4. Verify all prerequisites are installed (.NET 8 SDK, SQL Server)
5. Ensure both projects are running simultaneously

