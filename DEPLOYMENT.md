# WMVCS Deployment Guide

This guide covers deploying the Watershed Management & Volunteer Coordination System to production environments.

## 🏗️ Architecture Overview

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Mobile App    │    │   Web Client    │    │   Admin Panel   │
│   (Offline)     │    │   (Bootstrap)   │    │   (Dashboard)   │
└─────────┬───────┘    └─────────┬───────┘    └─────────┬───────┘
          │                      │                      │
          └──────────────────────┼──────────────────────┘
                                 │
                    ┌─────────────▼─────────────┐
                    │     ASP.NET Core API      │
                    │   (Authentication &       │
                    │    Business Logic)        │
                    └─────────────┬─────────────┘
                                  │
                    ┌─────────────▼─────────────┐
                    │      SQL Server DB        │
                    │   (Data & Audit Logs)     │
                    └───────────────────────────┘
```

## 🚀 Production Deployment

### 1. Prerequisites

#### Server Requirements
- **OS**: Windows Server 2019+ or Linux (Ubuntu 20.04+)
- **RAM**: Minimum 4GB, Recommended 8GB+
- **Storage**: 50GB+ SSD
- **CPU**: 2+ cores
- **Network**: HTTPS certificate required

#### Software Requirements
- .NET 8.0 Runtime
- SQL Server 2019+ or Azure SQL Database
- IIS (Windows) or Nginx (Linux)
- SSL Certificate

### 2. Database Setup

#### Option A: Azure SQL Database (Recommended)
```bash
# Create Azure SQL Database
az sql db create \
  --resource-group wmvcs-rg \
  --server wmvcs-server \
  --name wmvcs-db \
  --service-objective S2
```

#### Option B: On-Premises SQL Server
```sql
-- Create database
CREATE DATABASE dbWMVCS;
GO

-- Create login and user
CREATE LOGIN wmvcs_user WITH PASSWORD = 'SecurePassword123!';
GO

USE dbWMVCS;
GO

CREATE USER wmvcs_user FOR LOGIN wmvcs_user;
GO

-- Grant permissions
ALTER ROLE db_datareader ADD MEMBER wmvcs_user;
ALTER ROLE db_datawriter ADD MEMBER wmvcs_user;
ALTER ROLE db_ddladmin ADD MEMBER wmvcs_user;
GO
```

### 3. Application Configuration

#### Update appsettings.Production.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server;Database=dbWMVCS;User Id=wmvcs_user;Password=SecurePassword123!;TrustServerCertificate=true;MultipleActiveResultSets=true"
  },
  "Jwt": {
    "Key": "Your-Super-Secret-JWT-Key-At-Least-32-Characters-Long",
    "Issuer": "WMVCS-Production",
    "Audience": "WMVCS-Users",
    "ExpiryMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Error"
    }
  },
  "AllowedHosts": "yourdomain.com,www.yourdomain.com"
}
```

### 4. Build and Deploy

#### Build for Production
```bash
# Restore packages
dotnet restore

# Build in Release mode
dotnet build --configuration Release

# Publish for deployment
dotnet publish --configuration Release --output ./publish
```

#### Deploy to IIS (Windows)
1. Install .NET 8.0 Hosting Bundle
2. Create new IIS site pointing to publish folder
3. Configure application pool for .NET 8.0
4. Set up SSL certificate
5. Configure web.config if needed

#### Deploy to Linux with Nginx
```bash
# Install .NET 8.0 Runtime
wget https://packages.microsoft.com/config/ubuntu/20.04/packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt-get update
sudo apt-get install -y aspnetcore-runtime-8.0

# Install Nginx
sudo apt-get install -y nginx

# Configure Nginx
sudo nano /etc/nginx/sites-available/wmvcs
```

Nginx configuration:
```nginx
server {
    listen 80;
    server_name yourdomain.com www.yourdomain.com;
    return 301 https://$server_name$request_uri;
}

server {
    listen 443 ssl http2;
    server_name yourdomain.com www.yourdomain.com;
    
    ssl_certificate /path/to/your/certificate.crt;
    ssl_certificate_key /path/to/your/private.key;
    
    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
    }
}
```

### 5. Run Database Migrations

```bash
# Set environment to Production
export ASPNETCORE_ENVIRONMENT=Production

# Run migrations
dotnet ef database update
```

### 6. Create System Service (Linux)

