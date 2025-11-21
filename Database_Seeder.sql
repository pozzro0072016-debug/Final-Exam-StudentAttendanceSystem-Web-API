-- ============================================
-- Sample Data Seeder for Attendance System
-- ============================================
-- This script inserts sample classes, students,
-- and attendance records into the database.
--
-- NOTE: Status values: 0 = Present, 1 = Late, 2 = Absent
-- ============================================

-- Clean existing data (if needed - uncomment to use)
-- DELETE FROM Attendances;
-- DELETE FROM Students;
-- DELETE FROM Classes;
-- ALTER TABLE Students AUTO_INCREMENT = 1;
-- ALTER TABLE Classes AUTO_INCREMENT = 1;
-- ALTER TABLE Attendances AUTO_INCREMENT = 1;

-- ============================================
-- INSERT CLASSES
-- ============================================

INSERT INTO Classes (Name, TeacherName) VALUES
('Grade 10 - Section A', 'Mr. John Smith'),
('Grade 10 - Section B', 'Ms. Sarah Johnson'),
('Grade 11 - Section A', 'Mr. Robert Brown'),
('Grade 11 - Section B', 'Ms. Emily Davis'),
('Grade 12 - Section A', 'Mr. Michael Wilson');

-- ============================================
-- INSERT STUDENTS
-- ============================================

-- Grade 10 - Section A
INSERT INTO Students (Name, Email, ClassId, CreatedDate) VALUES
('Alice Anderson', 'alice.anderson@school.edu', 1, NOW()),
('Bob Baker', 'bob.baker@school.edu', 1, NOW()),
('Charlie Chen', 'charlie.chen@school.edu', 1, NOW()),
('Diana Davis', 'diana.davis@school.edu', 1, NOW()),
('Ethan Evans', 'ethan.evans@school.edu', 1, NOW());

-- Grade 10 - Section B
INSERT INTO Students (Name, Email, ClassId, CreatedDate) VALUES
('Fiona Foster', 'fiona.foster@school.edu', 2, NOW()),
('George Garcia', 'george.garcia@school.edu', 2, NOW()),
('Hannah Harris', 'hannah.harris@school.edu', 2, NOW()),
('Isaac Ingram', 'isaac.ingram@school.edu', 2, NOW()),
('Julia Jackson', 'julia.jackson@school.edu', 2, NOW());

-- Grade 11 - Section A
INSERT INTO Students (Name, Email, ClassId, CreatedDate) VALUES
('Kevin King', 'kevin.king@school.edu', 3, NOW()),
('Liam Lewis', 'liam.lewis@school.edu', 3, NOW()),
('Mia Miller', 'mia.miller@school.edu', 3, NOW()),
('Noah Nelson', 'noah.nelson@school.edu', 3, NOW()),
('Olivia Owen', 'olivia.owen@school.edu', 3, NOW());

-- Grade 11 - Section B
INSERT INTO Students (Name, Email, ClassId, CreatedDate) VALUES
('Peter Parker', 'peter.parker@school.edu', 4, NOW()),
('Quinn Quinn', 'quinn.quinn@school.edu', 4, NOW()),
('Rachel Rodriguez', 'rachel.rodriguez@school.edu', 4, NOW()),
('Samuel Scott', 'samuel.scott@school.edu', 4, NOW()),
('Tina Taylor', 'tina.taylor@school.edu', 4, NOW());

-- Grade 12 - Section A
INSERT INTO Students (Name, Email, ClassId, CreatedDate) VALUES
('Uma Upadhyay', 'uma.upadhyay@school.edu', 5, NOW()),
('Victor Valencia', 'victor.valencia@school.edu', 5, NOW()),
('Wendy White', 'wendy.white@school.edu', 5, NOW()),
('Xavier Xavier', 'xavier.xavier@school.edu', 5, NOW()),
('Yasmin Young', 'yasmin.young@school.edu', 5, NOW());

-- ============================================
-- INSERT ATTENDANCE RECORDS (Sample data for today)
-- ============================================

