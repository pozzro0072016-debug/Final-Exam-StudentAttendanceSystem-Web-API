# Database Seeding Guide

## Overview

The Student Attendance System includes two methods for seeding sample data:
1. **C# Seeder Service** - Automatic seeding on application startup
2. **SQL Script** - Manual seeding via SQL

---

## Method 1: C# Seeder Service (Recommended)

### How It Works

The `DatabaseSeeder` service automatically seeds sample data when the application starts in **Development** environment.

### Features

✅ **Automatic Execution** - Runs on startup in development
✅ **Intelligent Skip** - Won't re-seed if data exists
✅ **Comprehensive Data** - 5 classes, 25 students, 200+ attendance records
✅ **Realistic Data** - Generates attendance for last 20 days
✅ **Status Logic** - Correctly calculates Present/Late/Absent status
✅ **Logging** - Tracks seeding progress

### What Gets Seeded

**Classes**: 5 classes across grades 10-12
```
- Grade 10 - Section A (Mr. John Smith)
- Grade 10 - Section B (Ms. Sarah Johnson)
- Grade 11 - Section A (Mr. Robert Brown)
- Grade 11 - Section B (Ms. Emily Davis)
- Grade 12 - Section A (Mr. Michael Wilson)
```

**Students**: 25 students (5 per class)
```
Grade 10 - Section A:
- Alice Anderson
- Bob Baker
- Charlie Chen
- Diana Davis
- Ethan Evans

Grade 10 - Section B:
- Fiona Foster
- George Garcia
- Hannah Harris
- Isaac Ingram
- Julia Jackson

[... and so on for other classes]
```

**Attendance**: 200+ records for last 20 days
```
- 85% attendance rate (realistic)
- 80% arrive on time, 20% arrive late
- Check-in times: 9 AM ± 0-60 minutes
- Check-out times: 5 PM ± 0-8 hours
- Automatic status determination
```

### Running the Seeder

The seeder runs **automatically** when you:

```bash
# 1. Run the application
dotnet run

# The application will:
# - Connect to database
# - Check if data exists
# - If empty: Seed classes, students, and attendance
# - If data exists: Skip seeding
# - Log progress to console
```

### Console Output Example

```
info: WebAttendanceAPI.Services.DatabaseSeeder[0]
      Starting database seed...
info: WebAttendanceAPI.Services.DatabaseSeeder[0]
      Seeded 5 classes
info: WebAttendanceAPI.Services.DatabaseSeeder[0]
      Seeded 25 students
info: WebAttendanceAPI.Services.DatabaseSeeder[0]
      Seeded 200 attendance records
info: WebAttendanceAPI.Services.DatabaseSeeder[0]
      Database seed completed successfully!
```

### Resetting and Re-seeding

To re-seed the database:

**Option 1: Delete database and recreate**
```bash
# 1. Drop and recreate database
dotnet ef database drop --force
dotnet ef database update

# 2. Run application (seeder will run automatically)
dotnet run
```

**Option 2: Clear data manually**
```sql
DELETE FROM Attendances;
DELETE FROM Students;
DELETE FROM Classes;
```

Then restart the application.

---

## Method 2: SQL Script Seeder

### When to Use

Use the SQL script when:
- You prefer manual control
- Working in production
- Need to preserve existing data
- Want to add additional data

### Using the SQL Script

### Step 1: Access MySQL

```bash
mysql -u root -p
```

Enter your MySQL password when prompted.

### Step 2: Select Database

```sql
USE att_db;
```

### Step 3: Run the Script

**Option A: Execute entire file**
```bash
mysql -u root -p att_db < Database_Seeder.sql
```

**Option B: Copy and paste into MySQL CLI**
- Open `Database_Seeder.sql`
- Copy the INSERT statements
- Paste into MySQL console

### Step 4: Verify

```sql
SELECT COUNT(*) AS Classes FROM Classes;
SELECT COUNT(*) AS Students FROM Students;
SELECT COUNT(*) AS Attendances FROM Attendances;
```

### Sample Query Results

```
Classes: 5
Students: 25
Attendances: 25 (for today)
```

---

## Sample Data Details

### Class Distribution

| Class | Teacher | Students |
|-------|---------|----------|
| Grade 10 - Section A | Mr. John Smith | 5 |
| Grade 10 - Section B | Ms. Sarah Johnson | 5 |
| Grade 11 - Section A | Mr. Robert Brown | 5 |
| Grade 11 - Section B | Ms. Emily Davis | 5 |
| Grade 12 - Section A | Mr. Michael Wilson | 5 |

### Attendance Statistics

**Daily Attendance Rate**: 85%
- 21-22 students present per day
- 3-4 students absent per day

**On-time vs Late**: 80% / 20%
- ~17 students on time
- ~4-5 students late

**Status Distribution**:
```
Present: ~68% (17 per day)
Late:    ~12% (3-4 per day)
Absent:  ~20% (5 per day)
```

### Time Records

**Check-in Times**:
- On-time: 9:00 AM - 9:30 AM
- Late: 9:31 AM - 10:00 AM

**Check-out Times**:
- Typically 5:00 PM - 5:45 PM
- Range: 1:00 PM - 11:00 PM (realistic variation)

