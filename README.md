# WMVCS - Watershed Management & Volunteer Coordination System

A comprehensive desktop and mobile application for Watershed Task Group (WTG) to manage volunteers, collect field environmental data, coordinate projects/events, and generate reports with offline capability and scalable cloud backend.

## 🎯 System Overview

**WMVCS** provides a functional, secure platform for:
- **Volunteer Management**: Registration, skills tracking, availability management
- **Field Data Collection**: Water quality sampling with offline-first mobile capability
- **Project Coordination**: Event scheduling, RSVP management, attendance tracking
- **Reporting & Analytics**: Dashboards, data export, trend analysis
- **Offline Sync**: Robust offline data collection with automatic synchronization

## 🏗️ Architecture

### Technology Stack
- **Backend**: ASP.NET Core 8.0 Web API
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: ASP.NET Identity with JWT tokens
- **Frontend**: Responsive Bootstrap 5 with mobile-first design
- **API Documentation**: Swagger/OpenAPI
- **Real-time**: SignalR for notifications

### Key Features
- ✅ **Role-Based Access Control** (Admin, ProjectManager, FieldOfficer, Volunteer, Viewer)
- ✅ **JWT Authentication** with refresh tokens
- ✅ **Offline-First Mobile Interface** with automatic sync
- ✅ **Field Data Collection** with GPS and photo capture
- ✅ **Event Management** with RSVP and check-in/out
- ✅ **Admin Dashboard** with charts and reporting
- ✅ **Data Export** (CSV, PDF)
- ✅ **Audit Logging** for all critical actions

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd WMVCS_ST10484249
   ```

2. **Update connection string**
   Edit `appsettings.json` with your SQL Server connection:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Data Source=YourServer;Initial Catalog=dbWMVCS;User Id=YourUser;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=true"
     }
   }
   ```

3. **Restore packages and build**
   ```bash
   dotnet restore
   dotnet build
   ```

4. **Run database migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the application**
   - Web Interface: `https://localhost:5001`
   - API Documentation: `https://localhost:5001/api-docs`
   - Mobile Interface: `https://localhost:5001/Mobile/SampleEntry`

### Default Admin Account
- **Email**: admin@wmvcs.com
- **Password**: Admin@123

## 📱 Mobile Interface

The mobile interface is optimized for field data collection:

### Key Mobile Features
- **Offline Data Collection**: Works without internet connection
- **GPS Integration**: Automatic location capture
- **Photo Capture**: Attach photos to samples
- **Sync Status**: Visual indicators for data synchronization
- **Touch-Friendly**: Large buttons and form controls

### Mobile Routes
- `/Mobile/SampleEntry` - Field data collection form
- `/Mobile/MySamples` - View collected samples
- `/Mobile/Events` - Event listings and RSVP
- `/Mobile/Profile` - User profile and statistics

## 🔌 API Endpoints

