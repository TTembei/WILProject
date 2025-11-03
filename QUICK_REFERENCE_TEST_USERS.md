# Quick Reference: All Test Users

## 🔐 Login Credentials

### Admin Access
```
Email: admin@wmvcs.com
Password: Admin@123
Role: System Administrator
```

### Project Managers
```
Email: pm@wmvcs.com
Password: Pm@12345
Name: Alice Project

Email: pm2@wmvcs.com
Password: Pm@12345
Name: Bob Manager
```

### Field Officers
```
Email: fo1@wmvcs.com
Password: Fo@12345
Name: Charlie Field

Email: fo2@wmvcs.com
Password: Fo@12345
Name: Diana Officer

Email: fo3@wmvcs.com
Password: Fo@12345
Name: Edward Supervisor
```

### Volunteers
```
Email: volunteer1@wmvcs.com | Password: Vol@12345 | Name: John Smith
Email: volunteer2@wmvcs.com | Password: Vol@12345 | Name: Sarah Johnson
Email: volunteer3@wmvcs.com | Password: Vol@12345 | Name: Mike Williams
Email: volunteer4@wmvcs.com | Password: Vol@12345 | Name: Emily Brown
Email: volunteer5@wmvcs.com | Password: Vol@12345 | Name: David Jones
Email: volunteer6@wmvcs.com | Password: Vol@12345 | Name: Lisa Garcia
Email: volunteer7@wmvcs.com | Password: Vol@12345 | Name: James Miller
Email: volunteer8@wmvcs.com | Password: Vol@12345 | Name: Maria Davis
Email: volunteer9@wmvcs.com | Password: Vol@12345 | Name: Robert Rodriguez
Email: volunteer10@wmvcs.com | Password: Vol@12345 | Name: Jennifer Martinez
```

### Viewers (Read-Only)
```
Email: viewer@wmvcs.com
Password: View@12345
Name: Read-Only Viewer

Email: viewer2@wmvcs.com
Password: View@12345
Name: Audit User
```

## 📊 Quick Stats

- **Total Users:** 18
- **Total Roles:** 5
- **Can Submit Samples:** 13 (Volunteers + Field Officers)
- **Can Create Projects:** 4 (Admin + PMs)
- **Read-Only Access:** 2 (Viewers)

## 🧪 Test Scenarios

### Test Admin Dashboard
```
Login: admin@wmvcs.com
Navigate: /Admin/Dashboard
Expected: Full access, all features visible
```

### Test Project Management
```
Login: pm@wmvcs.com
Navigate: /Admin/Projects
Expected: Can create/edit projects
```

### Test Field Sample Collection
```
Login: volunteer1@wmvcs.com
Navigate: /Mobile/SampleEntry
Expected: Mobile interface, can submit samples
```

### Test Read-Only Access
```
Login: viewer@wmvcs.com
Navigate: /Admin/Dashboard
Expected: Can view but cannot modify
```

### Test Volunteer Tracking
```
Login: admin@wmvcs.com
Navigate: /Admin/Users
Expected: See all 13 volunteer records with diverse skills
```

## 🎯 Role Permissions

| Role | Dashboard | Create Projects | Manage Users | Submit Samples | View Reports | Modify Settings |
|------|-----------|-----------------|--------------|----------------|--------------|-----------------|
| Admin | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| Project Manager | ✅ | ✅ | ❌ | ✅ | ✅ | ❌ |
| Field Officer | ✅ | ❌ | ❌ | ✅ | ✅ | ❌ |
| Volunteer | ✅ | ❌ | ❌ | ✅ | ✅ | ❌ |
| Viewer | ✅ | ❌ | ❌ | ❌ | ✅ | ❌ |

## 📋 Quick Test Checklist

Copy and use this for testing:

```
Admin Testing
☐ Login as admin@wmvcs.com
☐ View dashboard statistics
☐ Access all admin pages
☐ Create/edit projects
☐ View all users
☐ Modify system settings

Project Manager Testing
☐ Login as pm@wmvcs.com
☐ Create new project
☐ View projects list
☐ Access reports
☐ Cannot see user management

Field Officer Testing
☐ Login as fo1@wmvcs.com
☐ View assigned projects
☐ Submit field samples
☐ Track attendance
☐ Cannot create projects

Volunteer Testing
☐ Login as volunteer1@wmvcs.com
☐ Access mobile interface
☐ Submit sample via mobile
☐ View own samples
☐ Register for events
☐ Cannot access admin pages

Viewer Testing
☐ Login as viewer@wmvcs.com
☐ View dashboard (read-only)
☐ View reports
☐ Cannot submit samples
☐ Cannot modify any data

Multi-User Scenario
☐ Admin creates project
☐ Volunteers register for event
☐ Field Officers track attendance
☐ Volunteers submit samples
☐ Viewers generate reports
```

## 🔑 Password Pattern

All users follow simple pattern for easy testing:

- **Admin:** Admin@123
- **PMs:** Pm@12345
- **Field Officers:** Fo@12345
- **Volunteers:** Vol@12345
- **Viewers:** View@12345

## 🚀 How to Access

1. Navigate to: `http://localhost:7157/Auth/Login`
2. Enter any email/password above
3. Click "Login"
4. Automatically redirected to appropriate dashboard

## 📁 Related Documentation

- **EXPANDED_USER_SEEDING.md** - Full details on user creation
- **USER_ROLES_AND_TRACKING_COMPLETE.md** - Original implementation
- **QUICK_REFERENCE_TEST_USERS.md** - This file

---

**All 18 users ready for comprehensive testing!**