---

## Advanced: Customizing the Seeder

### Adding More Classes

Edit `DatabaseSeeder.cs`:

```csharp
private List<Class> SeedClasses()
{
    return new List<Class>
    {
        // ... existing classes ...
        new Class
        {
            Name = "Grade 12 - Section B",
            TeacherName = "Ms. New Teacher"
        }
    };
}
```

### Changing Attendance Parameters

Edit `SeedAttendances()` method:

```csharp
// Change attendance rate (0-100)
if (random.Next(100) < 85)  // Currently 85%
{
    // Change this number to adjust attendance rate
}

// Change on-time percentage
if (random.Next(100) < 80)  // Currently 80%
{
    // Change this number to adjust on-time rate
}

// Change late threshold
if (timeDifference.TotalMinutes > 30)  // 30 minute threshold
{
    // Change this value to adjust late threshold
}
```

### Changing Date Range

Edit the loop in `SeedAttendances()`:

```csharp
// Currently generates last 20 days
for (int dayOffset = 20; dayOffset >= 0; dayOffset--)
{
    // Change 20 to your desired number of days
}
```

---

## Verification Queries

### Check Seeded Data

```sql
-- Total records
SELECT 
    (SELECT COUNT(*) FROM Classes) AS Classes,
    (SELECT COUNT(*) FROM Students) AS Students,
    (SELECT COUNT(*) FROM Attendances) AS Attendances;

-- Students per class
SELECT c.Name, COUNT(s.Id) AS StudentCount
FROM Classes c
LEFT JOIN Students s ON c.Id = s.ClassId
GROUP BY c.Id, c.Name;

-- Attendance summary
SELECT 
    CASE Status
        WHEN 0 THEN 'Present'
        WHEN 1 THEN 'Late'
        WHEN 2 THEN 'Absent'
    END AS Status,
    COUNT(*) AS Count,
    ROUND(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM Attendances), 1) AS Percentage
FROM Attendances
GROUP BY Status;

-- Today's attendance
SELECT 
    s.Name,
    a.Date,
    a.CheckInTime,
    a.CheckOutTime,
    CASE a.Status
        WHEN 0 THEN 'Present'
        WHEN 1 THEN 'Late'
        WHEN 2 THEN 'Absent'
    END AS Status
FROM Attendances a
JOIN Students s ON a.StudentId = s.Id
WHERE DATE(a.Date) = CURDATE()
ORDER BY s.Name;

-- Student attendance history
SELECT 
    Date,
    CheckInTime,
    CheckOutTime,
    CASE Status
        WHEN 0 THEN 'Present'
        WHEN 1 THEN 'Late'
        WHEN 2 THEN 'Absent'
    END AS Status
FROM Attendances
WHERE StudentId = 1  -- Replace with actual student ID
ORDER BY Date DESC;
```

---

## Testing the API with Seeded Data

### Using Swagger UI

1. Start the application: `dotnet run`
2. Open: https://localhost:5001/swagger
3. Try these endpoints:

**GET All Students**
```
GET /api/students
```

**GET Student Attendance History**
```
GET /api/attendance/student/1
```

**GET All Classes**
```
GET /api/classes
```

### Using cURL

```bash
# List all students
curl https://localhost:5001/api/students -k

# Get attendance history for student 1
curl https://localhost:5001/api/attendance/student/1 -k

# List all classes
curl https://localhost:5001/api/classes -k
```

---

## Troubleshooting

### Seeder Not Running

**Problem**: Seeded data not visible after `dotnet run`

**Solutions**:
1. Check if running in Development mode
   ```bash
   ASPNETCORE_ENVIRONMENT=Development dotnet run
   ```

2. Check database connection in `appsettings.json`

3. Check console for error messages

4. Manually run: `dotnet ef database update`

### Duplicate Key Errors (SQL Script)

**Problem**: "Duplicate entry" error when running SQL script

**Solution**: Clear existing data first
```sql
DELETE FROM Attendances;
DELETE FROM Students;
DELETE FROM Classes;
```

### Database Not Found

**Problem**: "Unknown database" error

**Solution**: Create database first
```sql
CREATE DATABASE att_db;
```

---

## Best Practices

### Development

✅ Use C# Seeder for automatic development setup
✅ Automatic skipping prevents duplicate data
✅ Logging helps track seeding progress
✅ Works with migrations automatically

### Production

✅ Use SQL script for manual, controlled seeding
✅ Always backup database before seeding
✅ Review sample data before applying
✅ Verify data integrity after seeding

### Data Management

✅ Seed only once during initial setup
✅ Use separate scripts for different environments
✅ Keep backup of original data
✅ Test with seeded data before deployment

---

## Summary

### Quick Start
1. Run: `dotnet run`
2. Seeder runs automatically
3. Verify via Swagger UI at `/swagger`

### Manual Option
1. Run SQL script: `Database_Seeder.sql`
2. Verify with SQL queries
3. Access via API

### Testing
- Use Swagger UI at `https://localhost:5001/swagger`
- Try endpoints with seeded data
- Verify status calculations
- Check attendance records

Both methods provide realistic sample data for testing and development!
