# 🔥 Fix Azure SQL Firewall Access

## Problem
Your IP address `102.219.163.231` is not allowed to access Azure SQL server `tomtemm`.

## ✅ Solution: Add Your IP to Firewall Rules

### Steps:

1. **Go to Azure Portal**
   - Open: https://portal.azure.com

2. **Navigate to Your SQL Server**
   - Click "All resources" in left menu
   - Find and click your SQL Server named `tomtemm`
   - OR go directly to: SQL Database → Networking

3. **Add Firewall Rule**
   - Click **"Networking"** in left menu
   - Or click **"Configure"** under "Firewall rules" section
   
4. **Add Your IP**
   - Find section "Public access"
   - Look for "Add current client IP address" button
   - Click it - it will add your IP automatically
   - OR manually add: `102.219.163.231`

5. **Enable Azure Services**
   - Look for "Allow Azure services and resources to access this server"
   - Make sure it's **ON/Enabled**
   - This allows Azure apps to connect

6. **Save Changes**
   - Click **"Save"** at the top
   - Wait for confirmation (may take 1-2 minutes)

7. **Retry Connection**
   - Refresh your application
   - OR restart `dotnet run`

## ⚠️ Important Notes

### Wait Time
- Firewall rule changes take **1-5 minutes** to take effect
- Be patient!

### If Still Not Working

**Option 1: Check Firewall Rules**
```
Go to: SQL Server → Networking → Firewall rules
Verify: Your IP is listed (102.219.163.231)
Status: Should show as "Active"
```

**Option 2: Use Azure Portal Firewall Helper**
- Azure Portal often offers "Allow Azure services" toggle
- This automatically allows all Azure services
- Good for development

**Option 3: Temporarily Allow All IPs (⚠️ NOT for Production)**
```
Start IP: 0.0.0.0
End IP: 255.255.255.255
```
⚠️ Only for testing! Remove after testing.

## 🎯 Quick Access URLs

- **Azure Portal:** https://portal.azure.com
- **Your SQL Server:** https://portal.azure.com/#resource/subscriptions/[your-subscription]/resourceGroups/[your-rg]/providers/Microsoft.Sql/servers/tomtemm
- **Quick start:** Search for "tomtemm" in Azure Portal search bar

## 📸 What You Should See

```
Firewall rules:
┌─────────────────────────────────────────┐
│ Rule name         Start IP      End IP  │
├─────────────────────────────────────────┤
│ AzureServices    0.0.0.0       0.0.0.0  │ ✓ Enabled
│ ClientIP         102.219.163.231        │ ✓ Active
└─────────────────────────────────────────┘
```

## ✅ Verification

After adding rule, test connection:

1. **From Azure Portal:**
   - Go to SQL Database → Query editor (preview)
   - Try running: `SELECT @@VERSION`
   - Should work!

2. **From Your App:**
   - Restart application: `dotnet run`
   - Try login or load dashboard
   - Should connect successfully!

---

**Current Issue:** Firewall blocking IP `102.219.163.231`  
**Fix:** Add this IP to Azure SQL firewall rules  
**Time:** 1-5 minutes after saving

