-- Seed data for WMVCS demonstration
USE dbWMVCS;

-- Insert sample projects
INSERT INTO Projects (Id, Name, Description, Status, StartDate, EndDate, CreatedAt, UpdatedAt) VALUES
(1, 'River Water Quality Monitoring', 'Comprehensive water quality monitoring program for the main river system', 0, '2024-01-01', '2024-12-31', GETDATE(), GETDATE()),
(2, 'Wetland Conservation Project', 'Protection and restoration of critical wetland habitats', 0, '2024-02-01', '2024-11-30', GETDATE(), GETDATE()),
(3, 'Community Education Initiative', 'Educational programs for local communities about watershed protection', 1, '2024-03-01', '2024-10-31', GETDATE(), GETDATE());

-- Insert sample events
INSERT INTO Events (Id, ProjectId, Name, Description, EventDate, Location, MaxAttendees, CreatedAt, UpdatedAt) VALUES
(1, 1, 'Monthly Water Sampling', 'Regular monthly water quality sampling event', '2024-01-15 09:00:00', 'Main River Bridge', 20, GETDATE(), GETDATE()),
(2, 1, 'Equipment Training Session', 'Training volunteers on water testing equipment', '2024-01-20 10:00:00', 'Community Center', 15, GETDATE(), GETDATE()),
(3, 2, 'Wetland Cleanup Day', 'Community cleanup of wetland area', '2024-02-10 08:00:00', 'Wetland Preserve', 50, GETDATE(), GETDATE()),
(4, 3, 'School Education Program', 'Educational session for local schools', '2024-03-05 14:00:00', 'Elementary School', 30, GETDATE(), GETDATE());

-- Insert sample volunteers (these will be linked to users when they register)
INSERT INTO Volunteers (Id, UserId, FirstName, LastName, Email, Phone, Skills, Availability, EmergencyContact, EmergencyPhone, CreatedAt, UpdatedAt) VALUES
('00000000-0000-0000-0000-000000000001', NULL, 'John', 'Smith', 'john.smith@example.com', '555-0101', 'Water Testing,Data Collection', 'Weekends', 'Jane Smith', '555-0102', GETDATE(), GETDATE()),
('00000000-0000-0000-0000-000000000002', NULL, 'Sarah', 'Johnson', 'sarah.johnson@example.com', '555-0201', 'Education,Community Outreach', 'Weekdays', 'Mike Johnson', '555-0202', GETDATE(), GETDATE()),
('00000000-0000-0000-0000-000000000003', NULL, 'David', 'Brown', 'david.brown@example.com', '555-0301', 'Equipment Maintenance,Training', 'Flexible', 'Lisa Brown', '555-0302', GETDATE(), GETDATE());

-- Insert sample water quality samples
INSERT INTO Samples (Id, ProjectId, VolunteerId, SampleDate, Location, Latitude, Longitude, PH, Temperature, Turbidity, Conductivity, Notes, SyncStatus, CreatedAt, UpdatedAt) VALUES
(NEWID(), 1, '00000000-0000-0000-0000-000000000001', '2024-01-15 10:30:00', 'Main River Bridge', 40.7128, -74.0060, 7.2, 15.5, 2.1, 450.0, 'Clear water, good conditions', 0, GETDATE(), GETDATE()),
(NEWID(), 1, '00000000-0000-0000-0000-000000000001', '2024-01-15 11:00:00', 'Upstream Point', 40.7200, -74.0000, 7.0, 14.8, 1.8, 420.0, 'Slightly acidic, normal for area', 0, GETDATE(), GETDATE()),
(NEWID(), 1, '00000000-0000-0000-0000-000000000002', '2024-01-15 12:00:00', 'Downstream Point', 40.7050, -74.0120, 7.5, 16.2, 3.2, 480.0, 'Higher turbidity due to recent rain', 0, GETDATE(), GETDATE());

-- Insert sample notifications
INSERT INTO Notifications (Id, UserId, Title, Message, Type, IsRead, CreatedAt) VALUES
(NEWID(), NULL, 'New Project Available', 'River Water Quality Monitoring project is now accepting volunteers', 0, 0, GETDATE()),
(NEWID(), NULL, 'Training Session Scheduled', 'Equipment training session scheduled for January 20th', 1, 0, GETDATE()),
(NEWID(), NULL, 'Monthly Report Available', 'December 2023 water quality report is now available', 2, 0, GETDATE());

PRINT 'Seed data inserted successfully!';
