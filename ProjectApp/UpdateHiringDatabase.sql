USE [DatabaseApplicationPersonal];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRY
    IF DB_NAME() <> N'DatabaseApplicationPersonal'
        THROW 51003, N'Откройте запрос в базе DatabaseApplicationPersonal.', 1;

    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleID = 3 AND RoleName IN (N'Кандидат', N'Пользователь'))
        THROW 51000, N'Роль с RoleID = 3 не найдена или имеет другое имя. Проверьте dbo.Roles.', 1;

    UPDATE dbo.Roles
    SET RoleName = N'Пользователь'
    WHERE RoleID = 3 AND RoleName = N'Кандидат';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = N'UX_Users_Login')
        CREATE UNIQUE INDEX UX_Users_Login ON dbo.Users (Login);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = N'UX_Users_Email')
        CREATE UNIQUE INDEX UX_Users_Email ON dbo.Users (Email);

    -- Вход по одному полю должен однозначно определять аккаунт.
    IF EXISTS (
        SELECT 1 FROM dbo.Users AS u
        JOIN dbo.Users AS other ON other.Email = u.Login AND other.UserID <> u.UserID
    )
        THROW 51001, N'Найден логин, совпадающий с почтой другого аккаунта.', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Candidates') AND name = N'UX_Candidates_UserID')
        CREATE UNIQUE INDEX UX_Candidates_UserID ON dbo.Candidates (UserID);

    IF OBJECT_ID(N'dbo.FK_Candidates_Users', N'F') IS NULL
        ALTER TABLE dbo.Candidates WITH CHECK ADD CONSTRAINT FK_Candidates_Users
            FOREIGN KEY (UserID) REFERENCES dbo.Users (UserID);

    IF OBJECT_ID(N'dbo.FK_Users_Roles1', N'F') IS NULL
        ALTER TABLE dbo.Users WITH CHECK ADD CONSTRAINT FK_Users_Roles1
            FOREIGN KEY (RoleID) REFERENCES dbo.Roles (RoleID);

    -- Поля остаются допускающими NULL для старых заявок и незаполненных профилей.
    IF COL_LENGTH(N'dbo.Candidates', N'MiddleName') IS NULL
        ALTER TABLE dbo.Candidates ADD MiddleName nvarchar(50) NULL;
    IF COL_LENGTH(N'dbo.Candidates', N'City') IS NULL
        ALTER TABLE dbo.Candidates ADD City nvarchar(100) NULL;
    IF COL_LENGTH(N'dbo.Candidates', N'PostalCode') IS NULL
        ALTER TABLE dbo.Candidates ADD PostalCode nvarchar(12) NULL;

    IF EXISTS (
        SELECT 1 FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.Candidates') AND name = N'LastName' AND is_nullable = 0
    )
        ALTER TABLE dbo.Candidates ALTER COLUMN LastName nvarchar(50) NULL;

    IF COL_LENGTH(N'dbo.Applications', N'FirstName') IS NULL
        ALTER TABLE dbo.Applications ADD FirstName nvarchar(50) NULL;
    IF COL_LENGTH(N'dbo.Applications', N'LastName') IS NULL
        ALTER TABLE dbo.Applications ADD LastName nvarchar(50) NULL;
    IF COL_LENGTH(N'dbo.Applications', N'MiddleName') IS NULL
        ALTER TABLE dbo.Applications ADD MiddleName nvarchar(50) NULL;
    IF COL_LENGTH(N'dbo.Applications', N'Phone') IS NULL
        ALTER TABLE dbo.Applications ADD Phone nvarchar(20) NULL;
    IF COL_LENGTH(N'dbo.Applications', N'City') IS NULL
        ALTER TABLE dbo.Applications ADD City nvarchar(100) NULL;
    IF COL_LENGTH(N'dbo.Applications', N'PostalCode') IS NULL
        ALTER TABLE dbo.Applications ADD PostalCode nvarchar(12) NULL;
    IF COL_LENGTH(N'dbo.Applications', N'Experience') IS NULL
        ALTER TABLE dbo.Applications ADD Experience int NULL;
    IF COL_LENGTH(N'dbo.Applications', N'SchedulingDeadlineUtc') IS NULL
        ALTER TABLE dbo.Applications ADD SchedulingDeadlineUtc datetime2(0) NULL;

    -- Сохраняем историю. Индекс ограничивает только незавершённые заявки.
    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Applications') AND name = N'UX_Applications_ActiveCandidate'
    )
        CREATE UNIQUE INDEX UX_Applications_ActiveCandidate ON dbo.Applications (CandidateID)
        WHERE Status IN (N'На рассмотрении', N'Ожидает записи', N'Собеседование', N'Ответы отправлены');

    IF OBJECT_ID(N'dbo.InterviewSlots', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.InterviewSlots
        (
            SlotID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_InterviewSlots PRIMARY KEY,
            InterviewID int NOT NULL,
            StartsAtUtc datetime2(0) NOT NULL,
            CONSTRAINT FK_InterviewSlots_Interviews FOREIGN KEY (InterviewID)
                REFERENCES dbo.Interviews (InterviewID),
            CONSTRAINT UQ_InterviewSlots_Interview_Start UNIQUE (InterviewID, StartsAtUtc),
            CONSTRAINT UQ_InterviewSlots_Interview_Slot UNIQUE (InterviewID, SlotID)
        );
    END;

    IF COL_LENGTH(N'dbo.Interviews', N'SelectedSlotID') IS NULL
        ALTER TABLE dbo.Interviews ADD SelectedSlotID int NULL;

    IF OBJECT_ID(N'dbo.FK_Interviews_SelectedSlot', N'F') IS NULL
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.Interviews WITH CHECK
            ADD CONSTRAINT FK_Interviews_SelectedSlot FOREIGN KEY (InterviewID, SelectedSlotID)
                REFERENCES dbo.InterviewSlots (InterviewID, SlotID);';

    IF OBJECT_ID(N'dbo.InterviewQuestions', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.InterviewQuestions
        (
            QuestionID int IDENTITY(1,1) NOT NULL CONSTRAINT PK_InterviewQuestions PRIMARY KEY,
            InterviewID int NOT NULL,
            CreatedByUserID int NOT NULL,
            DisplayOrder int NOT NULL,
            QuestionText nvarchar(1000) NOT NULL,
            CONSTRAINT FK_InterviewQuestions_Interviews FOREIGN KEY (InterviewID)
                REFERENCES dbo.Interviews (InterviewID),
            CONSTRAINT FK_InterviewQuestions_Users FOREIGN KEY (CreatedByUserID)
                REFERENCES dbo.Users (UserID),
            CONSTRAINT UQ_InterviewQuestions_Interview_Order UNIQUE (InterviewID, DisplayOrder),
            CONSTRAINT CK_InterviewQuestions_Order CHECK (DisplayOrder > 0),
            CONSTRAINT CK_InterviewQuestions_Text CHECK (LEN(TRIM(QuestionText)) > 0)
        );
    END;

    IF OBJECT_ID(N'dbo.InterviewAnswers', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.InterviewAnswers
        (
            QuestionID int NOT NULL CONSTRAINT PK_InterviewAnswers PRIMARY KEY,
            AnswerText nvarchar(4000) NOT NULL,
            SubmittedAtUtc datetime2(0) NOT NULL
                CONSTRAINT DF_InterviewAnswers_SubmittedAtUtc DEFAULT SYSUTCDATETIME(),
            CONSTRAINT FK_InterviewAnswers_Questions FOREIGN KEY (QuestionID)
                REFERENCES dbo.InterviewQuestions (QuestionID),
            CONSTRAINT CK_InterviewAnswers_Text CHECK (LEN(TRIM(AnswerText)) > 0)
        );
    END;

    DECLARE @Positions table
    (
        DepartmentName nvarchar(100) NOT NULL,
        Position nvarchar(100) NOT NULL
    );

    INSERT @Positions (DepartmentName, Position)
    VALUES
        (N'Отдел разработки ПО и драйверов (Software & R&D)', N'Веб-разработчик'),
        (N'Отдел разработки ПО и драйверов (Software & R&D)', N'Разработчик ПО и драйверов'),
        (N'Дизайн (Design)', N'Дизайнер'),
        (N'Дизайн (Design)', N'UI/UX и графический дизайнер'),
        (N'Бухгалтерия', N'Бухгалтер');

    INSERT dbo.Departments (DepartmentName)
    SELECT DISTINCT p.DepartmentName
    FROM @Positions AS p
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Departments AS d WHERE d.DepartmentName = p.DepartmentName
    );

    DECLARE @CreatedBy int;
    SELECT @CreatedBy = MIN(UserID) FROM dbo.Users WHERE RoleID = 2 AND IsActive = 1;
    IF @CreatedBy IS NULL
        SELECT @CreatedBy = MIN(UserID) FROM dbo.Users WHERE RoleID = 1 AND IsActive = 1;
    IF @CreatedBy IS NULL
        THROW 51002, N'Для добавления вакансий нужен действующий аккаунт менеджера или администратора.', 1;

    INSERT dbo.Vacancies (DepartmentID, CreatedBy, Position, OpenDate, Status)
    SELECT d.DepartmentID, @CreatedBy, p.Position, CAST(GETDATE() AS date), N'Открыта'
    FROM @Positions AS p
    CROSS APPLY (
        SELECT MIN(DepartmentID) AS DepartmentID
        FROM dbo.Departments WHERE DepartmentName = p.DepartmentName
    ) AS d
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.Vacancies AS v
        WHERE v.DepartmentID = d.DepartmentID AND v.Position = p.Position
    );

    -- WPF будет вызывать процедуру перед загрузкой и повторной подачей заявки.
    EXEC sys.sp_executesql N'
        CREATE OR ALTER PROCEDURE dbo.ExpireUnscheduledApplications
        AS
        BEGIN
            SET NOCOUNT ON;

            UPDATE dbo.Applications
            SET Status = N''Аннулирована''
            WHERE Status = N''Ожидает записи''
              AND SchedulingDeadlineUtc <= SYSUTCDATETIME();
        END;';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

SELECT RoleID, RoleName FROM dbo.Roles ORDER BY RoleID;

SELECT d.DepartmentName, v.Position, v.Status
FROM dbo.Vacancies AS v
JOIN dbo.Departments AS d ON d.DepartmentID = v.DepartmentID
WHERE v.Position IN
    (N'Веб-разработчик', N'Разработчик ПО и драйверов', N'Дизайнер', N'UI/UX и графический дизайнер', N'Бухгалтер')
ORDER BY d.DepartmentName, v.Position;
