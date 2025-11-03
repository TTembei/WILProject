-- Corrected seed data for WMVCS demonstration
USE dbWMVCS;

-- Insert sample projects
INSERT INTO Projects (ProjectId, Title, Description, Objectives, StartDate, EndDate, Status, Location, CreatedBy, CreatedAt, UpdatedAt) VALUES
(NEWID(), 'River Water Quality Monitoring', 'Comprehensive water quality monitoring program for the main river system', 'Monitor water quality parameters, track trends, ensure environmental compliance', '2024-01-01', '2024-12-31', 0, 'Main River System', 'admin@wmvcs.com', GETDATE(), GETDATE()),
(NEWID(), 'Wetland Conservation Project', 'Protection and restoration of critical wetland habitats', 'Protect wetland ecosystems, restore degraded areas, monitor biodiversity', '2024-02-01', '2024-11-30', 0, 'Wetland Preserve', 'admin@wmvcs.com', GETDATE(), GETDATE()),
(NEWID(), 'Community Education Initiative', 'Educational programs for local communities about watershed protection', 'Educate public, promote conservation, build community awareness', '2024-03-01', '2024-10-31', 1, 'Community Centers', 'admin@wmvcs.com', GETDATE(), GETDATE());

-- Insert sample events
INSERT INTO Events (EventId, ProjectId, Title, Description, EventDate, EndDate, MeetPoint, Capacity, Status, RequiredEquipment, Instructions, CreatedBy, CreatedAt, UpdatedAt) VALUES
(NEWID(), (SELECT TOP 1 ProjectId FROM Projects WHERE Title = 'River Water Quality Monitoring'), 'Monthly Water Sampling', 'Regular monthly water quality sampling event', '2024-01-15 09:00:00', '2024-01-15 12:00:00', 'Main River Bridge', 20, 0, 'Water testing kit, GPS device, camera', 'Meet at bridge at 9 AM. Bring water bottles and snacks.', 'admin@wmvcs.com', GETDATE(), GETDATE()),
(NEWID(), (SELECT TOP 1 ProjectId FROM Projects WHERE Title = 'River Water Quality Monitoring'), 'Equipment Training Session', 'Training volunteers on water testing equipment', '2024-01-20 10:00:00', '2024-01-20 15:00:00', 'Community Center', 15, 0, 'Training materials, sample equipment', 'Hands-on training session. No prior experience required.', 'admin@wmvcs.com', GETDATE(), GETDATE()),
(NEWID(), (SELECT TOP 1 ProjectId FROM Projects WHERE Title = 'Wetland Conservation Project'), 'Wetland Cleanup Day', 'Community cleanup of wetland area', '2024-02-10 08:00:00', '2024-02-10 16:00:00', 'Wetland Preserve Entrance', 50, 0, 'Gloves, trash bags, water', 'Wear appropriate clothing and bring lunch.', 'admin@wmvcs.com', GETDATE(), GETDATE()),
(NEWID(), (SELECT TOP 1 ProjectId FROM Projects WHERE Title = 'Community Education Initiative'), 'School Education Program', 'Educational session for local schools', '2024-03-05 14:00:00', '2024-03-05 16:00:00', 'Elementary School', 30, 0, 'Presentation materials, samples', 'Interactive presentation for students.', 'admin@wmvcs.com', GETDATE(), GETDATE());

-- Insert sample volunteers
INSERT INTO Volunteers (VolunteerId, UserId, Skills, Availability, EmergencyContact, Notes, CreatedAt, UpdatedAt) VALUES
(NEWID(), NULL, 'Water Testing,Data Collection,GPS Navigation', 'Weekends', 'Jane Smith - 555-0102', 'Experienced in water quality testing', GETDATE(), GETDATE()),
(NEWID(), NULL, 'Education,Community Outreach,Public Speaking', 'Weekdays', 'Mike Johnson - 555-0202', 'Background in environmental education', GETDATE(), GETDATE()),
(NEWID(), NULL, 'Equipment Maintenance,Training,Technical Support', 'Flexible', 'Lisa Brown - 555-0302', 'Technical expertise in monitoring equipment', GETDATE(), GETDATE());

-- Insert sample water quality samples
INSERT INTO Samples (SampleId, ProjectId, VolunteerId, Timestamp, Latitude, Longitude, PH, Temperature, Turbidity, Conductivity, Notes, MediaLocation, SyncStatus, ClientGeneratedId, CreatedAt, UpdatedAt) VALUES
(NEWID(), (SELECT TOP 1 ProjectId FROM Projects WHERE Title = 'River Water Quality Monitoring'), (SELECT TOP 1 VolunteerId FROM Volunteers), '2024-01-15 10:30:00', 40.7128, -74.0060, 7.2, 15.5, 2.1, 450.0, 'Clear water, good conditions', NULL, 0, 'CLIENT_001', GETDATE(), GETDATE()),
(NEWID(), (SELECT TOP 1 ProjectId FROM Projects WHERE Title = 'River Water Quality Monitoring'), (SELECT TOP 1 VolunteerId FROM Volunteers), '2024-01-15 11:00:00', 40.7200, -74.0000, 7.0, 14.8, 1.8, 420.0, 'Slightly acidic, normal for area', NULL, 0, 'CLIENT_002', GETDATE(), GETDATE()),
(NEWID(), (SELECT TOP 1 ProjectId FROM Projects WHERE Title = 'River Water Quality Monitoring'), (SELECT TOP 1 VolunteerId FROM Volunteers), '2024-01-15 12:00:00', 40.7050, -74.0120, 7.5, 16.2, 3.2, 480.0, 'Higher turbidity due to recent rain', NULL, 0, 'CLIENT_003', GETDATE(), GETDATE());

PRINT 'Seed data inserted successfully!';
