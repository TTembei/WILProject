# WMVCS - Comprehensive Project Documentation

**Project Name:** Watershed Management & Volunteer Coordination System  
**Version:** 1.0  
**Date:** December 2024  
**Client:** Watershed Task Group (WTG)  
**Developer:** ST10484249

---

## Table of Contents

1. [Executive Summary](#executive-summary)
2. [Client and Requirements](#client-and-requirements)
3. [System Architecture](#system-architecture)
4. [UML Diagrams](#uml-diagrams)
5. [Entity Relationship Diagram](#entity-relationship-diagram)
6. [Design Patterns and Architectural Patterns](#design-patterns-and-architectural-patterns)
7. [Security Implementation](#security-implementation)
8. [Error Handling](#error-handling)
9. [UI/UX Design](#uiux-design)
10. [Project Management](#project-management)
11. [Testing Strategy](#testing-strategy)
12. [Deployment Guide](#deployment-guide)
13. [Appendix](#appendix)

---

## 1. Executive Summary

### 1.1 Project Overview

The Watershed Management & Volunteer Coordination System (WMVCS) is a comprehensive desktop and mobile application designed to assist Watershed Task Group (WTG), a non-governmental organization focused on environmental monitoring and community engagement. The system addresses critical needs in volunteer management, field data collection, project coordination, and environmental reporting.

### 1.2 Problem Statement

WTG faces significant challenges in:
- Managing a large volunteer base with varying skills and availability
- Collecting accurate field environmental data, often in remote locations with poor connectivity
- Coordinating community events and volunteer activities
- Generating meaningful reports for stakeholders and funding organizations
- Ensuring data integrity and security across multiple users and locations

### 1.3 Solution Overview

WMVCS provides a unified platform that:
- Enables efficient volunteer management and skills tracking
- Facilitates offline-first field data collection with automatic synchronization
- Streamlines project and event coordination with RSVP and attendance tracking
- Delivers comprehensive reporting and analytics dashboards
- Implements enterprise-grade security and data protection

### 1.4 Key Achievements

- ✅ Cloud-based database for scalable data storage
- ✅ Offline-first mobile application for field use
- ✅ Role-based access control with 5 distinct user roles
- ✅ Comprehensive audit logging and data integrity
- ✅ Responsive design supporting desktop, tablet, and mobile devices
- ✅ RESTful API for extensibility and integration
- ✅ Real-time notifications and synchronization

---

## 2. Client and Requirements

### 2.1 Client Profile

**Organization:** Watershed Task Group (WTG)  
**Type:** Non-Governmental Organization (NGO)  
**Focus Area:** Environmental monitoring, water quality assessment, watershed management  
**Mission:** To engage communities in sustainable watershed management through volunteer participation and scientific data collection

WTG operates in regions where:
- Internet connectivity is unreliable
- Community volunteers have varying technical skills
- Water quality monitoring is critical for public health
- Stakeholder reporting is essential for funding and support

### 2.2 Functional Requirements

#### 2.2.1 User Management
- **FR1.1:** System shall support user registration with email verification
- **FR1.2:** System shall provide role-based access (Admin, Project Manager, Field Officer, Volunteer, Viewer)
- **FR1.3:** System shall allow users to update profiles with skills and availability
- **FR1.4:** System shall track user login history and last access times

#### 2.2.2 Project Management
- **FR2.1:** System shall allow authorized users to create and manage watershed projects
- **FR2.2:** System shall track project status (Planning, Active, On Hold, Completed, Cancelled)
- **FR2.3:** System shall support project descriptions, objectives, and metadata
- **FR2.4:** System shall link events and samples to projects

#### 2.2.3 Field Data Collection
- **FR3.1:** System shall provide mobile interface for water quality sampling
- **FR3.2:** System shall support offline data collection with automatic sync
- **FR3.3:** System shall capture GPS coordinates for sample locations
- **FR3.4:** System shall record pH, temperature, turbidity, and conductivity measurements
- **FR3.5:** System shall allow photo attachment to samples
- **FR3.6:** System shall track sync status and handle conflicts

#### 2.2.4 Event Management
- **FR4.1:** System shall allow creation of community events and volunteer activities
- **FR4.2:** System shall support RSVP functionality for volunteers
- **FR4.3:** System shall provide check-in/check-out with GPS verification
- **FR4.4:** System shall track attendance and capacity limits
- **FR4.5:** System shall send notifications for upcoming events

#### 2.2.5 Reporting and Analytics
- **FR5.1:** System shall provide administrative dashboard with key metrics
- **FR5.2:** System shall display water quality trends and charts
- **FR5.3:** System shall export data in CSV and PDF formats
- **FR5.4:** System shall generate summary reports by project and date range
- **FR5.5:** System shall track volunteer statistics and participation

#### 2.2.6 Notification System
- **FR6.1:** System shall send notifications for events, projects, and system alerts
- **FR6.2:** System shall support notification priorities (Low, Normal, High, Critical)
- **FR6.3:** System shall track notification read status
- **FR6.4:** System shall support notification expiration

### 2.3 Non-Functional Requirements

#### 2.3.1 Security
- **NFR1.1:** All authentication shall use JWT tokens with secure storage
- **NFR1.2:** All database queries shall use parameterized queries to prevent SQL injection
- **NFR1.3:** All passwords shall meet strong complexity requirements (min 8 chars, uppercase, lowercase, number, special char)
- **NFR1.4:** All sensitive operations shall be logged in audit trail
- **NFR1.5:** System shall support two-factor authentication for enhanced security
- **NFR1.6:** All API communication shall use HTTPS in production

#### 2.3.2 Performance
- **NFR2.1:** Dashboard shall load in less than 2 seconds
- **NFR2.2:** Field data sync shall complete within 30 seconds for up to 100 samples
- **NFR2.3:** System shall support up to 1000 concurrent users
- **NFR2.4:** Database queries shall be optimized with proper indexing

#### 2.3.3 Usability
- **NFR3.1:** Interface shall be intuitive and require minimal training
- **NFR3.2:** Mobile interface shall support touch-friendly controls (min 44px)
- **NFR3.3:** System shall provide clear error messages and validation feedback
- **NFR3.4:** Interface shall be responsive and work on all device sizes

#### 2.3.4 Reliability
- **NFR4.1:** System shall have 99.5% uptime
- **NFR4.2:** Offline data shall not be lost during sync conflicts
- **NFR4.3:** System shall provide automatic retry for failed operations
- **NFR4.4:** Database transactions shall ensure data consistency

#### 2.3.5 Scalability
- **NFR5.1:** System shall support horizontal scaling of API servers
- **NFR5.2:** Database shall support millions of samples
- **NFR5.3:** Cloud infrastructure shall auto-scale based on load

#### 2.3.6 Portability
- **NFR6.1:** Mobile interface shall work on iOS, Android, and desktop browsers
- **NFR6.2:** Data export formats shall be compatible with standard tools (Excel, etc.)
- **NFR6.3:** API shall support future mobile app development

---

## 3. System Architecture

### 3.1 High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                         Client Layer                         │
├─────────────────────────────────────────────────────────────┤
│  Web Browser (Desktop)  │  Mobile Browser  │  Mobile App    │
│  - Bootstrap 5 UI       │  - Responsive UI │  - Native UI   │
│  - jQuery               │  - Offline Mode  │  - Offline Sync│
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                      Presentation Layer                      │
├─────────────────────────────────────────────────────────────┤
│  MVC Controllers         │  API Controllers                 │
│  - HomeController        │  - AuthController                │
│  - AdminController       │  - ProjectsController            │
│  - MobileController      │  - SamplesController             │
│  - WebAuthController     │  - SyncController                │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                       Business Logic Layer                   │
├─────────────────────────────────────────────────────────────┤
│  Services                                                    │
│  - AuthService          │  - SyncService                    │
│  - ResponseService      │  - ClientDetectionService         │
│  - [Future: EmailService, PDFService, etc.]                 │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                         Data Layer                           │
├─────────────────────────────────────────────────────────────┤
│  Entity Framework Core                                      │
│  - ApplicationDbContext                                     │
│  - Code-First Migrations                                    │
│  - Repository Pattern (implicit)                            │
└─────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    Database Layer (Cloud)                    │
├─────────────────────────────────────────────────────────────┤
│  SQL Server / Azure SQL                                     │
│  - Relational database                                      │
│  - Backup and replication                                   │
│  - Geographic distribution                                  │
└─────────────────────────────────────────────────────────────┘
```

### 3.2 Technology Stack

| Layer | Technology | Purpose |
|-------|-----------|---------|
| **Frontend** | HTML5, CSS3, Bootstrap 5, jQuery | Responsive UI |
| **Backend Framework** | ASP.NET Core 8.0 MVC | Web application framework |
| **API** | RESTful API, JWT Authentication | API services |
| **ORM** | Entity Framework Core 8.0 | Database access |
| **Database** | SQL Server / Azure SQL | Cloud database |
| **Authentication** | ASP.NET Identity + JWT | User authentication |
| **API Documentation** | Swagger/OpenAPI | API documentation |
| **Real-time** | SignalR | Notifications |
| **Version Control** | Git | Source control |

### 3.3 Deployment Architecture

```
Internet
    │
    ▼
┌──────────────────────────────────────────────┐
│         Load Balancer (Azure/Nginx)          │
└──────────────────────────────────────────────┘
    │                    │
    ▼                    ▼
┌──────────┐        ┌──────────┐
│ API Server│        │ API Server│ (Auto-scaled)
│ Instance 1│        │ Instance 2│
└──────────┘        └──────────┘
    │                    │
    └──────────┬─────────┘
               ▼
        ┌────────────────┐
        │  SQL Database  │
        │   (Azure SQL)  │
        │  Primary + Read│
        │   Replicas     │
        └────────────────┘
               │
               ▼
        ┌────────────────┐
        │  Backup Storage│
        │   (Azure Blob)  │
        └────────────────┘
```

---

## 4. UML Diagrams

### 4.1 Use Case Diagram

```
                             ┌─────────────────────┐
                             │   WMVCS System      │
                             └─────────────────────┘
                                     │
        ┌────────────────────────────┼─────────────────────────────┐
        │                            │                             │
        ▼                            ▼                             ▼
┌──────────────────┐     ┌────────────────────┐      ┌──────────────────┐
│     Admin        │     │  Project Manager   │      │  Field Officer   │
└──────────────────┘     └────────────────────┘      └──────────────────┘
        │                           │                           │
        ├─ Manage Users             ├─ Create Projects          ├─ View All Samples
        ├─ View Dashboard           ├─ Schedule Events          ├─ Approve Samples
        ├─ Export Reports           ├─ Assign Volunteers        ├─ Review Sync Status
        ├─ Configure System         ├─ View Statistics          └─ Manage Projects
        └─ Audit Logs               └─ Generate Reports
        
        ┌────────────────────────┐
        │      Volunteer         │
        └────────────────────────┘
                   │
                   ├─ Register Account
                   ├─ View Profile
                   ├─ Submit Samples (Offline)
                   ├─ Sync Data
                   ├─ View Events
                   ├─ RSVP to Events
                   ├─ Check In/Out
                   ├─ View My Samples
                   └─ Update Availability
                   
        ┌────────────────────────┐
        │       Viewer           │
        └────────────────────────┘
                   │
                   ├─ View Public Projects
                   ├─ View Statistics
                   └─ Export Public Data
```

### 4.2 Class Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                         ApplicationUser                          │
├─────────────────────────────────────────────────────────────────┤
│ - Id: string                                                    │
│ - Email: string                                                 │
│ - FirstName: string                                             │
│ - LastName: string                                              │
│ - Phone: string                                                 │
│ - Role: UserRole                                                │
│ - IsActive: bool                                                │
│ - CreatedAt: DateTime                                           │
│ - LastLoginAt: DateTime?                                        │
│ - TwoFactorEnabled: bool                                        │
│ - EmergencyContact: string                                      │
│ - Notes: string                                                 │
├─────────────────────────────────────────────────────────────────┤
│ + Volunteers: ICollection<Volunteer>                            │
│ + CreatedProjects: ICollection<Project>                         │
│ + Samples: ICollection<Sample>                                  │
│ + Notifications: ICollection<Notification>                      │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼ 1:1
┌─────────────────────────────────────────────────────────────────┐
│                            Volunteer                             │
├─────────────────────────────────────────────────────────────────┤
│ - VolunteerId: Guid                                             │
│ - UserId: string                                                │
│ - Skills: string                                                │
│ - Availability: string                                          │
│ - EmergencyContact: string                                      │
│ - Notes: string                                                 │
│ - CreatedAt: DateTime                                           │
├─────────────────────────────────────────────────────────────────┤
│ + User: ApplicationUser                                         │
│ + Samples: ICollection<Sample>                                  │
│ + Attendances: ICollection<Attendance>                          │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                             Project                              │
├─────────────────────────────────────────────────────────────────┤
│ - ProjectId: Guid                                               │
│ - Title: string                                                 │
│ - Description: string                                           │
│ - Objectives: string                                            │
│ - StartDate: DateTime?                                          │
│ - EndDate: DateTime?                                            │
│ - Status: ProjectStatus                                         │
│ - Location: string                                              │
│ - CreatedBy: string                                             │
│ - CreatedAt: DateTime                                           │
├─────────────────────────────────────────────────────────────────┤
│ + CreatedByUser: ApplicationUser                                │
│ + Events: ICollection<Event>                                    │
│ + Samples: ICollection<Sample>                                  │
└─────────────────────────────────────────────────────────────────┘
        1 │                           │ *
          ▼                           ▼
┌─────────────────────┐    ┌─────────────────────────────────────┐
│       Event         │    │            Sample                    │
├─────────────────────┤    ├─────────────────────────────────────┤
│ - EventId: Guid     │    │ - SampleId: Guid                    │
│ - ProjectId: Guid   │    │ - ProjectId: Guid                   │
│ - Title: string     │    │ - VolunteerId: Guid                 │
│ - Description: string│   │ - Timestamp: DateTime               │
│ - EventDate: DateTime│   │ - Latitude: double?                 │
│ - MeetPoint: string │    │ - Longitude: double?                │
│ - Status: EventStatus│   │ - PH: decimal?                      │
│ - Capacity: int?    │    │ - Temperature: decimal?             │
├─────────────────────┤    │ - Turbidity: decimal?               │
│ + Project: Project  │    │ - Conductivity: decimal?            │
│ + Attendances: ICollection<Attendance>│ - Notes: string          │
└─────────────────────┘    │ - MediaLocation: string             │
        1 │                │ - SyncStatus: SyncStatus             │
          │                │ - ClientGeneratedId: string          │
          ▼ *              ├─────────────────────────────────────┤
┌─────────────────────┐    │ + Project: Project                  │
│    Attendance       │    │ + Volunteer: Volunteer              │
├─────────────────────┤    └─────────────────────────────────────┘
│ - AttendanceId: Guid│
│ - EventId: Guid     │
│ - VolunteerId: Guid │
│ - CheckInTime: DateTime?│
│ - Status: AttendanceStatus│
├─────────────────────┤
│ + Event: Event      │
│ + Volunteer: Volunteer│
└─────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                          Notification                           │
├─────────────────────────────────────────────────────────────────┤
│ - NotificationId: Guid                                          │
│ - UserId: string                                                │
│ - Message: string                                               │
│ - Type: NotificationType                                        │
│ - Priority: NotificationPriority                                │
│ - IsRead: bool                                                  │
│ - SentAt: DateTime                                              │
├─────────────────────────────────────────────────────────────────┤
│ + User: ApplicationUser                                         │
└─────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────┐
│                            AuditLog                              │
├─────────────────────────────────────────────────────────────────┤
│ - AuditId: Guid                                                 │
│ - UserId: string?                                               │
│ - ActionType: string                                            │
│ - ResourceType: string                                          │
│ - Timestamp: DateTime                                           │
│ - Severity: AuditSeverity                                       │
│ - IpAddress: string?                                            │
├─────────────────────────────────────────────────────────────────┤
│ + User: ApplicationUser?                                        │
└─────────────────────────────────────────────────────────────────┘

<<enumeration>>
ProjectStatus
├ Planning = 0
├ Active = 1
├ OnHold = 2
├ Completed = 3
└ Cancelled = 4

<<enumeration>>
SyncStatus
├ Synced = 0
├ Queued = 1
├ Syncing = 2
├ Failed = 3
└ Conflict = 4

<<enumeration>>
UserRole
├ Admin = 0
├ ProjectManager = 1
├ FieldOfficer = 2
├ Volunteer = 3
└ Viewer = 4
```

### 4.3 Sequence Diagram - Field Sample Collection (Offline)

```
Volunteer        Mobile Browser      AuthService      SyncService     Database
   │                    │                │                │              │
   │  1. Submit Sample  │                │                │              │
   ├───────────────────►│                │                │              │
   │   (Offline Mode)   │                │                │              │
   │                    │                │                │              │
   │  2. Store Locally  │                │                │              │
   │◄───────────────────┤                │                │              │
   │                    │                │                │              │
   │  [User Continues Working Offline]   │                │              │
   │                    │                │                │              │
   │                    │ 3. Connection  │                │              │
   │                    │    Detected   │                │              │
   │                    ├───────────────►│                │              │
   │                    │                │                │              │
   │                    │ 4. Auto Sync   │                │              │
   │                    ├────────────────────────────────►│              │
   │                    │                │                │              │
   │                    │ 5. Validate    │                │              │
   │                    │    User        │                │              │
   │                    ├───────────────►│                │              │
   │                    │                │                │              │
   │                    │ 6. Save to DB  │                │              │
   │                    │                │                ├─────────────►│
   │                    │                │                │              │
   │                    │ 7. Update Status                │              │
   │                    │◄────────────────────────────────┤              │
   │                    │                │                │              │
   │                    │ 8. Update UI   │                │              │
   │ 9. Success         │◄───────────────┤                │              │
   │◄───────────────────┤                │                │              │
```

### 4.4 Sequence Diagram - User Authentication

```
User            Browser        AuthController    AuthService    Identity      Database
  │                │                 │                │             │             │
  │ 1. Login       │                 │                │             │             │
  ├───────────────►│                 │                │             │             │
  │                │                 │                │             │             │
  │ 2. POST /api/auth/login          │                │             │             │
  │                ├────────────────►│                │             │             │
  │                │                 │                │             │             │
  │ 3. LoginAsync                     │                │             │             │
  │                │                 ├───────────────►│             │             │
  │                │                 │                │             │             │
  │ 4. FindUser by Email              │                │             │             │
  │                │                 │                ├────────────►│             │
  │                │                 │                │             │             │
  │ 5. Verify Password                │                │             │             │
  │                │                 │                ├────────────►│             │
  │                │                 │                │             │             │
  │ 6. Generate JWT                   │                │             │             │
  │                │                 │                ├────────────►│             │
  │                │                 │                │             │             │
  │ 7. Update LastLogin               │                │             │             │
  │                │                 │                ├────────────►│             │
  │                │                 │                │             │             │
  │ 8. Return Token                   │                │             │             │
  │                │                 │◄───────────────┤             │             │
  │                │                 │                │             │             │
  │ 9. Return Response                │                │             │             │
  │                │◄────────────────┤                │             │             │
  │                │                 │                │             │             │
  │ 10. Store Token                   │                │             │             │
  │                │                 │                │             │             │
  │ 11. Redirect to Dashboard         │                │             │             │
  │◄──────────────────────────────────┤                │             │             │
```

---

## 5. Entity Relationship Diagram

### 5.1 ER Diagram

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                          ApplicationUser                                     │
│  ┌─────────────────────────────────────────────────────────────────────┐   │
│  │ PK │ UserId            │ string                                      │   │
│  │    │ Email             │ string (unique)                             │   │
│  │    │ FirstName         │ string                                      │   │
│  │    │ LastName          │ string                                      │   │
│  │    │ Phone             │ string?                                     │   │
│  │    │ Role              │ UserRole                                    │   │
│  │    │ IsActive          │ bool                                        │   │
│  │    │ CreatedAt         │ DateTime                                    │   │
│  │    │ LastLoginAt       │ DateTime?                                   │   │
│  │    │ TwoFactorEnabled  │ bool                                        │   │
│  │    │ EmergencyContact  │ string?                                     │   │
│  │    │ Notes             │ string?                                     │   │
│  └─────────────────────────────────────────────────────────────────────┘   │
│                                     1                                        │
│                                     │                                        │
│                                     │ PK,FK                                  │
│                                     ▼                                        │
│  ┌─────────────────────────────────────────────────────────────────────┐   │
│  │                               Volunteer                              │   │
│  │  PK │ VolunteerId       │ Guid                                       │   │
│  │  FK │ UserId            │ string    ──────┐                          │   │
│  │     │ Skills            │ string?         │                          │   │
│  │     │ Availability      │ string?         │                          │   │
│  │     │ EmergencyContact  │ string?         │                          │   │
│  │     │ Notes             │ string?         │                          │   │
│  │     │ CreatedAt         │ DateTime        │                          │   │
│  │     │ UpdatedAt         │ DateTime?       │                          │   │
│  └─────────────────────────────────────────────────────────────────────┘   │
│            1                                                           *     │
│             │                                                            │   │
│             │                                                            1  │
│             │                                                            │   │
│        PK,FK│                                                            │   │
│             ▼                                                            │   │
│  ┌─────────────────────────────────────────────────────────────────────┐   │
│  │                               Project                                │   │
│  │  PK │ ProjectId         │ Guid                                       │   │
│  │  FK │ CreatedBy         │ string ────────────────────────────────────┘   │
│  │     │ Title             │ string                                      │   │
│  │     │ Description       │ string?                                     │   │
│  │     │ Objectives        │ string?                                     │   │
│  │     │ StartDate         │ DateTime?                                   │   │
│  │     │ EndDate           │ DateTime?                                   │   │
│  │     │ Status            │ ProjectStatus                               │   │
│  │     │ Location          │ string?                                     │   │
│  │     │ CreatedAt         │ DateTime                                    │   │
│  │     │ UpdatedAt         │ DateTime?                                   │   │
│  └─────────────────────────────────────────────────────────────────────┘   │
│        1                               │                                    │
│        │                               │                                    │
│        │                               │ *                                   │
│        │ PK,FK                         │                                    │
│        ▼                               │                                    │
│  ┌─────────────────────┐           PK,FK│                                    │
│  │       Event         │               │                                    │
│  │  PK │ EventId       │               │                                    │
│  │  FK │ ProjectId     │───────────────┘                                    │
│  │     │ Title         │                                                    │
│  │     │ Description   │                                                    │
│  │     │ EventDate     │                                                    │
│  │     │ Status        │                                                    │
│  │     │ CreatedBy     │                                                    │
│  │     │ CreatedAt     │                                                    │
│  │     │ UpdatedAt     │                                                    │
│  └─────────────────────┘                                                    │
│        1 │                                                                  │
│        │ │                                                                  │
│        │ │ *                                                                │
│        │ │                                                                  │
│        ▼ │ PK,FK                                                            │
│  ┌─────────────────────┐                                                   │
│  │    Attendance       │                                                   │
│  │  PK │ AttendanceId  │                                                   │
│  │  FK │ EventId       │──────────┐                                        │
│  │  FK │ VolunteerId   │───────────────────┐                               │
│  │     │ CheckInTime   │             1     │                               │
│  │     │ CheckOutTime  │             │     │                               │
│  │     │ Status        │       PK,FK │     │                               │
│  │     │ CreatedAt     │             │     │                               │
│  │     │ UpdatedAt     │             ▼     │                               │
│  │     │ Latitude      │  ┌───────────────────────────────────────┐       │
│  │     │ Longitude     │  │              Sample                   │       │
│  │     │ Notes         │  │  PK │ SampleId      │ Guid           │       │
│  └─────────────────────┘  │  FK │ ProjectId     │ ───────────────┼───────┘
└────────────────────────────┘  FK │ VolunteerId   │               │
                                   │   Timestamp   │ DateTime       │
                                   │   Latitude    │ double?        │ 1
                                   │   Longitude   │ double?        │
                                   │   PH          │ decimal?       │
                                   │   Temperature │ decimal?       │ PK,FK│
                                   │   Turbidity   │ decimal?       │
                                   │   Conductivity│ decimal?       │
                                   │   Notes       │ string?        │
                                   │   SyncStatus  │ SyncStatus     │
                                   │   ClientGeneratedId │ string?  │
                                   │   CreatedAt   │ DateTime       │
                                   │   UpdatedAt   │ DateTime?      │
                                   │   LastSyncAttempt │ DateTime?  │
                                   │   SyncAttempts│ int            │
                                   │   LastSyncError│ string?       │
                                   └─────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────┐
│                          Notification                                       │
│  ┌─────────────────────────────────────────────────────────────────────┐   │
│  │ PK │ NotificationId  │ Guid                                          │   │
│  │ FK │ UserId          │ string      ────────────────────────────┐    │   │
│  │    │ Message         │ string                                      │    │
│  │    │ Type            │ NotificationType                            │    │
│  │    │ Priority        │ NotificationPriority                         │    │
│  │    │ IsRead          │ bool                                         │    │
│  │    │ SentAt          │ DateTime                                     │    │
│  │    │ ExpiresAt       │ DateTime?                                    │    │
│  └─────────────────────────────────────────────────────────────────────┘   │
│                                                                             │
│  ┌─────────────────────────────────────────────────────────────────────┐   │
│  │                          AuditLog                                    │   │
│  │ PK │ AuditId        │ Guid                                           │   │
│  │ FK │ UserId         │ string?     ────────────────────────────┐      │   │
│  │    │ ActionType     │ string                                      │      │
│  │    │ ResourceType   │ string                                      │      │
│  │    │ Timestamp      │ DateTime                                    │      │
│  │    │ Severity       │ AuditSeverity                               │      │
│  │    │ IpAddress      │ string?                                     │      │
│  │    │ UserAgent      │ string?                                     │      │
│  │    │ Details        │ string?                                     │      │
│  └─────────────────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────────────────┘

Legend:
PK = Primary Key
FK = Foreign Key
* = Many relationship
1 = One relationship
? = Nullable field
```

### 5.2 Database Indexes

| Table | Column(s) | Type | Purpose |
|-------|-----------|------|---------|
| ApplicationUser | Email | Unique | Fast login lookup |
| ApplicationUser | Role, IsActive | Non-unique | Role-based filtering |
| Sample | Timestamp | Non-unique | Chronological queries |
| Sample | ProjectId, Timestamp | Composite | Project-based queries |
| Sample | VolunteerId, Timestamp | Composite | User-based queries |
| Sample | SyncStatus | Non-unique | Sync queue processing |
| Event | ProjectId, EventDate | Composite | Event listings |
| Event | EventDate, Status | Composite | Upcoming events |
| Attendance | EventId, VolunteerId | Composite | RSVP lookups |
| Notification | UserId, IsRead, SentAt | Composite | Notification queries |
| AuditLog | Timestamp, UserId | Composite | Audit reporting |

---

## 6. Design Patterns and Architectural Patterns

### 6.1 Architectural Patterns

#### 6.1.1 Layered Architecture

The system employs a **three-tier layered architecture**:

1. **Presentation Layer** (Controllers, Views)
   - Handles HTTP requests and responses
   - Manages UI rendering
   - Implements view models

2. **Business Logic Layer** (Services)
   - Contains core business logic
   - Implements business rules
   - Coordinates between data and presentation

3. **Data Access Layer** (Entity Framework Core)
   - Handles database operations
   - Manages entity relationships
   - Provides data abstraction

**Benefits:**
- Separation of concerns
- Testability
- Maintainability
- Scalability

#### 6.1.2 Repository Pattern (Implicit via EF Core)

Entity Framework Core inherently implements the Repository pattern:
- `DbContext` acts as unit of work
- `DbSet<T>` acts as repository
- Provides abstraction from database specifics

**Benefits:**
- Data access abstraction
- Testability with in-memory providers
- Centralized query logic

#### 6.1.3 Model-View-Controller (MVC)

The web application follows **MVC pattern**:
- **Models**: Domain entities and DTOs
- **Views**: Razor templates for HTML generation
- **Controllers**: Handle requests, coordinate services

**Benefits:**
- Separation of concerns
- Code reusability
- Testability

#### 6.1.4 RESTful API Architecture

API endpoints follow **REST principles**:
- Resource-based URLs
- HTTP methods (GET, POST, PUT, DELETE)
- Stateless communication
- JSON data exchange

**Benefits:**
- Standard interface
- Scalability
- Client-server independence

### 6.2 Design Patterns

#### 6.2.1 Dependency Injection

**Usage:** Throughout the application via ASP.NET Core DI container

**Example:**
```csharp
public class ProjectsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(
        ApplicationDbContext context, 
        ILogger<ProjectsController> logger)
    {
        _context = context;
        _logger = logger;
    }
}
```

**Benefits:**
- Loose coupling
- Testability
- Maintainability

#### 6.2.2 Strategy Pattern

**Usage:** Authentication strategies for different client types

**Example:**
```csharp
public interface IResponseService
{
    Task<IActionResult> CreateLoginResponse(ClientType type, LoginResponse response);
}

public enum ClientType { WebClient, MobileApp, ApiClient }
```

**Benefits:**
- Flexible authentication
- Extensibility
- Client-specific responses

#### 6.2.3 Factory Pattern

**Usage:** Object creation for DTOs and responses

**Example:**
```csharp
public class ResponseService : IResponseService
{
    public Task<IActionResult> CreateLoginResponse(ClientType type, LoginResponse response)
    {
        return type switch
        {
            ClientType.WebClient => CreateWebLoginResponse(response),
            ClientType.MobileApp => CreateMobileLoginResponse(response),
            ClientType.ApiClient => CreateApiLoginResponse(response),
            _ => throw new NotSupportedException()
        };
    }
}
```

**Benefits:**
- Centralized object creation
- Client-specific responses
- Maintainability

#### 6.2.4 Observer Pattern

**Usage:** SignalR for real-time notifications

**Example:**
```csharp
public class NotificationHub : Hub
{
    public async Task SendNotification(string userId, string message)
    {
        await Clients.User(userId).SendAsync("ReceiveNotification", message);
    }
}
```

**Benefits:**
- Real-time updates
- Decoupled communication
- Scalable notifications

### 6.3 Non-Functional Requirements Implementation

#### 6.3.1 Security Requirements

**Authentication & Authorization:**
- JWT tokens for API authentication
- Cookie-based authentication for web
- ASP.NET Identity for user management
- Role-based access control (RBAC)

**Data Protection:**
- HTTPS enforcement in production
- Parameterized queries via EF Core
- Password hashing with ASP.NET Identity
- Audit logging for sensitive operations

**Input Validation:**
- Data annotations on models
- Fluent validation for DTOs
- Client-side and server-side validation
- SQL injection prevention via EF Core

#### 6.3.2 Performance Requirements

**Database Optimization:**
- Indexed columns for frequent queries
- Pagination for large datasets
- Lazy loading disabled, explicit includes
- Query optimization with compiled queries

**Caching Strategy:**
- Response caching for static data
- Browser caching via headers
- Session state for user context
- Future: Redis for distributed caching

**API Optimization:**
- Async/await for I/O operations
- Gzip compression
- Connection pooling
- Efficient JSON serialization

#### 6.3.3 Reliability Requirements

**Error Handling:**
- Global exception middleware
- Try-catch blocks in controllers
- Graceful degradation
- User-friendly error messages

**Data Integrity:**
- Database transactions for atomic operations
- Foreign key constraints
- Optimistic concurrency control
- Offline data conflict resolution

**Monitoring:**
- Structured logging with ILogger
- Performance counters
- Health check endpoints
- Future: Application Insights integration

#### 6.3.4 Scalability Requirements

**Horizontal Scaling:**
- Stateless API design
- Cloud database with read replicas
- Load balancer support
- Session state externalization

**Database Scaling:**
- Azure SQL auto-scaling
- Read replicas for reporting
- Partitioning strategy for large tables
- Archival strategy for old data

**Infrastructure:**
- Container support via Docker
- CI/CD pipeline ready
- Environment-specific configurations
- Auto-scaling policies

---

## 7. Security Implementation

### 7.1 Authentication & Authorization

#### 7.1.1 JWT Authentication

**Implementation:**
```csharp
// JWT Configuration
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});
```

**Security Features:**
- RSA or HMAC signing
- Token expiration (15 minutes)
- Refresh tokens for extended sessions
- Secure token storage in localStorage/HttpOnly cookies

#### 7.1.2 Password Security

**Requirements:**
- Minimum 8 characters
- At least 1 uppercase letter
- At least 1 lowercase letter
- At least 1 digit
- At least 1 special character
- Unique characters required

**Implementation:**
```csharp
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;
});
```

**Storage:**
- ASP.NET Identity Password Hasher (PBKDF2)
- Salted hashing
- Iteration count: 100,000+

#### 7.1.3 Role-Based Access Control (RBAC)

**Roles Defined:**
- **Admin**: Full system access
- **ProjectManager**: Project and event management
- **FieldOfficer**: Sample approval and review
- **Volunteer**: Field data collection
- **Viewer**: Read-only access

**Implementation:**
```csharp
[Authorize(Roles = "Admin,ProjectManager")]
public class ProjectsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequest request)
    {
        // Only Admin and ProjectManager can create projects
    }
}
```

### 7.2 SQL Injection Prevention

**Entity Framework Core:**
- All queries use parameterized SQL
- No raw SQL concatenation
- Type-safe LINQ queries

**Example:**
```csharp
// Safe - EF Core generates parameterized query
var samples = await _context.Samples
    .Where(s => s.ProjectId == projectId && s.Timestamp > startDate)
    .ToListAsync();

// Generated SQL (parameterized):
// SELECT * FROM Samples WHERE ProjectId = @p0 AND Timestamp > @p1
```

**Additional Protection:**
- Input validation on all endpoints
- Whitelist validation for enums
- Sanitization of user inputs
- Database permissions with least privilege

### 7.3 HTTPS Enforcement

**Configuration:**
```csharp
// Production environment
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}
```

**Security Headers:**
- Strict Transport Security (HSTS)
- Content Security Policy (CSP)
- X-Frame-Options
- X-Content-Type-Options
- Referrer-Policy

### 7.4 Audit Logging

**Comprehensive Logging:**
```csharp
public class AuditLog
{
    public Guid AuditId { get; set; }
    public string? UserId { get; set; }
    public string ActionType { get; set; }
    public string ResourceType { get; set; }
    public DateTime Timestamp { get; set; }
    public AuditSeverity Severity { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}
```

**Logged Actions:**
- User authentication (login/logout)
- Data creation/modification/deletion
- Permission changes
- Administrative actions
- Failed authentication attempts

**Benefits:**
- Compliance (GDPR, etc.)
- Security incident investigation
- User activity tracking
- Forensic analysis

### 7.5 Two-Factor Authentication (2FA)

**Implementation Status:** Framework ready, can be enabled

**Supported Methods:**
- SMS-based OTP
- Email-based OTP
- TOTP authenticator apps (Google Authenticator, etc.)

**Configuration:**
```csharp
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;
})
.AddDefaultTokenProviders();
```

### 7.6 Data Encryption

**At Rest:**
- Azure SQL transparent data encryption (TDE)
- Encrypted backups
- Secure key management via Azure Key Vault

**In Transit:**
- TLS 1.2+ for all communications
- Certificate pinning for mobile apps
- API authentication required

**Offline Data:**
- Encrypted localStorage in browser
- Secure token storage
- Encrypted file uploads

---

## 8. Error Handling

### 8.1 Global Exception Handling

**Middleware:**
```csharp
app.UseExceptionHandler("/Home/Error");

public class ErrorViewModel
{
    public string RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
```

### 8.2 Controller-Level Error Handling

**Pattern:**
```csharp
try
{
    var result = await _service.DoSomethingAsync();
    return Ok(result);
}
catch (NotFoundException ex)
{
    _logger.LogWarning(ex, "Resource not found");
    return NotFound(new { message = ex.Message });
}
catch (UnauthorizedAccessException ex)
{
    _logger.LogWarning(ex, "Unauthorized access");
    return Unauthorized(new { message = ex.Message });
}
catch (Exception ex)
{
    _logger.LogError(ex, "Unexpected error");
    return StatusCode(500, new { message = "An error occurred" });
}
```

### 8.3 Input Validation

**Data Annotations:**
```csharp
public class CreateProjectRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; }

    [Range(0, 14)]
    public decimal? PH { get; set; }

    [EmailAddress]
    public string Email { get; set; }
}
```

**Client-Side Validation:**
```javascript
$('#sampleForm').validate({
    rules: {
        ph: { required: true, min: 0, max: 14 },
        temperature: { required: true, min: -10, max: 50 }
    },
    messages: {
        ph: 'pH must be between 0 and 14',
        temperature: 'Temperature must be between -10°C and 50°C'
    }
});
```

### 8.4 Database Error Handling

**Transaction Management:**
```csharp
using var transaction = await _context.Database.BeginTransactionAsync();
try
{
    await _context.Samples.AddAsync(sample);
    await _context.SaveChangesAsync();
    await transaction.CommitAsync();
}
catch (DbUpdateException ex)
{
    await transaction.RollbackAsync();
    _logger.LogError(ex, "Database update failed");
    throw;
}
```

### 8.5 Offline Sync Error Handling

**Conflict Resolution:**
```csharp
public class SyncConflict
{
    public string ClientGeneratedId { get; set; }
    public string ConflictType { get; set; }
    public object ClientData { get; set; }
    public object ServerData { get; set; }
    public string Resolution { get; set; }
}
```

**Retry Logic:**
- Exponential backoff
- Maximum retry attempts (5)
- Dead letter queue for permanent failures
- User notification for unresolved conflicts

---

Continue in next message due to length limits...