-- Alice Anderson - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(1, CURDATE(), CONCAT(CURDATE(), ' 09:15:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Bob Baker - Late
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(2, CURDATE(), CONCAT(CURDATE(), ' 09:45:00'), CONCAT(CURDATE(), ' 17:15:00'), 1);

-- Charlie Chen - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(3, CURDATE(), CONCAT(CURDATE(), ' 09:05:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Diana Davis - Absent
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(4, CURDATE(), NULL, NULL, 2);

-- Ethan Evans - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(5, CURDATE(), CONCAT(CURDATE(), ' 09:20:00'), CONCAT(CURDATE(), ' 16:45:00'), 0);

-- Fiona Foster - Late
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(6, CURDATE(), CONCAT(CURDATE(), ' 09:50:00'), CONCAT(CURDATE(), ' 17:10:00'), 1);

-- George Garcia - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(7, CURDATE(), CONCAT(CURDATE(), ' 09:10:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Hannah Harris - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(8, CURDATE(), CONCAT(CURDATE(), ' 09:00:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Isaac Ingram - Late
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(9, CURDATE(), CONCAT(CURDATE(), ' 09:40:00'), CONCAT(CURDATE(), ' 17:05:00'), 1);

-- Julia Jackson - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(10, CURDATE(), CONCAT(CURDATE(), ' 09:25:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Kevin King - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(11, CURDATE(), CONCAT(CURDATE(), ' 09:12:00'), CONCAT(CURDATE(), ' 16:50:00'), 0);

-- Liam Lewis - Absent
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(12, CURDATE(), NULL, NULL, 2);

-- Mia Miller - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(13, CURDATE(), CONCAT(CURDATE(), ' 09:18:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Noah Nelson - Late
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(14, CURDATE(), CONCAT(CURDATE(), ' 09:35:00'), CONCAT(CURDATE(), ' 17:00:00'), 1);

-- Olivia Owen - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(15, CURDATE(), CONCAT(CURDATE(), ' 09:08:00'), CONCAT(CURDATE(), ' 16:55:00'), 0);

-- Peter Parker - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(16, CURDATE(), CONCAT(CURDATE(), ' 09:22:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Quinn Quinn - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(17, CURDATE(), CONCAT(CURDATE(), ' 09:10:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Rachel Rodriguez - Late
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(18, CURDATE(), CONCAT(CURDATE(), ' 09:55:00'), CONCAT(CURDATE(), ' 17:15:00'), 1);

-- Samuel Scott - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(19, CURDATE(), CONCAT(CURDATE(), ' 09:05:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Tina Taylor - Absent
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(20, CURDATE(), NULL, NULL, 2);

-- Uma Upadhyay - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(21, CURDATE(), CONCAT(CURDATE(), ' 09:15:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Victor Valencia - Late
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(22, CURDATE(), CONCAT(CURDATE(), ' 09:42:00'), CONCAT(CURDATE(), ' 17:10:00'), 1);

-- Wendy White - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(23, CURDATE(), CONCAT(CURDATE(), ' 09:20:00'), CONCAT(CURDATE(), ' 17:00:00'), 0);

-- Xavier Xavier - Present
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(24, CURDATE(), CONCAT(CURDATE(), ' 09:10:00'), CONCAT(CURDATE(), ' 16:50:00'), 0);

-- Yasmin Young - Late
INSERT INTO Attendances (StudentId, Date, CheckInTime, CheckOutTime, Status) VALUES
(25, CURDATE(), CONCAT(CURDATE(), ' 09:38:00'), CONCAT(CURDATE(), ' 17:00:00'), 1);

-- ============================================
-- VERIFICATION QUERIES
-- ============================================

-- Check all classes
SELECT 'Classes' AS Table_Name, COUNT(*) AS Record_Count FROM Classes;

-- Check all students
SELECT 'Students' AS Table_Name, COUNT(*) AS Record_Count FROM Students;

-- Check all attendance records
SELECT 'Attendances' AS Table_Name, COUNT(*) AS Record_Count FROM Attendances;

-- View sample data
SELECT 'Sample Students' AS Info;
SELECT Id, Name, Email, ClassId FROM Students LIMIT 5;

SELECT 'Sample Attendance' AS Info;
SELECT Id, StudentId, Date, Status FROM Attendances LIMIT 5;

-- Attendance Summary
SELECT 'Attendance Summary' AS Info;
SELECT 
    CASE Status
        WHEN 0 THEN 'Present'
        WHEN 1 THEN 'Late'
        WHEN 2 THEN 'Absent'
    END AS Status,
    COUNT(*) AS Count
FROM Attendances
GROUP BY Status;
