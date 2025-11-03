# Azure SQL Database Setup Checklist

## ✅ Prerequisites

- [ ] Azure account with active subscription
- [ ] Credit card or payment method configured
- [ ] Administrator access to create resources

## 📋 Azure Portal Setup Steps

### Step 1: Create SQL Server
- [ ] Go to Azure Portal → Create a resource
- [ ] Search "SQL Server" → Create
- [ ] Choose a unique server name (e.g., `wmvcs-sql-server`)
- [ ] Choose your location (e.g., East US)
- [ ] Authentication method: SQL Authentication
- [ ] Create admin username (e.g., `wmvcsadmin`)
- [ ] Create strong admin password
- [ ] Review + Create → Create

### Step 2: Create SQL Database
- [ ] From SQL Server resource → Create database
- [ ] Database name: `dbWMVCS`
- [ ] Server: Select your SQL server
- [ ] Want to use SQL elastic pool? No
- [ ] Compute tier: Basic (for testing) or S0 (recommended for production)
- [ ] Storage: Leave default
- [ ] Review + Create → Create
- [ ] Wait for deployment to complete

### Step 3: Configure Firewall
- [ ] Go to SQL Database → Networking
- [ ] Select "Public access" tab
- [ ] Click "Add current client IP address" button
- [ ] Click "Add Azure services" button
- [ ] Click Save
- [ ] Note: This allows your machine and Azure services to connect

### Step 4: Get Connection String
- [ ] Go to SQL Database → Connection strings
- [ ] Copy the "ADO.NET" connection string
- [ ] Replace {your_username} with your admin username
- [ ] Replace {your_password} with your admin password
- [ ] Add ";MultipleActiveResultSets=true;" at the end

**Your connection string should look like:**
```
Server=tcp:wmvcs-sql-server.database.windows.net,1433;Initial Catalog=dbWMVCS;User ID=wmvcsadmin;Password=YOUR_ACTUAL_PASSWORD;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;MultipleActiveResultSets=true;
```

### Step 5: Test Connection
- [ ] Open Azure Portal → SQL Database → Query editor
- [ ] Try running: `SELECT @@VERSION`
- [ ] If successful, connection works!

## 💻 Local Development Setup

### Step 6: Update Configuration
- [ ] Open `appsettings.json`
- [ ] Replace DefaultConnection value
- [ ] Save file

### Step 7: Run Migrations
```bash
dotnet ef database update
```
- [ ] Check for success message
- [ ] Verify tables created in Azure Portal

### Step 8: Seed Initial Data (Optional)
- [ ] Run seed script if you have one
- [ ] Or manually add admin user

### Step 9: Test Application
- [ ] Run `dotnet run`
- [ ] Navigate to application
- [ ] Try logging in
- [ ] Verify database operations work

## 🔒 Security Checklist

- [ ] Never commit passwords to Git
- [ ] Use environment variables for production
- [ ] Enable firewall rules appropriately
- [ ] Change default admin password
- [ ] Use Managed Identity for Azure-hosted apps
- [ ] Review access control regularly

## 📊 Cost Estimation

**Basic Tier (Development/Testing):**
- Compute: ~$5/month
- Storage: ~$5/month per 2GB
- Total: ~$10-15/month

**S0 Tier (Production - Recommended):**
- Compute: ~$15/month
- Storage: ~$5/month per 2GB
- Total: ~$20-25/month

**Important:** Azure SQL charges even when stopped. Delete resources when not in use to avoid charges.

## 🐛 Troubleshooting

### "Cannot connect to server"
- [ ] Check firewall rules
- [ ] Verify server name is correct
- [ ] Check network connectivity

### "Login failed for user"
- [ ] Verify username is correct
- [ ] Check password is correct
- [ ] Try resetting password in Azure Portal

### "Timeout expired"
- [ ] Check firewall allows your IP
- [ ] Verify server name
- [ ] Try increasing Connection Timeout

### "TrustServerCertificate error"
- [ ] Set `TrustServerCertificate=False` and `Encrypt=True`
- [ ] This is correct for Azure SQL

## ✅ Final Checklist

- [ ] Database created in Azure
- [ ] Firewall configured
- [ ] Connection string updated in appsettings.json
- [ ] Migrations applied successfully
- [ ] Application tested and working
- [ ] Cost monitoring enabled (set budget alerts)
- [ ] Backup policy configured (automated with Azure SQL)
- [ ] Documentation updated

## 📞 Next Steps

1. Update your documentation to reflect Azure deployment
2. Set up Azure App Service if deploying web app
3. Configure Application Insights for monitoring
4. Set up automated backups (already included in Azure SQL)
5. Consider Azure Active Directory authentication for production

---

**Important:** Always delete resources when done testing to avoid unexpected charges!