Create systemd service file:
```bash
sudo nano /etc/systemd/system/wmvcs.service
```

Service configuration:
```ini
[Unit]
Description=WMVCS API Service
After=network.target

[Service]
Type=notify
ExecStart=/usr/bin/dotnet /var/www/wmvcs/WMVCS_ST10484249.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=wmvcs
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000

[Install]
WantedBy=multi-user.target
```

Enable and start service:
```bash
sudo systemctl enable wmvcs
sudo systemctl start wmvcs
sudo systemctl status wmvcs
```

## 🔒 Security Configuration

### 1. SSL/TLS Setup
- Use Let's Encrypt for free SSL certificates
- Configure HSTS headers
- Enable TLS 1.2+ only

### 2. Firewall Configuration
```bash
# Allow HTTP and HTTPS
sudo ufw allow 80
sudo ufw allow 443

# Allow SSH (if needed)
sudo ufw allow 22

# Enable firewall
sudo ufw enable
```

### 3. Database Security
- Use strong passwords
- Enable connection encryption
- Restrict database access by IP
- Regular security updates

### 4. Application Security
- Set strong JWT secrets
- Enable HTTPS redirect
- Configure CORS properly
- Regular security patches

## 📊 Monitoring & Logging

### 1. Application Insights (Azure)
```json
{
  "ApplicationInsights": {
    "InstrumentationKey": "your-instrumentation-key"
  }
}
```

### 2. Log Files
```bash
# View application logs
sudo journalctl -u wmvcs -f

# View Nginx logs
sudo tail -f /var/log/nginx/access.log
sudo tail -f /var/log/nginx/error.log
```

### 3. Health Checks
Add health check endpoint:
```csharp
// In Program.cs
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>();

app.MapHealthChecks("/health");
```

## 🔄 Backup Strategy

### 1. Database Backups
```bash
# Daily backup script
#!/bin/bash
DATE=$(date +%Y%m%d_%H%M%S)
BACKUP_FILE="/backups/wmvcs_$DATE.bak"

sqlcmd -S your-server -d dbWMVCS -Q "BACKUP DATABASE dbWMVCS TO DISK = '$BACKUP_FILE'"

# Keep only last 30 days
find /backups -name "wmvcs_*.bak" -mtime +30 -delete
```

### 2. Application Backups
- Source code in version control
- Configuration files backed up
- SSL certificates backed up securely

## 🚀 Scaling Considerations

### 1. Horizontal Scaling
- Use load balancer (Azure Load Balancer, AWS ALB)
- Multiple API instances
- Stateless application design
- Session affinity not required

### 2. Database Scaling
- Read replicas for reporting
- Connection pooling
- Query optimization
- Index maintenance

### 3. Caching
- Redis for session storage
- CDN for static assets
- Response caching for API

## 🔧 Maintenance

### 1. Regular Updates
```bash
# Update system packages
sudo apt update && sudo apt upgrade

# Update .NET runtime
sudo apt install aspnetcore-runtime-8.0

# Restart application
sudo systemctl restart wmvcs
```

### 2. Database Maintenance
- Regular index rebuilds
- Statistics updates
- Log file management
- Performance monitoring

### 3. Security Updates
- Monitor security advisories
- Apply patches promptly
- Regular security audits
- Penetration testing

## 📞 Troubleshooting

### Common Issues

#### Application Won't Start
```bash
# Check logs
sudo journalctl -u wmvcs -n 50

# Check configuration
dotnet --info
```

#### Database Connection Issues
```bash
# Test connection
sqlcmd -S your-server -d dbWMVCS -U wmvcs_user -P password

# Check firewall
sudo ufw status
```

#### SSL Certificate Issues
```bash
# Check certificate
openssl x509 -in certificate.crt -text -noout

# Test SSL
curl -I https://yourdomain.com
```

### Performance Issues
- Monitor CPU and memory usage
- Check database query performance
- Review application logs
- Use profiling tools

## 📋 Deployment Checklist

- [ ] Server provisioned and configured
- [ ] Database created and secured
- [ ] SSL certificate installed
- [ ] Application built and deployed
- [ ] Database migrations run
- [ ] Service configured and started
- [ ] Firewall rules configured
- [ ] Monitoring set up
- [ ] Backup strategy implemented
- [ ] Security hardening completed
- [ ] Performance testing done
- [ ] Documentation updated

---

For additional support, refer to the main README.md or contact the development team.
