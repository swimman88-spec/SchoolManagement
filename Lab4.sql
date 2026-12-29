-- Lab 4 - SchoolManagement

USE master;
GO

-- Create the database only if it does not exist
IF DB_ID(N'SchoolDB_Lab4') IS NULL
    CREATE DATABASE SchoolDB_Lab4;
GO

USE SchoolDB_Lab4;
GO

-- ==========================================
-- School tables
-- ==========================================

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Check the database before creating the tables
IF DB_NAME() <> N'SchoolDB_Lab4'
    THROW 50001, 'Open SchoolDB_Lab4 before continuing.', 1;

-- Only create the tables and add sample data in an empty database
IF NOT EXISTS
(
    SELECT 1
    FROM sys.tables
    WHERE is_ms_shipped = 0
      AND name <> N'sysdiagrams'
)
BEGIN
    BEGIN TRANSACTION;

    -- Staff positions
    CREATE TABLE dbo.Positions
    (
        PositionId INT IDENTITY PRIMARY KEY,
        PositionName NVARCHAR(50) NOT NULL UNIQUE
    );

    -- School departments
    CREATE TABLE dbo.Departments
    (
        DepartmentId INT IDENTITY PRIMARY KEY,
        DepartmentName NVARCHAR(60) NOT NULL UNIQUE
    );

    -- Employees, their positions and departments
    CREATE TABLE dbo.Staff
    (
        StaffId INT IDENTITY PRIMARY KEY,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        PositionId INT NOT NULL REFERENCES dbo.Positions(PositionId),
        DepartmentId INT NOT NULL REFERENCES dbo.Departments(DepartmentId),
        HireDate DATE NOT NULL CHECK (HireDate <= CAST(GETDATE() AS DATE)),
        MonthlySalary DECIMAL(10,2) NOT NULL CHECK (MonthlySalary > 0)
    );

    -- Each class has a responsible teacher
    CREATE TABLE dbo.Classes
    (
        ClassId INT IDENTITY PRIMARY KEY,
        ClassName NVARCHAR(50) NOT NULL UNIQUE,
        TeacherId INT NOT NULL REFERENCES dbo.Staff(StaffId)
    );

    -- Each student belongs to a class
    CREATE TABLE dbo.Students
    (
        StudentId INT IDENTITY PRIMARY KEY,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        PersonalNumber NVARCHAR(13) NOT NULL UNIQUE,
        ClassId INT NOT NULL REFERENCES dbo.Classes(ClassId)
    );

    -- IsActive shows whether the school still offers the course
    CREATE TABLE dbo.Courses
    (
        CourseId INT IDENTITY PRIMARY KEY,
        CourseName NVARCHAR(100) NOT NULL UNIQUE,
        IsActive BIT NOT NULL
    );

    -- A student can register for each course once
    -- IsCompleted shows whether the student has finished the course
    CREATE TABLE dbo.CourseRegistrations
    (
        RegistrationId INT IDENTITY PRIMARY KEY,
        StudentId INT NOT NULL REFERENCES dbo.Students(StudentId),
        CourseId INT NOT NULL REFERENCES dbo.Courses(CourseId),
        IsCompleted BIT NOT NULL DEFAULT 0,
        UNIQUE (StudentId, CourseId)
    );

    -- Store each grade letter and its points in one place
    CREATE TABLE dbo.GradeTypes
    (
        GradeTypeId INT IDENTITY PRIMARY KEY,
        GradeLetter CHAR(1) NOT NULL UNIQUE,
        GradeValue DECIMAL(4,1) NOT NULL
    );

    -- Each registration can have one final grade
    CREATE TABLE dbo.Grades
    (
        GradeId INT IDENTITY PRIMARY KEY,
        RegistrationId INT NOT NULL UNIQUE
            REFERENCES dbo.CourseRegistrations(RegistrationId),
        TeacherId INT NOT NULL REFERENCES dbo.Staff(StaffId),
        GradeTypeId INT NOT NULL REFERENCES dbo.GradeTypes(GradeTypeId),
        GradeDate DATE NOT NULL
    );

    -- ==========================================
    -- Sample data
    -- ==========================================

    -- Add staff positions
    INSERT INTO dbo.Positions (PositionName)
    VALUES
        (N'Lärare'),
        (N'Administratör'),
        (N'Rektor'),
        (N'Vaktmästare'),
        (N'Skolsköterska'),
        (N'Skolkurator'),
        (N'Bibliotekarie'),
        (N'Studie- och yrkesvägledare');

    -- Add school departments
    INSERT INTO dbo.Departments (DepartmentName)
    VALUES
        (N'Teknik och matematik'),
        (N'Språk och samhälle'),
        (N'Naturvetenskap'),
        (N'Administration'),
        (N'Elevstöd');

    -- Add grades from A to F and their values
    INSERT INTO dbo.GradeTypes (GradeLetter, GradeValue)
    VALUES
        ('A', 20.0),
        ('B', 17.5),
        ('C', 15.0),
        ('D', 12.5),
        ('E', 10.0),
        ('F', 0.0);

    -- Keep the grades from Historia even though the course is inactive
    INSERT INTO dbo.Courses (CourseName, IsActive)
    VALUES
        (N'Matematik', 1),
        (N'Svenska', 1),
        (N'Engelska', 1),
        (N'Programmering', 1),
        (N'Historia', 0),
        (N'Fysik', 1),
        (N'Kemi', 1),
        (N'Biologi', 1),
        (N'Webbutveckling', 1),
        (N'Databasteknik', 1);

    -- Find the position and department IDs by name
    -- Nora Vik has not given any grades yet
    INSERT INTO dbo.Staff
    (
        FirstName,
        LastName,
        PositionId,
        DepartmentId,
        HireDate,
        MonthlySalary
    )
    SELECT
        v.FirstName,
        v.LastName,
        p.PositionId,
        d.DepartmentId,
        v.HireDate,
        v.Salary
    FROM (VALUES
        (N'Erik',     N'Andersson', N'Lärare',                     N'Teknik och matematik', '20160815', 42700),
        (N'Anna',     N'Svensson',  N'Lärare',                     N'Språk och samhälle',   '20190110', 39800),
        (N'Johan',    N'Karlsson',  N'Administratör',              N'Administration',       '20200316', 33200),
        (N'Maria',    N'Lindberg',  N'Rektor',                     N'Administration',       '20150701', 58100),
        (N'Peter',    N'Johansson', N'Lärare',                     N'Språk och samhälle',   '20180820', 41000),
        (N'Oscar',    N'Bergström', N'Lärare',                     N'Teknik och matematik', '20210809', 39000),
        (N'Elin',     N'Johansson', N'Lärare',                     N'Naturvetenskap',       '20170109', 42500),
        (N'Daniel',   N'Nilsson',   N'Lärare',                     N'Teknik och matematik', '20220110', 38200),
        (N'Sara',     N'Ekström',   N'Lärare',                     N'Språk och samhälle',   '20190815', 40300),
        (N'Mikael',   N'Lundberg',  N'Lärare',                     N'Naturvetenskap',       '20141231', 44900),
        (N'Linda',    N'Persson',   N'Administratör',              N'Administration',       '20230601', 32000),
        (N'Andreas',  N'Holm',      N'Vaktmästare',                N'Administration',       '20160912', 31100),
        (N'Emma',     N'Sjöberg',   N'Skolkurator',                N'Elevstöd',             '20200817', 37200),
        (N'Filip',    N'Berg',      N'Bibliotekarie',              N'Elevstöd',             '20180903', 35800),
        (N'Caroline', N'Wallin',    N'Studie- och yrkesvägledare', N'Elevstöd',             '20210412', 36700),
        (N'Nora',     N'Vik',       N'Lärare',                     N'Teknik och matematik', '20250811', 36100)
    ) AS v(FirstName, LastName, PositionName, DepartmentName, HireDate, Salary)

    INNER JOIN dbo.Positions p
        ON p.PositionName = v.PositionName

    INNER JOIN dbo.Departments d
        ON d.DepartmentName = v.DepartmentName;

    -- Assign a teacher to each class
    INSERT INTO dbo.Classes (ClassName, TeacherId)
    SELECT c.ClassName, t.StaffId
    FROM (VALUES
        (N'TE24A', N'Erik', N'Andersson'),
        (N'TE24B', N'Anna', N'Svensson'),
        (N'TE25A', N'Peter', N'Johansson'),
        (N'TE25B', N'Erik', N'Andersson'),
        (N'TE26A', N'Oscar', N'Bergström'),
        (N'TE26B', N'Elin', N'Johansson'),
        (N'TE26C', N'Daniel', N'Nilsson')
    ) AS c(ClassName, FirstName, LastName)

    INNER JOIN dbo.Staff t
        ON c.FirstName = t.FirstName
        AND c.LastName = t.LastName

    INNER JOIN dbo.Positions p
        ON t.PositionId = p.PositionId

    WHERE p.PositionName = N'Lärare';

    -- Find each student's class by its name
    INSERT INTO dbo.Students (FirstName, LastName, PersonalNumber, ClassId)
    SELECT s.FirstName, s.LastName, s.PersonalNumber, c.ClassId
    FROM (VALUES
        (N'Emma', N'Nilsson', N'20080512-0000', N'TE24A'),
        (N'Lucas', N'Andersson', N'20080921-0000', N'TE24A'),
        (N'Oliver', N'Karlsson', N'20080315-0000', N'TE24B'),
        (N'Sofia', N'Larsson', N'20090618-0000', N'TE25A'),
        (N'Alice', N'Svensson', N'20091124-0000', N'TE25B'),
        (N'William', N'Berg', N'20070111-0017', N'TE24A'),
        (N'Elsa', N'Lindgren', N'20070212-0023', N'TE24A'),
        (N'Hugo', N'Eriksson', N'20070313-0039', N'TE24A'),
        (N'Alma', N'Nyström', N'20070414-0045', N'TE24B'),
        (N'Noah', N'Gustafsson', N'20070515-0050', N'TE24B'),
        (N'Julia', N'Sandberg', N'20070616-0066', N'TE24B'),
        (N'Liam', N'Holm', N'20080111-0016', N'TE25A'),
        (N'Maja', N'Björk', N'20080212-0022', N'TE25A'),
        (N'Leo', N'Lindström', N'20080313-0038', N'TE25A'),
        (N'Olivia', N'Sjöberg', N'20080414-0044', N'TE25B'),
        (N'Adam', N'Forsberg', N'20080515-0059', N'TE25B'),
        (N'Agnes', N'Dahl', N'20080616-0065', N'TE25B'),
        (N'Elias', N'Ek', N'20090111-0015', N'TE26A'),
        (N'Freja', N'Hansson', N'20090212-0021', N'TE26A'),
        (N'Isak', N'Berglund', N'20090313-0037', N'TE26A'),
        (N'Linnea', N'Norberg', N'20090414-0043', N'TE26B'),
        (N'Axel', N'Ström', N'20090515-0058', N'TE26B'),
        (N'Wilma', N'Lund', N'20090616-0064', N'TE26B'),
        (N'Oscar', N'Öberg', N'20090717-0070', N'TE26C'),
        (N'Stella', N'Åberg', N'20090818-0086', N'TE26C')
    ) AS s(FirstName, LastName, PersonalNumber, ClassName)

    INNER JOIN dbo.Classes c
        ON s.ClassName = c.ClassName;

    -- ==========================================
    -- Course registrations and grades
    -- ==========================================

    -- Store the sample grades from Lab 3 temporarily
    DECLARE @Lab3Grades TABLE
    (
        StudentId INT,
        CourseId INT,
        TeacherId INT,
        GradeTypeId INT,
        GradeDate DATE
    );

    -- Find the student, course, teacher and grade type IDs
    -- DaysAgo = 5 means the teacher gave the grade five days ago
    INSERT INTO @Lab3Grades (StudentId, CourseId, TeacherId, GradeTypeId, GradeDate)
    SELECT
        s.StudentId,
        c.CourseId,
        t.StaffId,
        gt.GradeTypeId,
        DATEADD(DAY, -v.DaysAgo, GETDATE())
    FROM (VALUES
        -- The first five grades from Lab 2
        (N'20080512-0000',  N'Matematik',        N'Erik',    N'Andersson',   'A',  5),
        (N'20080921-0000',  N'Svenska',          N'Anna',    N'Svensson',    'B', 10),
        (N'20080315-0000',  N'Engelska',         N'Peter',   N'Johansson',   'C', 20),
        (N'20090618-0000',  N'Programmering',    N'Erik',    N'Andersson',   'D', 60),
        (N'20091124-0000',  N'Historia',         N'Anna',    N'Svensson',    'E', 90),

        -- Two more grades per student
        (N'20080512-0000',  N'Programmering',    N'Daniel',  N'Nilsson',     'C',  4),
        (N'20080512-0000',  N'Kemi',             N'Sara',    N'Ekström',     'D',  5),
        (N'20080921-0000',  N'Historia',         N'Sara',    N'Ekström',     'D',  7),
        (N'20080921-0000',  N'Biologi',          N'Mikael',  N'Lundberg',    'E',  8),
        (N'20080315-0000',  N'Fysik',            N'Mikael',  N'Lundberg',    'E', 10),
        (N'20080315-0000',  N'Webbutveckling',   N'Oscar',   N'Bergström',   'F', 11),
        (N'20090618-0000',  N'Kemi',             N'Oscar',   N'Bergström',   'F', 13),
        (N'20090618-0000',  N'Databasteknik',    N'Elin',    N'Johansson',   'A', 14),
        (N'20091124-0000',  N'Biologi',          N'Elin',    N'Johansson',   'A', 16),
        (N'20091124-0000',  N'Matematik',        N'Daniel',  N'Nilsson',     'B', 17),
        (N'20070111-0017',  N'Webbutveckling',   N'Daniel',  N'Nilsson',     'B', 19),
        (N'20070111-0017',  N'Svenska',          N'Sara',    N'Ekström',     'C', 20),
        (N'20070212-0023',  N'Databasteknik',    N'Sara',    N'Ekström',     'C', 22),
        (N'20070212-0023',  N'Engelska',         N'Mikael',  N'Lundberg',    'D', 23),
        (N'20070313-0039',  N'Matematik',        N'Mikael',  N'Lundberg',    'D', 25),
        (N'20070313-0039',  N'Programmering',    N'Oscar',   N'Bergström',   'E', 26),
        (N'20070414-0045',  N'Svenska',          N'Oscar',   N'Bergström',   'E', 28),
        (N'20070414-0045',  N'Historia',         N'Elin',    N'Johansson',   'F', 29),
        (N'20070515-0050',  N'Engelska',         N'Elin',    N'Johansson',   'F', 31),
        (N'20070515-0050',  N'Fysik',            N'Daniel',  N'Nilsson',     'A', 32),
        (N'20070616-0066',  N'Programmering',    N'Daniel',  N'Nilsson',     'A', 34),
        (N'20070616-0066',  N'Kemi',             N'Sara',    N'Ekström',     'B', 35),
        (N'20080111-0016',  N'Historia',         N'Sara',    N'Ekström',     'B', 37),
        (N'20080111-0016',  N'Biologi',          N'Mikael',  N'Lundberg',    'C', 38),
        (N'20080212-0022',  N'Fysik',            N'Mikael',  N'Lundberg',    'C', 40),
        (N'20080212-0022',  N'Webbutveckling',   N'Oscar',   N'Bergström',   'D', 41),
        (N'20080313-0038',  N'Kemi',             N'Oscar',   N'Bergström',   'D', 43),
        (N'20080313-0038',  N'Databasteknik',    N'Elin',    N'Johansson',   'E', 44),
        (N'20080414-0044',  N'Biologi',          N'Elin',    N'Johansson',   'E', 46),
        (N'20080414-0044',  N'Matematik',        N'Daniel',  N'Nilsson',     'F', 47),
        (N'20080515-0059',  N'Webbutveckling',   N'Daniel',  N'Nilsson',     'F', 49),
        (N'20080515-0059',  N'Svenska',          N'Sara',    N'Ekström',     'A', 50),
        (N'20080616-0065',  N'Databasteknik',    N'Sara',    N'Ekström',     'A', 52),
        (N'20080616-0065',  N'Engelska',         N'Mikael',  N'Lundberg',    'B', 53),
        (N'20090111-0015',  N'Matematik',        N'Mikael',  N'Lundberg',    'B', 55),
        (N'20090111-0015',  N'Programmering',    N'Oscar',   N'Bergström',   'C', 56),
        (N'20090212-0021',  N'Svenska',          N'Oscar',   N'Bergström',   'C', 58),
        (N'20090212-0021',  N'Historia',         N'Elin',    N'Johansson',   'D', 59),
        (N'20090313-0037',  N'Engelska',         N'Elin',    N'Johansson',   'D',  1),
        (N'20090313-0037',  N'Fysik',            N'Daniel',  N'Nilsson',     'E',  2),
        (N'20090414-0043',  N'Programmering',    N'Daniel',  N'Nilsson',     'E',  4),
        (N'20090414-0043',  N'Kemi',             N'Sara',    N'Ekström',     'F',  5),
        (N'20090515-0058',  N'Historia',         N'Sara',    N'Ekström',     'F',  7),
        (N'20090515-0058',  N'Biologi',          N'Mikael',  N'Lundberg',    'A',  8),
        (N'20090616-0064',  N'Fysik',            N'Mikael',  N'Lundberg',    'A', 10),
        (N'20090616-0064',  N'Webbutveckling',   N'Oscar',   N'Bergström',   'B', 11),
        (N'20090717-0070',  N'Kemi',             N'Oscar',   N'Bergström',   'B', 13),
        (N'20090717-0070',  N'Databasteknik',    N'Elin',    N'Johansson',   'C', 14),
        (N'20090818-0086',  N'Biologi',          N'Elin',    N'Johansson',   'C', 16),
        (N'20090818-0086',  N'Matematik',        N'Daniel',  N'Nilsson',     'D', 17)
    ) AS v(PersonalNumber, CourseName, FirstName, LastName, GradeLetter, DaysAgo)

    INNER JOIN dbo.Students s
        ON v.PersonalNumber = s.PersonalNumber

    INNER JOIN dbo.Courses c
        ON v.CourseName = c.CourseName

    INNER JOIN dbo.Staff t
        ON v.FirstName = t.FirstName
        AND v.LastName = t.LastName

    INNER JOIN dbo.Positions p
        ON t.PositionId = p.PositionId

    INNER JOIN dbo.GradeTypes gt
        ON v.GradeLetter = gt.GradeLetter

    WHERE p.PositionName = N'Lärare';

    -- Create a completed registration for each grade from Lab 3
    INSERT INTO dbo.CourseRegistrations (StudentId, CourseId, IsCompleted)
    SELECT StudentId, CourseId, 1
    FROM @Lab3Grades;

    -- Connect each grade to the correct registration
    INSERT INTO dbo.Grades (RegistrationId, TeacherId, GradeTypeId, GradeDate)
    SELECT
        r.RegistrationId,
        g.TeacherId,
        g.GradeTypeId,
        g.GradeDate
    FROM @Lab3Grades g

    INNER JOIN dbo.CourseRegistrations r
        ON r.StudentId = g.StudentId
        AND r.CourseId = g.CourseId;

    -- Register five students on courses they have not finished yet
    INSERT INTO dbo.CourseRegistrations (StudentId, CourseId, IsCompleted)
    SELECT s.StudentId, c.CourseId, 0
    FROM (VALUES
        (N'20080512-0000', N'Databasteknik'),
        (N'20080921-0000', N'Programmering'),
        (N'20080315-0000', N'Matematik'),
        (N'20090618-0000', N'Webbutveckling'),
        (N'20091124-0000', N'Engelska')
    ) AS v(PersonalNumber, CourseName)

    INNER JOIN dbo.Students s
        ON s.PersonalNumber = v.PersonalNumber

    INNER JOIN dbo.Courses c
        ON c.CourseName = v.CourseName;

    -- ==========================================
    -- Recent grades
    -- ==========================================

    -- Create a view that displays grades from the last month
    -- EXEC runs CREATE VIEW in a separate batch
    EXEC(N'CREATE VIEW dbo.RecentGrades AS

        SELECT
            g.GradeId,
            s.FirstName,
            s.LastName,
            cl.ClassName,
            c.CourseName,
            gt.GradeLetter,
            gt.GradeValue,
            g.GradeDate,
            CONCAT(t.FirstName, N'' '', t.LastName) AS Teacher

        FROM dbo.Grades g

        INNER JOIN dbo.CourseRegistrations r
            ON g.RegistrationId = r.RegistrationId

        INNER JOIN dbo.Students s
            ON s.StudentId = r.StudentId

        INNER JOIN dbo.Classes cl
            ON cl.ClassId = s.ClassId

        INNER JOIN dbo.Courses c
            ON c.CourseId = r.CourseId

        INNER JOIN dbo.GradeTypes gt
            ON gt.GradeTypeId = g.GradeTypeId

        INNER JOIN dbo.Staff t
            ON t.StaffId = g.TeacherId

        WHERE g.GradeDate BETWEEN
            DATEADD(MONTH, -1, CAST(GETDATE() AS DATE))
            AND CAST(GETDATE() AS DATE)');

    COMMIT TRANSACTION;
END;
GO

-- ==========================================
-- Lab 4 | Required SQL queries
-- ==========================================

USE SchoolDB_Lab4;
GO

-- 1. Display all employees, their positions, departments
-- and the number of full years they have worked at the school

DECLARE @Today DATE = CAST(GETDATE() AS DATE);

SELECT
    CONCAT(s.FirstName, ' ', s.LastName) AS Namn,
    p.PositionName AS Befattning,
    d.DepartmentName AS Avdelning,

    -- Subtract one year if the work anniversary is later this year
    DATEDIFF(YEAR, s.HireDate, @Today) -
        CASE
            WHEN DATEADD(YEAR, DATEDIFF(YEAR, s.HireDate, @Today), s.HireDate) > @Today
                THEN 1
            ELSE 0
        END AS [Hela anställningsår]

FROM dbo.Staff s

INNER JOIN dbo.Positions p
    ON p.PositionId = s.PositionId

INNER JOIN dbo.Departments d
    ON d.DepartmentId = s.DepartmentId

ORDER BY s.LastName, s.FirstName, s.StaffId;
GO

-- 2. Display students who are taking a course
-- and have not received a grade in that course yet

SELECT
    CONCAT(s.FirstName, ' ', s.LastName) AS Student,
    cl.ClassName AS Klass,
    c.CourseName AS Kurs

FROM dbo.CourseRegistrations r

INNER JOIN dbo.Students s
    ON s.StudentId = r.StudentId

INNER JOIN dbo.Classes cl
    ON cl.ClassId = s.ClassId

INNER JOIN dbo.Courses c
    ON c.CourseId = r.CourseId

LEFT JOIN dbo.Grades g
    ON g.RegistrationId = r.RegistrationId

WHERE c.IsActive = 1
    AND r.IsCompleted = 0
    AND g.GradeId IS NULL

ORDER BY cl.ClassName, s.LastName, s.FirstName, c.CourseName;
GO

-- 3. Display the total monthly salary, average salary
-- and number of employees in each department

SELECT
    d.DepartmentName AS Avdelning,
    COALESCE(SUM(s.MonthlySalary), 0) AS [Total månadslön],
    CAST(AVG(s.MonthlySalary) AS DECIMAL(10,2)) AS [Medellön],
    COUNT(s.StaffId) AS [Antal anställda]

FROM dbo.Departments d

LEFT JOIN dbo.Staff s
    ON s.DepartmentId = d.DepartmentId

GROUP BY
    d.DepartmentId,
    d.DepartmentName

ORDER BY d.DepartmentName;
GO

-- 4. Display all teachers and the number of grades each teacher has given
-- Count GradeId so teachers without grades get zero

SELECT
    CONCAT(t.FirstName, ' ', t.LastName) AS [Lärare],
    COUNT(g.GradeId) AS [Antal satta betyg]

FROM dbo.Staff t

INNER JOIN dbo.Positions p
    ON p.PositionId = t.PositionId

LEFT JOIN dbo.Grades g
    ON g.TeacherId = t.StaffId

WHERE p.PositionName = N'Lärare'

GROUP BY
    t.StaffId,
    t.FirstName,
    t.LastName

ORDER BY t.LastName, t.FirstName, t.StaffId;
GO