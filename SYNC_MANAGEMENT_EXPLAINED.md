# Sync Management Dashboard - How It Works

## 🎯 Purpose

The **Sync Management** page is a monitoring and management dashboard for the offline-first sync system. It allows administrators to:
- Monitor sync status across all users
- View pending samples waiting to sync
- Retry failed sync operations
- Resolve data conflicts
- View sync activity logs

## 🔄 How Offline Sync Works

### Workflow Overview

```
Field Volunteer (Offline)
       │
       ├─► Collects water sample data
       │   Stores locally in browser (localStorage)
       │
       ▼ (Goes Online)
       
Mobile Browser
       │
       ├─► Detects internet connection
       │   Automatically attempts sync
       │
       ▼
       
Backend Sync Process
       │
       ├─► Validates data
       ├─► Checks for conflicts
       ├─► Saves to Azure SQL Database
       ├─► Marks as Synced
       │
       ▼
       
Admin Dashboard
       │
       ├─► Monitors sync statistics
       ├─► Views pending/failed items
       └─► Can manually retry/force sync
```

## 📊 What Each Section Shows

### 1. Summary Cards (Top Row)

**Pending Sync:** Samples collected offline but not yet uploaded to server
- Status: `Queued`, `Syncing`, or `Failed`
- Action: Will auto-sync when online

**Synced Today:** Successfully uploaded samples in last 24 hours
- Status: `Synced`
- Shows successful completion

**Failed Syncs:** Samples that couldn't be uploaded
- Reasons: Network issues, validation errors, conflicts
- Action: Can retry manually

**Conflicts:** Data conflicts between local and server
- Occurs when: Same data modified offline by multiple users
- Action: Admin must resolve

### 2. Sync Status Section

**Sync Status:**
- Green icon = Ready/Completed
- Spinning icon = In progress
- Red icon = Error

**Connection Status:**
- Green WiFi = Online
- Red WiFi = Offline
- Updates automatically

### 3. Pending Samples Table

Shows samples waiting to sync:
- **Sample ID:** Unique identifier
- **Project:** Which project the sample belongs to
- **Volunteer:** Who collected it
- **Timestamp:** When it was collected
- **Status:** Current sync status
- **Retry Count:** Number of failed attempts
- **Actions:** 
  - Retry button: Manually retry this sample
  - Mark as Synced: Skip validation, force mark as complete

### 4. Sync Conflicts Table

Shows conflicting data:
- **Conflict ID:** Unique conflict identifier
- **Sample ID:** Which sample has the conflict
- **Conflict Type:** What kind of conflict
- **Server Value:** Data on server
- **Client Value:** Data from mobile device
- **Created:** When conflict detected
- **Actions:** Resolve button opens modal

### 5. Sync Log Table

Historical record of all sync activity:
- **Timestamp:** When action occurred
- **Action:** What was attempted (sync, retry, etc.)
- **Sample ID:** Which sample affected
- **Status:** Success/Failure
- **Message:** Details about the operation

## 🎮 How to Use It

### For Monitoring

1. **Check Summary Cards:** Quick overview of system health
2. **Review Pending Table:** See what's waiting
3. **Check Conflicts:** Address data issues
4. **View Log:** Investigate past issues

### For Manual Intervention

**Retry Failed Sync:**
1. Find failed sample in Pending table
2. Click red "Retry" button
3. System attempts upload again

**Force Sync:**
1. Click "Force Sync" button (top right)
2. System attempts all pending samples
3. Shows spinner while processing

**Resolve Conflict:**
1. Click "Resolve" button in Conflicts table
2. Modal shows conflict details
3. Choose resolution:
   - Use Server Value (keep server data)
   - Use Client Value (keep mobile data)
   - Merge Values (combine both)

## 🔧 Technical Implementation

### Backend

**Services:**
- `SyncService`: Core sync logic
- `SyncController`: API endpoints

**Data Flow:**
```
Mobile Device
    ↓ POST /api/sync
SyncController
    ↓ ProcessSyncAsync()
SyncService
    ↓ Validate & Process
Database (Azure SQL)
```

### Frontend

**JavaScript Functions:**
- `loadPendingSamples()`: Fetch pending items
- `loadConflicts()`: Fetch conflicts
- `loadSyncStatistics()`: Get summary counts
- `retrySync()`: Manually retry one sample
- `forceSync()`: Sync all pending items

**Auto-Refresh:**
- Updates every 30 seconds
- Real-time monitoring

### API Endpoints Used

```
GET  /api/sync/pending-samples   → Get pending samples
GET  /api/sync/conflicts         → Get conflicts
POST /api/sync/mark-synced/{id}  → Mark as synced
POST /api/sync/retry-sync/{id}   → Retry one sample
POST /api/sync/resolve-conflict/{id} → Resolve conflict
GET  /api/admin/statistics       → Get sync stats
```

## 📋 Sync Status Lifecycle

```
Queued → Syncing → Synced ✅
   ↓                  ↑
   └── Failed ──────┘
             ↓
         (Retry or Conflict)
```

**States:**
- **Queued (0):** Waiting to sync
- **Syncing (2):** Currently uploading
- **Synced (0):** Successfully completed
- **Failed (3):** Upload failed
- **Conflict (4):** Data conflict detected

## ⚠️ Current Issue

The dashboard shows all zeros because:

1. **Azure Firewall:** Your IP `102.219.163.231` is blocked
2. **API Can't Connect:** Can't load data from Azure SQL
3. **Empty Database:** No sync data yet

**To Fix:**
1. Add your IP to Azure firewall (see FIX_AZURE_FIREWALL.md)
2. Restart application
3. Dashboard will populate with real data

## 🎯 Expected Behavior

Once connected to Azure:

**With Data:**
- Pending samples show up
- Statistics update
- Tables populate
- Real-time monitoring works

**With No Issues:**
- All cards show green
- Tables are empty
- System working smoothly

**With Problems:**
- Failed samples visible
- Conflicts listed
- Admin can take action

## 💡 Use Cases

### Scenario 1: Normal Operation
- Volunteer collects samples offline
- Returns to WiFi range
- Auto-syncs to server
- Admin sees "Synced Today" increase
- No manual action needed

### Scenario 2: Sync Failure
- Sample fails to upload
- Appears in "Pending Samples"
- Admin clicks "Retry"
- Sample syncs successfully

### Scenario 3: Data Conflict
- Multiple users edit same sample
- Conflict appears in Conflicts table
- Admin reviews both versions
- Chooses correct data or merges
- Conflict resolved

### Scenario 4: Bulk Sync
- Admin wants to force all pending items
- Clicks "Force Sync" button
- All pending items attempt upload
- Success/failure logged

## 🔒 Security

**Role-Based Access:**
- Only Admin and ProjectManager can access
- Volunteers cannot see this page

**Audit Trail:**
- All actions logged
- Sync history maintained
- Conflict resolution tracked

## 📱 Mobile Integration

The mobile app (SampleEntry) integrates with this:
- Collects data offline
- Stores in localStorage
- Auto-detects online status
- Sends to `/api/sync` endpoint
- Admin sees it appear here

---

**In Summary:** This is an offline-first sync monitoring system that keeps track of field data collected offline and automatically/uploads it when connectivity is available, with admin oversight for failures and conflicts.

