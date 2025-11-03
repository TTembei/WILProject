# Azure SQL Database Connection Guide for WMVCS

## Current Setup
- **Database:** Local SQL Server
- **Server:** Tomtemm
- **Database Name:** dbWMVCS
- **Authentication:** SQL Authentication

## Recommended Azure Setup

For your WMVCS project, I recommend **SQL Authentication** initially because:
1. ✅ Simple to set up
2. ✅ Works immediately without additional Azure AD configuration
3. ✅ Best for development and learning
4. ✅ Your current code already uses SQL authentication

Once production-ready, you can migrate to Microsoft Entra authentication.

---

## Quick Start: SQL Authentication (Recommended)

### Step 1: Get Your Azure Connection String

From the Azure Portal, go to your SQL Database → Connection Strings → copy the "ADO.NET" connection string.

**Your connection string will look like:**
```
Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=dbWMVCS;User ID=YOUR_USERNAME;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

### Step 2: Update Your Configuration

Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=dbWMVCS;User ID=YOUR_USERNAME;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;MultipleActiveResultSets=true;"
  }
}
```

### Step 3: Run Migrations

```bash
dotnet ef database update
```

---

## Alternative: Microsoft Entra Authentication

If you prefer Microsoft Entra authentication (more secure for production):

### Option 1: Active Directory Default (Managed Identity)
**Best for:** Azure App Service, Azure Functions, VM with Managed Identity

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=dbWMVCS;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=\"Active Directory Default\";MultipleActiveResultSets=true;"
  }
}
```

### Option 2: Active Directory Password
**Best for:** Specific Entra ID user authentication

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=dbWMVCS;Persist Security Info=False;User ID=your_username@yourdomain.com;Password=YOUR_PASSWORD;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=\"Active Directory Password\";"
  }
}
```

### Option 3: Active Directory Integrated
**Best for:** Windows domain-joined machines

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=dbWMVCS;Persist Security Info=False;User ID=your_username@yourdomain.com;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=\"Active Directory Integrated\";"
  }
}
```

---

## Security Recommendations

### For Development
✅ Use **SQL Authentication** (simplest)
- Add `.gitignore` entry for appsettings.json with passwords
- Use environment variables for sensitive data

### For Production
✅ Use **Microsoft Entra Managed Identity** (most secure)
- No passwords in connection strings
- Centralized identity management
- Built-in security features

---

## Configuration Files

### Development (appsettings.Development.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:YOUR_DEV_SERVER.database.windows.net,1433;Initial Catalog=dbWMVCS_Dev;User ID=dev_user;Password=dev_password;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;MultipleActiveResultSets=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  }
}
```

### Production (appsettings.Production.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:YOUR_PROD_SERVER.database.windows.net,1433;Initial Catalog=dbWMVCS;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=\"Active Directory Default\";MultipleActiveResultSets=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## Important Notes

### 1. Firewall Rules
Azure SQL requires firewall rules. Add your IP address in Azure Portal:
- Go to SQL Database → Networking
- Add your IP to firewall rules

### 2. TrustServerCertificate
**Never use `TrustServerCertificate=True` in production!** This disables SSL validation.

### 3. Security Checklist
- [ ] Use environment variables for passwords
- [ ] Enable firewall rules in Azure
- [ ] Use Managed Identity in production
- [ ] Set `Encrypt=True` always
- [ ] Set `TrustServerCertificate=False`
- [ ] Add connection timeout

### 4. NuGet Packages
Your project uses Entity Framework Core, which supports Azure SQL. No additional packages needed.

### 5. Migration Strategy
1. Create Azure SQL database
2. Export local database schema
3. Update connection string
4. Run `dotnet ef database update`
5. Verify data migration

---

## Azure Portal Steps

1. **Create SQL Database**
   - Go to Azure Portal → Create a resource
   - Search "SQL Database"
   - Configure server and database
   - Set compute tier (start with Basic for testing)

2. **Set Firewall Rules**
   - Go to SQL Database → Networking
   - Enable "Allow Azure services"
   - Add your IP address

3. **Get Connection String**
   - Go to SQL Database → Connection strings
   - Copy ADO.NET connection string
   - Replace {your_username} and {your_password}

4. **Test Connection**
   - Update appsettings.json
   - Run `dotnet ef database update`
   - Start application

---

## Troubleshooting

### Issue: Cannot connect to Azure SQL
**Solution:** Check firewall rules in Azure Portal

### Issue: Login failed for user
**Solution:** Verify username and password in Azure Portal

### Issue: Timeout connecting
**Solution:** Increase `Connection Timeout` value

### Issue: Certificate validation failed
**Solution:** Ensure `TrustServerCertificate=False` and `Encrypt=True`

---

## Recommended Action

**For your current project, use SQL Authentication:**

1. Create Azure SQL Database
2. Copy connection string from Azure Portal
3. Update appsettings.json (see Step 2 above)
4. Run migrations
5. Test application

Simple and gets you working quickly! 🚀

