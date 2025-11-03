# Azure SQL Migration Steps

## ✅ Connection String Updated

Your `appsettings.json` is now configured for Azure SQL:
```
Server=tcp:tomtemm.database.windows.net,1433
Database: ABCRetailDB
User: tomtemm
```

## 📋 Next Steps

### Step 1: Stop Running Application
**CRITICAL:** Your app is running and must be stopped first!

**Option A - If running in terminal:**
- Press `Ctrl+C` in the terminal window

**Option B - If running in Visual Studio:**
- Click "Stop" button in VS
- Or press `Shift+F5`

**Option C - If running in background:**
- Open Task Manager (Ctrl+Shift+Esc)
- Find "WMVCS_ST10484249.exe"
- End process

### Step 2: Run Database Migration
After stopping the app, open terminal and run:

```bash
cd C:\Users\OEM\source\repos\WMVCS_ST10484249
dotnet ef database update
```

### Step 3: Start Application
```bash
dotnet run
```

### Step 4: Verify
- Application should start without errors
- Login to check database connectivity
- Dashboard should load

## ⚠️ Common Issues

### Issue: "Cannot connect to Azure SQL"
**Check:**
1. Firewall rules in Azure Portal
2. Go to: SQL Database → Networking
3. Add your IP address
4. Enable "Allow Azure services"

### Issue: "Login failed"
**Check:**
1. Username: `tomtemm` is correct
2. Password: `teazth@2010` is correct
3. Try resetting password in Azure Portal

### Issue: "Database ABCRetailDB does not exist"
**Solution:**
1. Go to Azure Portal
2. Create a database named `ABCRetailDB`
3. Or change database name in connection string

## 🎯 Current Status

- ✅ Connection string updated
- ⏳ Waiting for app to stop
- ⏳ Migration pending
- ⏳ Testing pending

---

**Action Required: Stop your application and run migration!**

