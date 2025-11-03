# WMVCS - UML Diagrams

This document contains UML diagrams in both text format (for reference) and Mermaid format (for rendering in GitHub and modern Markdown viewers).

## Table of Contents

1. [Use Case Diagram](#1-use-case-diagram)
2. [Class Diagram](#2-class-diagram)
3. [Sequence Diagrams](#3-sequence-diagrams)
4. [Activity Diagram](#4-activity-diagram)
5. [Component Diagram](#5-component-diagram)

---

## 1. Use Case Diagram

### 1.1 Text Representation

```
                          WMVCS System
                               │
        ┌──────────────────────┼──────────────────────┐
        │                      │                      │
        ▼                      ▼                      ▼
┌─────────────────┐   ┌──────────────────┐   ┌─────────────────┐
│     Admin       │   │ Project Manager │   │  Field Officer  │
└─────────────────┘   └──────────────────┘   └─────────────────┘
        │                       │                       │
        ├─ Manage Users         ├─ Create Projects      ├─ View All Samples
        ├─ View Dashboard       ├─ Schedule Events      ├─ Approve Samples
        ├─ Export Reports       ├─ Assign Volunteers    ├─ Review Sync Status
        ├─ Configure System     ├─ View Statistics      └─ Manage Projects
        └─ Audit Logs           └─ Generate Reports

┌─────────────────────────────────┐
│         Volunteer               │
└─────────────────────────────────┘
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

┌─────────────────────────────────┐
│         Viewer                  │
└─────────────────────────────────┘
               │
               ├─ View Public Projects
               ├─ View Statistics
               └─ Export Public Data
```

### 1.2 Mermaid Representation

```mermaid
graph TB
    subgraph WMVCS["WMVCS System"]
        Admin[Admin]
        PM[Project Manager]
        FO[Field Officer]
        Volunteer[Volunteer]
        Viewer[Viewer]
        
        Admin -->|Manage Users| UC1
        Admin -->|View Dashboard| UC2
        Admin -->|Export Reports| UC3
        Admin -->|Configure System| UC4
        Admin -->|Audit Logs| UC5
        
        PM -->|Create Projects| UC6
        PM -->|Schedule Events| UC7
        PM -->|Assign Volunteers| UC8
        PM -->|View Statistics| UC9
        
        FO -->|View All Samples| UC10
        FO -->|Approve Samples| UC11
        FO -->|Review Sync Status| UC12
        
        Volunteer -->|Register Account| UC13
        Volunteer -->|View Profile| UC14
        Volunteer -->|Submit Samples| UC15
        Volunteer -->|Sync Data| UC16
        Volunteer -->|View Events| UC17
        Volunteer -->|RSVP| UC18
        Volunteer -->|Check In/Out| UC19
        Volunteer -->|View Samples| UC20
        
        Viewer -->|View Public Data| UC21
        Viewer -->|View Statistics| UC22
    end
```

---

## 2. Class Diagram

### 2.1 Text Representation

See PROJECT_DOCUMENTATION.md §4.2 for detailed class diagram.

### 2.2 Mermaid Representation

```mermaid
classDiagram
    class ApplicationUser {
        +string UserId
        +string Email
        +string FirstName
        +string LastName
        +UserRole Role
        +bool IsActive
        +DateTime CreatedAt
        +ICollection~Volunteer~ Volunteers
        +ICollection~Project~ CreatedProjects
    }
    
    class Volunteer {
        +Guid VolunteerId
        +string UserId
        +string Skills
        +string Availability
        +ApplicationUser User
        +ICollection~Sample~ Samples
        +ICollection~Attendance~ Attendances
    }
    
    class Project {
        +Guid ProjectId
        +string Title
        +string Description
        +ProjectStatus Status
        +string CreatedBy
        +ApplicationUser CreatedByUser
        +ICollection~Event~ Events
        +ICollection~Sample~ Samples
    }
    
    class Event {
        +Guid EventId
        +Guid ProjectId
        +string Title
        +DateTime EventDate
        +EventStatus Status
        +Project Project
        +ICollection~Attendance~ Attendances
    }
    
    class Attendance {
        +Guid AttendanceId
        +Guid EventId
        +Guid VolunteerId
        +DateTime CheckInTime
        +AttendanceStatus Status
        +Event Event
        +Volunteer Volunteer
    }
    
    class Sample {
        +Guid SampleId
        +Guid ProjectId
        +Guid VolunteerId
        +DateTime Timestamp
        +decimal PH
        +decimal Temperature
        +decimal Turbidity
        +SyncStatus SyncStatus
        +Project Project
        +Volunteer Volunteer
    }
    
    class Notification {
        +Guid NotificationId
        +string UserId
        +string Message
        +NotificationType Type
        +bool IsRead
        +ApplicationUser User
    }
    
    class AuditLog {
        +Guid AuditId
        +string UserId
        +string ActionType
        +DateTime Timestamp
        +AuditSeverity Severity
        +ApplicationUser User
    }
    
    ApplicationUser ||--|| Volunteer : has
    ApplicationUser ||--o{ Project : creates
    ApplicationUser ||--o{ Notification : receives
    ApplicationUser ||--o{ AuditLog : generates
    
    Volunteer ||--o{ Sample : collects
    Volunteer ||--o{ Attendance : attends
    
    Project ||--o{ Event : contains
    Project ||--o{ Sample : contains
    
    Event ||--o{ Attendance : tracks
```

---

## 3. Sequence Diagrams

### 3.1 Login Sequence

```mermaid
sequenceDiagram
    participant U as User
    participant B as Browser
    participant AC as AuthController
    participant AS as AuthService
    participant DB as Database
    
    U->>B: Enter credentials
    B->>AC: POST /api/auth/login
    AC->>AS: LoginAsync(request)
    AS->>DB: Find user by email
    DB-->>AS: User data
    AS->>AS: Verify password
    AS->>AS: Generate JWT
    AS->>DB: Update LastLoginAt
    AS-->>AC: LoginResponse with token
    AC-->>B: 200 OK with JWT
    B->>B: Store token
    B-->>U: Redirect to dashboard
```

### 3.2 Offline Sample Submission

```mermaid
sequenceDiagram
    participant V as Volunteer
    participant MB as Mobile Browser
    participant LS as Local Storage
    participant SC as SyncController
    participant SS as SyncService
    participant DB as Database
    
    V->>MB: Submit sample (offline)
    MB->>LS: Store locally
    LS-->>MB: Confirm stored
    MB-->>V: Success (offline)
    
    Note over MB,LS: User continues working offline
    
    MB->>MB: Detect online status
    MB->>SC: POST /api/sync
    SC->>SS: ProcessSyncAsync(data)
    SS->>DB: Validate & save samples
    DB-->>SS: Confirmation
    SS->>SS: Resolve conflicts
    SS-->>SC: Sync result
    SC-->>MB: 200 OK with status
    MB->>LS: Mark as synced
    MB-->>V: Update UI
```

### 3.3 Create Project Sequence

```mermaid
sequenceDiagram
    participant A as Admin
    participant AC as AdminController
    participant DB as Database
    participant AL as AuditLog
    
    A->>AC: POST /api/projects
    AC->>AC: Validate request
    AC->>AC: Check authorization
    AC->>DB: Create project
    DB-->>AC: Project created
    AC->>AL: Log action
    AC-->>A: 201 Created
```

---

## 4. Activity Diagram

### 4.1 Sample Collection Workflow

```mermaid
flowchart TD
    Start([Volunteer starts]) --> CheckOnline{Online?}
    
    CheckOnline -->|Yes| OnlineFlow[Display active projects]
    CheckOnline -->|No| OfflineFlow[Load offline projects from cache]
    
    OnlineFlow --> SelectProject[Select project]
    OfflineFlow --> SelectProject
    
    SelectProject --> EnterData[Enter sample data]
    EnterData --> GetGPS{Get GPS?}
    
    GetGPS -->|Yes| RequestGPS[Request location]
    RequestGPS --> GPSResult{Success?}
    GPSResult -->|Yes| StoreData[Store coordinates]
    GPSResult -->|No| ManualLocation[Manual input]
    GetGPS -->|No| ManualLocation
    
    ManualLocation --> StoreData
    StoreData --> Validate{Valid data?}
    
    Validate -->|No| ShowError[Show error message]
    ShowError --> EnterData
    
    Validate -->|Yes| CheckOnline2{Online?}
    
    CheckOnline2 -->|Yes| SaveOnline[POST to API]
    SaveOnline --> SaveDB[(Save to database)]
    SaveDB --> Success[Success message]
    
    CheckOnline2 -->|No| SaveOffline[Save to local storage]
    SaveOffline --> QueueSync[Queue for sync]
    QueueSync --> Success
    
    Success --> CheckMore{More samples?}
    CheckMore -->|Yes| SelectProject
    CheckMore -->|No| End([Finish])
```

### 4.2 User Registration Workflow

```mermaid
flowchart TD
    Start([User starts registration]) --> FillForm[Fill registration form]
    FillForm --> ValidateForm{Valid data?}
    
    ValidateForm -->|No| ShowErrors[Show validation errors]
    ShowErrors --> FillForm
    
    ValidateForm -->|Yes| CheckEmail{Email exists?}
    
    CheckEmail -->|Yes| EmailExists[Show error: Email already registered]
    EmailExists --> FillForm
    
    CheckEmail -->|No| CreateUser[Create user account]
    CreateUser --> HashPassword[Hash password]
    HashPassword --> AssignRole[Assign default role Volunteer]
    AssignRole --> CreateProfile[Create volunteer profile]
    CreateProfile --> SaveDB[(Save to database)]
    
    SaveDB --> SendEmail[Send confirmation email]
    SendEmail --> LoginPrompt[Show login prompt]
    LoginPrompt --> End([Registration complete])
```

---

## 5. Component Diagram

### 5.1 System Components

```mermaid
graph LR
    subgraph Client["Client Layer"]
        WB[Web Browser]
        MB[Mobile Browser]
    end
    
    subgraph Presentation["Presentation Layer"]
        MVC[MVC Controllers]
        API[API Controllers]
    end
    
    subgraph Business["Business Logic Layer"]
        AS[AuthService]
        SS[SyncService]
        RS[ResponseService]
        CDS[ClientDetectionService]
    end
    
    subgraph Data["Data Access Layer"]
        EF[Entity Framework Core]
        CTX[ApplicationDbContext]
    end
    
    subgraph Database["Database"]
        SQL[(SQL Server)]
    end
    
    subgraph Auth["Authentication"]
        JWT[JWT Tokens]
        ID[Identity Framework]
    end
    
    WB --> MVC
    MB --> API
    
    MVC --> AS
    MVC --> SS
    API --> AS
    API --> SS
    API --> RS
    API --> CDS
    
    AS --> EF
    SS --> EF
    RS --> EF
    
    EF --> CTX
    CTX --> SQL
    
    AS --> ID
    ID --> JWT
```

---

## 6. Database Schema Diagram

### 6.1 Mermaid ER Diagram

```mermaid
erDiagram
    ApplicationUser ||--o| Volunteer : has
    ApplicationUser ||--o{ Project : creates
    ApplicationUser ||--o{ Notification : receives
    ApplicationUser ||--o{ AuditLog : generates
    
    Volunteer ||--o{ Sample : collects
    Volunteer ||--o{ Attendance : attends
    
    Project ||--o{ Event : contains
    Project ||--o{ Sample : contains
    
    Event ||--o{ Attendance : tracks
    
    ApplicationUser {
        string UserId PK
        string Email UK
        string FirstName
        string LastName
        string Role
        bool IsActive
        DateTime CreatedAt
    }
    
    Volunteer {
        Guid VolunteerId PK
        string UserId FK
        string Skills
        string Availability
    }
    
    Project {
        Guid ProjectId PK
        string Title
        string Status
        string CreatedBy FK
        DateTime CreatedAt
    }
    
    Event {
        Guid EventId PK
        Guid ProjectId FK
        string Title
        DateTime EventDate
        string Status
    }
    
    Sample {
        Guid SampleId PK
        Guid ProjectId FK
        Guid VolunteerId FK
        DateTime Timestamp
        decimal PH
        decimal Temperature
        string SyncStatus
    }
    
    Attendance {
        Guid AttendanceId PK
        Guid EventId FK
        Guid VolunteerId FK
        DateTime CheckInTime
        string Status
    }
    
    Notification {
        Guid NotificationId PK
        string UserId FK
        string Message
        bool IsRead
        DateTime SentAt
    }
    
    AuditLog {
        Guid AuditId PK
        string UserId FK
        string ActionType
        DateTime Timestamp
        string Severity
    }
```

---

## 7. State Diagrams

### 7.1 Project Status State Machine

```mermaid
stateDiagram-v2
    [*] --> Planning
    Planning --> Active: Start Project
    Planning --> Cancelled: Cancel
    
    Active --> OnHold: Pause
    Active --> Completed: Finish
    Active --> Cancelled: Cancel
    
    OnHold --> Active: Resume
    OnHold --> Cancelled: Cancel
    
    Completed --> [*]
    Cancelled --> [*]
```

### 7.2 Sync Status State Machine

```mermaid
stateDiagram-v2
    [*] --> Synced: Created online
    
    Synced --> Queued: Goes offline
    Queued --> Syncing: Sync started
    Syncing --> Synced: Success
    Syncing --> Failed: Error
    Failed --> Syncing: Retry
    Failed --> Conflict: Data conflict
    
    Conflict --> Synced: Resolved
    Conflict --> Failed: Resolution failed
    
    Synced --> [*]
```

---

## Notes

- All diagrams use standard UML notation where applicable
- Mermaid diagrams render in GitHub, GitLab, and modern Markdown viewers
- Text representations provided for accessibility and printing
- These diagrams complement the detailed documentation in PROJECT_DOCUMENTATION.md

---

**Last Updated:** December 2024  
**Diagram Version:** 1.0