### Authentication
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/refresh` - Refresh JWT token
- `POST /api/auth/logout` - User logout

### Field Data Collection
- `GET /api/samples` - Get samples (with filtering)
- `POST /api/samples` - Create new sample
- `POST /api/samples/batch` - Batch sample creation
- `PUT /api/samples/{id}` - Update sample
- `DELETE /api/samples/{id}` - Delete sample (Admin only)

### Offline Sync
- `POST /api/sync` - Process offline sync operations
- `GET /api/sync/pending-samples` - Get pending samples
- `POST /api/sync/mark-synced/{id}` - Mark sample as synced

### Project Management
- `GET /api/projects` - Get projects
- `POST /api/projects` - Create project (Admin/PM only)
- `PUT /api/projects/{id}` - Update project
- `DELETE /api/projects/{id}` - Delete project (Admin only)

### Admin & Reporting
- `GET /api/admin/statistics` - Dashboard statistics
- `GET /api/admin/reports/summary` - Summary reports
- `GET /api/admin/export/csv` - Export data to CSV
- `GET /api/admin/users` - User management

## 🗄️ Database Schema

### Core Entities

#### Users & Authentication
- **ApplicationUser**: Extended Identity user with roles and profile data
- **Volunteer**: Volunteer-specific information and skills

#### Project Management
- **Project**: Project definitions with status and metadata
- **Event**: Events within projects with scheduling
- **Attendance**: Event attendance tracking with check-in/out

#### Field Data Collection
- **Sample**: Water quality measurements with GPS and sync status
- **Notification**: System notifications and alerts
- **AuditLog**: Comprehensive audit trail

### Key Relationships
- Users → Volunteers (1:1)
- Projects → Events (1:Many)
- Events → Attendance (1:Many)
- Projects → Samples (1:Many)
- Volunteers → Samples (1:Many)

## 🔐 Security Features

### Authentication & Authorization
- **JWT Tokens**: Secure API authentication
- **Role-Based Access**: Granular permissions by user role
- **Password Policies**: Strong password requirements
- **Session Management**: Token expiration and refresh

### Data Protection
- **HTTPS Enforcement**: All communication encrypted
- **SQL Injection Prevention**: Parameterized queries via EF Core
- **Input Validation**: Server-side validation for all inputs
- **Audit Logging**: Complete action tracking

### Mobile Security
- **Offline Data Encryption**: Local storage protection
- **Secure Sync**: Encrypted data transmission
- **Device Authentication**: JWT-based mobile auth

## 📊 Reporting & Analytics

### Admin Dashboard
- **Statistics Cards**: Key metrics at a glance
- **Charts**: Water quality trends and project status
- **Recent Activity**: Latest samples and events
- **System Alerts**: Important notifications

### Data Export
- **CSV Export**: Raw data for analysis
- **Filtered Reports**: Date range and project filtering
- **Summary Reports**: Aggregated statistics

## 🔄 Offline Sync Architecture

### Sync Process
1. **Offline Collection**: Data stored locally in browser storage
2. **Connection Detection**: Automatic online/offline status monitoring
3. **Batch Sync**: Efficient bulk data transmission
4. **Conflict Resolution**: Handles concurrent edits
5. **Status Tracking**: Visual sync progress indicators

### Sync Features
- **Automatic Retry**: Failed syncs retry automatically
- **Conflict Detection**: Identifies data conflicts
- **Progress Tracking**: Real-time sync status
- **Error Handling**: Graceful failure management

## 🧪 Testing

### Test Coverage
- **Unit Tests**: Service layer and business logic
- **Integration Tests**: API endpoints and database operations
- **End-to-End Tests**: Critical user workflows
- **Security Tests**: Authentication and authorization

### Running Tests
```bash
dotnet test
```

## 🚀 Deployment

### Production Considerations
- **Database**: Use Azure SQL or production SQL Server
- **Authentication**: Configure proper JWT secrets
- **HTTPS**: Enable SSL certificates
- **Monitoring**: Set up application insights
- **Backup**: Regular database backups

### Environment Configuration
- **Development**: LocalDB with debug logging
- **Staging**: Azure SQL with limited logging
- **Production**: Full SQL Server with minimal logging

## 📈 Performance

### Optimizations
- **Database Indexing**: Optimized queries for large datasets
- **Pagination**: Efficient data loading
- **Caching**: Response caching for static data
- **Compression**: Gzip compression for API responses

### Scalability
- **Horizontal Scaling**: Stateless API design
- **Database Sharding**: Partition by project or region
- **CDN**: Static asset delivery
- **Load Balancing**: Multiple API instances

## 🤝 Contributing

### Development Guidelines
1. Follow C# coding standards
2. Write unit tests for new features
3. Update API documentation
4. Test mobile interface on real devices
5. Ensure offline functionality works

### Code Structure
```
├── Controllers/          # API and MVC controllers
├── Models/              # Entity models and DTOs
├── Services/            # Business logic services
├── Data/               # Entity Framework context
├── Views/              # Razor views
├── wwwroot/            # Static assets
└── Migrations/         # Database migrations
```

## 📞 Support

### Documentation
- **API Docs**: Available at `/api-docs` when running
- **Code Comments**: Comprehensive inline documentation
- **README**: This file for setup and usage

### Issues & Features
- Report bugs via GitHub issues
- Request features through issue tracker
- Contribute via pull requests

## 📄 License

This project is developed for educational and research purposes. Please ensure compliance with local regulations and data protection laws when deploying in production environments.

---

**WMVCS** - Empowering watershed management through technology and community engagement.
