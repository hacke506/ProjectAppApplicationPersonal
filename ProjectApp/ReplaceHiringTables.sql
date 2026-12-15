USE [DatabaseApplicationPersonal];
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() <> N'DatabaseApplicationPersonal'
    THROW 51011, N'Откройте DatabaseApplicationPersonal.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.FK_Interviews_SelectedSlot', N'F') IS NOT NULL
        ALTER TABLE dbo.Interviews DROP CONSTRAINT FK_Interviews_SelectedSlot;

    DROP TABLE IF EXISTS dbo.InterviewAnswers;
    DROP TABLE IF EXISTS dbo.InterviewQuestions;
    DROP TABLE IF EXISTS dbo.InterviewSlots;
    DROP TABLE IF EXISTS dbo.Employees;
    DROP TABLE IF EXISTS dbo.Interviews;
    DROP TABLE IF EXISTS dbo.Applications;
    DROP TABLE IF EXISTS dbo.Vacancies;
    DROP TABLE IF EXISTS dbo.Candidates;
    DROP TABLE IF EXISTS dbo.Users;
    DROP TABLE IF EXISTS dbo.Departments;
    DROP TABLE IF EXISTS dbo.Roles;

    EXEC [DatabaseApplicationPersonal].sys.sp_executesql N'
/****** Объект:  Table [dbo].[Applications]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Applications](
	[ApplicationID] [int] IDENTITY(1,1) NOT NULL,
	[CandidateID] [int] NOT NULL,
	[VacancyID] [int] NOT NULL,
	[ApplicationDate] [date] NOT NULL,
	[Status] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ApplicationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

/****** Объект:  Table [dbo].[Candidates]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Candidates](
	[CandidateID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[FirstName] [nvarchar](50) NOT NULL,
	[LastName] [nvarchar](50) NOT NULL,
	[Phone] [nvarchar](20) NULL,
	[Experience] [int] NULL,
	[Photo] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[CandidateID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

/****** Объект:  Table [dbo].[Departments]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Departments](
	[DepartmentID] [int] IDENTITY(1,1) NOT NULL,
	[DepartmentName] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[DepartmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

/****** Объект:  Table [dbo].[Employees]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Employees](
	[EmployeeID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicationID] [int] NOT NULL,
	[HireDate] [date] NOT NULL,
	[ContractNumber] [nvarchar](50) NOT NULL,
	[Salary] [decimal](10, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[EmployeeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

/****** Объект:  Table [dbo].[Interviews]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Interviews](
	[InterviewID] [int] IDENTITY(1,1) NOT NULL,
	[ApplicationID] [int] NOT NULL,
	[InterviewerID] [int] NOT NULL,
	[InterviewDate] [datetime2](7) NOT NULL,
	[InterviewType] [nvarchar](30) NOT NULL,
	[Location] [nvarchar](255) NULL,
	[Duration] [int] NOT NULL,
	[Status] [nvarchar](30) NOT NULL,
	[Result] [nvarchar](50) NULL,
	[Comment] [nvarchar](500) NULL,
	[CreatedAt] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[InterviewID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

/****** Объект:  Table [dbo].[Roles]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Roles](
	[RoleID] [int] IDENTITY(1,1) NOT NULL,
	[RoleName] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RoleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

/****** Объект:  Table [dbo].[Users]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Users](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[RoleID] [int] NOT NULL,
	[Login] [nvarchar](50) NOT NULL,
	[PasswordHash] [nvarchar](255) NOT NULL,
	[Email] [nvarchar](100) NOT NULL,
	[IsActive] [bit] NOT NULL,
	[Photo] [nvarchar](150) NOT NULL,
 CONSTRAINT [PK__Users__1788CCACA1C5730E] PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

/****** Объект:  Table [dbo].[Vacancies]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
SET ANSI_NULLS ON

SET QUOTED_IDENTIFIER ON

CREATE TABLE [dbo].[Vacancies](
	[VacancyID] [int] IDENTITY(1,1) NOT NULL,
	[DepartmentID] [int] NOT NULL,
	[CreatedBy] [int] NOT NULL,
	[Position] [nvarchar](100) NOT NULL,
	[Requirements] [nvarchar](500) NULL,
	[Salary] [decimal](10, 2) NULL,
	[OpenDate] [date] NOT NULL,
	[Status] [nvarchar](30) NOT NULL,
	[Photo] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[VacancyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]

SET IDENTITY_INSERT [dbo].[Applications] ON 

INSERT [dbo].[Applications] ([ApplicationID], [CandidateID], [VacancyID], [ApplicationDate], [Status]) VALUES (1, 1, 1, CAST(N''2026-12-09'' AS Date), N''Принят'')
INSERT [dbo].[Applications] ([ApplicationID], [CandidateID], [VacancyID], [ApplicationDate], [Status]) VALUES (2, 2, 4, CAST(N''2026-12-09'' AS Date), N''Принят'')
INSERT [dbo].[Applications] ([ApplicationID], [CandidateID], [VacancyID], [ApplicationDate], [Status]) VALUES (3, 3, 6, CAST(N''2026-12-09'' AS Date), N''Отказано'')
INSERT [dbo].[Applications] ([ApplicationID], [CandidateID], [VacancyID], [ApplicationDate], [Status]) VALUES (4, 4, 5, CAST(N''2026-12-09'' AS Date), N''Собеседование'')
INSERT [dbo].[Applications] ([ApplicationID], [CandidateID], [VacancyID], [ApplicationDate], [Status]) VALUES (5, 5, 2, CAST(N''2026-12-09'' AS Date), N''На рассмотрении'')
INSERT [dbo].[Applications] ([ApplicationID], [CandidateID], [VacancyID], [ApplicationDate], [Status]) VALUES (6, 6, 3, CAST(N''2026-12-09'' AS Date), N''На рассмотрении'')
SET IDENTITY_INSERT [dbo].[Applications] OFF

SET IDENTITY_INSERT [dbo].[Candidates] ON 

INSERT [dbo].[Candidates] ([CandidateID], [UserID], [FirstName], [LastName], [Phone], [Experience], [Photo]) VALUES (1, 3, N''Александр'', N''Иванов'', N''+37255501001'', 3, N''Images/ivanov.jpg'')
INSERT [dbo].[Candidates] ([CandidateID], [UserID], [FirstName], [LastName], [Phone], [Experience], [Photo]) VALUES (2, 4, N''Анна'', N''Петрова'', N''+37255501002'', 5, N''Images/petrova.jpg'')
INSERT [dbo].[Candidates] ([CandidateID], [UserID], [FirstName], [LastName], [Phone], [Experience], [Photo]) VALUES (3, 5, N''Дмитрий'', N''Смирнов'', N''+37255501003'', 2, N''Images/smirnov.jpg'')
INSERT [dbo].[Candidates] ([CandidateID], [UserID], [FirstName], [LastName], [Phone], [Experience], [Photo]) VALUES (4, 6, N''Екатерина'', N''Волкова'', N''+37255501004'', 4, N''Images/volkova.jpg'')
INSERT [dbo].[Candidates] ([CandidateID], [UserID], [FirstName], [LastName], [Phone], [Experience], [Photo]) VALUES (5, 7, N''Максим'', N''Соколов'', N''+37255501005'', 3, N''Images/sokolov.jpg'')
INSERT [dbo].[Candidates] ([CandidateID], [UserID], [FirstName], [LastName], [Phone], [Experience], [Photo]) VALUES (6, 8, N''Мария'', N''Орлова'', N''+37255501006'', 1, N''Images/orlova.jpg'')
INSERT [dbo].[Candidates] ([CandidateID], [UserID], [FirstName], [LastName], [Phone], [Experience], [Photo]) VALUES (1002, 11, N''1234'', N''1234'', NULL, 0, NULL)
SET IDENTITY_INSERT [dbo].[Candidates] OFF

SET IDENTITY_INSERT [dbo].[Departments] ON 

INSERT [dbo].[Departments] ([DepartmentID], [DepartmentName]) VALUES (2, N''IT-отдел'')
INSERT [dbo].[Departments] ([DepartmentID], [DepartmentName]) VALUES (5, N''Администрация'')
INSERT [dbo].[Departments] ([DepartmentID], [DepartmentName]) VALUES (3, N''Бухгалтерия'')
INSERT [dbo].[Departments] ([DepartmentID], [DepartmentName]) VALUES (1, N''Отдел кадров'')
INSERT [dbo].[Departments] ([DepartmentID], [DepartmentName]) VALUES (4, N''Отдел продаж'')
SET IDENTITY_INSERT [dbo].[Departments] OFF

SET IDENTITY_INSERT [dbo].[Employees] ON 

INSERT [dbo].[Employees] ([EmployeeID], [ApplicationID], [HireDate], [ContractNumber], [Salary]) VALUES (1, 1, CAST(N''2026-12-09'' AS Date), N''DEMO-001'', CAST(2800.00 AS Decimal(10, 2)))
INSERT [dbo].[Employees] ([EmployeeID], [ApplicationID], [HireDate], [ContractNumber], [Salary]) VALUES (2, 2, CAST(N''2026-12-09'' AS Date), N''DEMO-002'', CAST(1900.00 AS Decimal(10, 2)))
SET IDENTITY_INSERT [dbo].[Employees] OFF

SET IDENTITY_INSERT [dbo].[Interviews] ON 

INSERT [dbo].[Interviews] ([InterviewID], [ApplicationID], [InterviewerID], [InterviewDate], [InterviewType], [Location], [Duration], [Status], [Result], [Comment], [CreatedAt]) VALUES (1, 1, 2, CAST(N''2026-12-07T02:49:38.1733333'' AS DateTime2), N''Очное'', N''Кабинет 103'', 30, N''Завершено'', N''Успешно'', N''Кандидат успешно прошёл собеседование.'', CAST(N''2026-12-05T02:49:38.1733333'' AS DateTime2))
INSERT [dbo].[Interviews] ([InterviewID], [ApplicationID], [InterviewerID], [InterviewDate], [InterviewType], [Location], [Duration], [Status], [Result], [Comment], [CreatedAt]) VALUES (2, 2, 2, CAST(N''2026-12-08T02:49:38.1733333'' AS DateTime2), N''Очное'', N''Кабинет 103'', 30, N''Завершено'', N''Успешно'', N''Кандидат успешно прошёл собеседование.'', CAST(N''2026-12-06T02:49:38.1733333'' AS DateTime2))
INSERT [dbo].[Interviews] ([InterviewID], [ApplicationID], [InterviewerID], [InterviewDate], [InterviewType], [Location], [Duration], [Status], [Result], [Comment], [CreatedAt]) VALUES (3, 3, 2, CAST(N''2026-12-08T02:49:38.1733333'' AS DateTime2), N''Очное'', N''Кабинет 103'', 30, N''Завершено'', N''Не пройдено'', N''Кандидат не соответствует требованиям вакансии.'', CAST(N''2026-12-06T02:49:38.1733333'' AS DateTime2))
INSERT [dbo].[Interviews] ([InterviewID], [ApplicationID], [InterviewerID], [InterviewDate], [InterviewType], [Location], [Duration], [Status], [Result], [Comment], [CreatedAt]) VALUES (4, 4, 2, CAST(N''2026-12-11T02:49:38.1733333'' AS DateTime2), N''Очное'', N''Кабинет 103'', 30, N''Запланировано'', NULL, N''Ожидается проведение собеседования.'', CAST(N''2026-12-09T02:49:38.1733333'' AS DateTime2))
SET IDENTITY_INSERT [dbo].[Interviews] OFF

SET IDENTITY_INSERT [dbo].[Roles] ON 

INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (2, N''HR-менеджер'')
INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (8, N''IT-работник'')
INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (1, N''Администратор'')
INSERT [dbo].[Roles] ([RoleID], [RoleName]) VALUES (3, N''Кандидат'')
SET IDENTITY_INSERT [dbo].[Roles] OFF

SET IDENTITY_INSERT [dbo].[Users] ON 

INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (1, 1, N''admin'', N''75b4bf00fe373ee10e091bc8ec1e79053535db3384839296b222f202d12855d4'', N''admin@example.com'', 1, N''admin.png'')
INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (2, 2, N''hr_manager'', N''104f032a880eef25f77273d08952cf195e2986392308c601702bacb9c467bb13'', N''manager@example.com'', 1, N''manager.png'')
INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (3, 3, N''ivanov'', N''a5a82c2c07d806484a7e4503a861b7f60dc8fbf8560eaab841ca1c06635cae68'', N''ivanov@example.com'', 1, N''ivanov.png'')
INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (4, 3, N''petrova'', N''42d6c1599ebddfcac2e1016e857757160bde0520648dff2ce86bec7d8fe33309'', N''petrova@example.com'', 1, N''petrova.png'')
INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (5, 3, N''smirnov'', N''e2de60dabaa1b36d3eb5bc6f5f75b9eb48627859e43fc3bc518b91c6fded8da1'', N''smirnov@example.com'', 1, N''smirnov.png'')
INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (6, 3, N''volkova'', N''9d664b64b96308d288318a9b9e621532186fe3337ea39aedd8e084d82a26fe6f'', N''volkova@example.com'', 1, N''volkova.png'')
INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (7, 3, N''sokolov'', N''5f7d2316c544408bb457af78dfd97c978ee939827aef3e0d09e6ec7a2644b53a'', N''sokolov@example.com'', 1, N''sokolov.png'')
INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (8, 3, N''orlova'', N''249290d2fb35d80576dec17c53c96827bfb75c830e470ce9ba9e7dafea2d4653'', N''orlova@example.com'', 1, N''orlova.png'')
INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (9, 3, N''emeeee'', N''PBKDF2$100000$g981VWLK9wPHPyy3u0A2EQ==$5NEiUDGf1x4h6+fJ6DdPl83iRC8y6fjm3rd4n6qNroA='', N''233232@mail.com'', 1, N'''')
INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (10, 3, N''1234'', N''PBKDF2$100000$aDFBKo4GFlE+UOH+lbIiaA==$yCsbjlsNyg4SEveq+BVdXdhzX3S4PQu1H+0pT/X5FXM='', N''123'', 1, N'''')
INSERT [dbo].[Users] ([UserID], [RoleID], [Login], [PasswordHash], [Email], [IsActive], [Photo]) VALUES (11, 3, N''1234567'', N''PBKDF2$100000$OwewEZO0ly+EQA1eZAwAQw==$u2pLQLQRG+wo6QP/1fo7S4hnW5weSbtMIuWdvTpGRMw='', N''papadzon@mamalaki.com'', 1, N'''')
SET IDENTITY_INSERT [dbo].[Users] OFF

SET IDENTITY_INSERT [dbo].[Vacancies] ON 

INSERT [dbo].[Vacancies] ([VacancyID], [DepartmentID], [CreatedBy], [Position], [Requirements], [Salary], [OpenDate], [Status], [Photo]) VALUES (1, 2, 2, N''Программист'', N''Знание C#, SQL Server и .NET'', CAST(2800.00 AS Decimal(10, 2)), CAST(N''2026-12-09'' AS Date), N''Открыта'', N''Images/programmer.jpg'')
INSERT [dbo].[Vacancies] ([VacancyID], [DepartmentID], [CreatedBy], [Position], [Requirements], [Salary], [OpenDate], [Status], [Photo]) VALUES (2, 2, 2, N''Системный администратор'', N''Знание Windows, Linux и сетей'', CAST(2400.00 AS Decimal(10, 2)), CAST(N''2026-12-09'' AS Date), N''Открыта'', N''Images/sysadmin.jpg'')
INSERT [dbo].[Vacancies] ([VacancyID], [DepartmentID], [CreatedBy], [Position], [Requirements], [Salary], [OpenDate], [Status], [Photo]) VALUES (3, 5, 2, N''Офис-менеджер'', N''Знание MS Office и документооборота'', CAST(1600.00 AS Decimal(10, 2)), CAST(N''2026-12-09'' AS Date), N''Открыта'', N''Images/office_manager.jpg'')
INSERT [dbo].[Vacancies] ([VacancyID], [DepartmentID], [CreatedBy], [Position], [Requirements], [Salary], [OpenDate], [Status], [Photo]) VALUES (4, 3, 2, N''Бухгалтер'', N''Знание бухгалтерского учёта и Excel'', CAST(1900.00 AS Decimal(10, 2)), CAST(N''2026-12-09'' AS Date), N''Открыта'', N''Images/accountant.jpg'')
INSERT [dbo].[Vacancies] ([VacancyID], [DepartmentID], [CreatedBy], [Position], [Requirements], [Salary], [OpenDate], [Status], [Photo]) VALUES (5, 1, 2, N''HR-менеджер'', N''Опыт подбора и оценки персонала'', CAST(2100.00 AS Decimal(10, 2)), CAST(N''2026-12-09'' AS Date), N''Открыта'', N''Images/hr_manager.jpg'')
INSERT [dbo].[Vacancies] ([VacancyID], [DepartmentID], [CreatedBy], [Position], [Requirements], [Salary], [OpenDate], [Status], [Photo]) VALUES (6, 4, 2, N''Менеджер по продажам'', N''Коммуникабельность и знание CRM'', CAST(1800.00 AS Decimal(10, 2)), CAST(N''2026-12-09'' AS Date), N''Открыта'', N''Images/sales_manager.jpg'')
SET IDENTITY_INSERT [dbo].[Vacancies] OFF

/****** Объект:  Index [UQ__Applicat__3916FC98A107D3A0]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
ALTER TABLE [dbo].[Applications] ADD UNIQUE NONCLUSTERED 
(
	[CandidateID] ASC,
	[VacancyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

/****** Объект:  Index [UQ__Candidat__1788CCADFC63B6D7]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
ALTER TABLE [dbo].[Candidates] ADD UNIQUE NONCLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

SET ANSI_PADDING ON

/****** Объект:  Index [UQ_Departments_DepartmentName]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
ALTER TABLE [dbo].[Departments] ADD  CONSTRAINT [UQ_Departments_DepartmentName] UNIQUE NONCLUSTERED 
(
	[DepartmentName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

SET ANSI_PADDING ON

/****** Объект:  Index [UQ__Employee__C51D43DA553213C0]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
ALTER TABLE [dbo].[Employees] ADD UNIQUE NONCLUSTERED 
(
	[ContractNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

/****** Объект:  Index [UQ__Employee__C93A4F78A4BC2640]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
ALTER TABLE [dbo].[Employees] ADD UNIQUE NONCLUSTERED 
(
	[ApplicationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

SET ANSI_PADDING ON

/****** Объект:  Index [UQ__Roles__8A2B61601EEB48A8]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
ALTER TABLE [dbo].[Roles] ADD UNIQUE NONCLUSTERED 
(
	[RoleName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

SET ANSI_PADDING ON

/****** Объект:  Index [UQ__Users__5E55825B60083BF4]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [UQ__Users__5E55825B60083BF4] UNIQUE NONCLUSTERED 
(
	[Login] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

SET ANSI_PADDING ON

/****** Объект:  Index [UQ__Users__A9D105347EDA59BB]    Дата создания скрипта: 15.12.2026 12:10:40 ******/ 
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [UQ__Users__A9D105347EDA59BB] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

ALTER TABLE [dbo].[Applications] ADD  DEFAULT (getdate()) FOR [ApplicationDate]

ALTER TABLE [dbo].[Applications] ADD  DEFAULT (N''На рассмотрении'') FOR [Status]

ALTER TABLE [dbo].[Employees] ADD  DEFAULT (getdate()) FOR [HireDate]

ALTER TABLE [dbo].[Interviews] ADD  DEFAULT ((30)) FOR [Duration]

ALTER TABLE [dbo].[Interviews] ADD  DEFAULT (N''Запланировано'') FOR [Status]

ALTER TABLE [dbo].[Interviews] ADD  DEFAULT (sysdatetime()) FOR [CreatedAt]

ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF__Users__IsActive__4F7CD00D]  DEFAULT ((1)) FOR [IsActive]

ALTER TABLE [dbo].[Vacancies] ADD  DEFAULT (getdate()) FOR [OpenDate]

ALTER TABLE [dbo].[Vacancies] ADD  DEFAULT (N''Открыта'') FOR [Status]

ALTER TABLE [dbo].[Applications]  WITH CHECK ADD FOREIGN KEY([CandidateID])
REFERENCES [dbo].[Candidates] ([CandidateID])

ALTER TABLE [dbo].[Applications]  WITH CHECK ADD FOREIGN KEY([VacancyID])
REFERENCES [dbo].[Vacancies] ([VacancyID])

ALTER TABLE [dbo].[Candidates]  WITH CHECK ADD  CONSTRAINT [FK_Candidates_Users] FOREIGN KEY([UserID])
REFERENCES [dbo].[Users] ([UserID])

ALTER TABLE [dbo].[Candidates] CHECK CONSTRAINT [FK_Candidates_Users]

ALTER TABLE [dbo].[Employees]  WITH CHECK ADD FOREIGN KEY([ApplicationID])
REFERENCES [dbo].[Applications] ([ApplicationID])

ALTER TABLE [dbo].[Interviews]  WITH CHECK ADD  CONSTRAINT [FK_Interviews_Applications] FOREIGN KEY([ApplicationID])
REFERENCES [dbo].[Applications] ([ApplicationID])

ALTER TABLE [dbo].[Interviews] CHECK CONSTRAINT [FK_Interviews_Applications]

ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_Roles1] FOREIGN KEY([RoleID])
REFERENCES [dbo].[Roles] ([RoleID])

ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_Roles1]

ALTER TABLE [dbo].[Vacancies]  WITH CHECK ADD FOREIGN KEY([DepartmentID])
REFERENCES [dbo].[Departments] ([DepartmentID])

ALTER TABLE [dbo].[Candidates]  WITH CHECK ADD CHECK  (([Experience]>=(0)))

ALTER TABLE [dbo].[Employees]  WITH CHECK ADD CHECK  (([Salary]>=(0)))

ALTER TABLE [dbo].[Interviews]  WITH CHECK ADD  CONSTRAINT [CK_Interviews_Duration] CHECK  (([Duration]>=(5) AND [Duration]<=(480)))

ALTER TABLE [dbo].[Interviews] CHECK CONSTRAINT [CK_Interviews_Duration]

ALTER TABLE [dbo].[Interviews]  WITH CHECK ADD  CONSTRAINT [CK_Interviews_Status] CHECK  (([Status]=N''Перенесено'' OR [Status]=N''Отменено'' OR [Status]=N''Завершено'' OR [Status]=N''Запланировано''))

ALTER TABLE [dbo].[Interviews] CHECK CONSTRAINT [CK_Interviews_Status]

ALTER TABLE [dbo].[Interviews]  WITH CHECK ADD  CONSTRAINT [CK_Interviews_Type] CHECK  (([InterviewType]=N''Телефонное'' OR [InterviewType]=N''Онлайн'' OR [InterviewType]=N''Очное''))

ALTER TABLE [dbo].[Interviews] CHECK CONSTRAINT [CK_Interviews_Type]

ALTER TABLE [dbo].[Vacancies]  WITH CHECK ADD CHECK  (([Salary]>=(0)))

';


    EXEC [DatabaseApplicationPersonal].sys.sp_executesql N'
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
    IF DB_NAME() <> N''DatabaseApplicationPersonal''
        THROW 51003, N''Откройте запрос в базе DatabaseApplicationPersonal.'', 1;

    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleID = 3 AND RoleName IN (N''Кандидат'', N''Пользователь''))
        THROW 51000, N''Роль с RoleID = 3 не найдена или имеет другое имя. Проверьте dbo.Roles.'', 1;

    UPDATE dbo.Roles
    SET RoleName = N''Пользователь''
    WHERE RoleID = 3 AND RoleName = N''Кандидат'';

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N''dbo.Users'') AND name = N''UX_Users_Login'')
        CREATE UNIQUE INDEX UX_Users_Login ON dbo.Users (Login);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N''dbo.Users'') AND name = N''UX_Users_Email'')
        CREATE UNIQUE INDEX UX_Users_Email ON dbo.Users (Email);

    -- Вход по одному полю должен однозначно определять аккаунт.
    IF EXISTS (
        SELECT 1 FROM dbo.Users AS u
        JOIN dbo.Users AS other ON other.Email = u.Login AND other.UserID <> u.UserID
    )
        THROW 51001, N''Найден логин, совпадающий с почтой другого аккаунта.'', 1;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N''dbo.Candidates'') AND name = N''UX_Candidates_UserID'')
        CREATE UNIQUE INDEX UX_Candidates_UserID ON dbo.Candidates (UserID);

    IF OBJECT_ID(N''dbo.FK_Candidates_Users'', N''F'') IS NULL
        ALTER TABLE dbo.Candidates WITH CHECK ADD CONSTRAINT FK_Candidates_Users
            FOREIGN KEY (UserID) REFERENCES dbo.Users (UserID);

    IF OBJECT_ID(N''dbo.FK_Users_Roles1'', N''F'') IS NULL
        ALTER TABLE dbo.Users WITH CHECK ADD CONSTRAINT FK_Users_Roles1
            FOREIGN KEY (RoleID) REFERENCES dbo.Roles (RoleID);

    -- Поля остаются допускающими NULL для старых заявок и незаполненных профилей.
    IF COL_LENGTH(N''dbo.Candidates'', N''MiddleName'') IS NULL
        ALTER TABLE dbo.Candidates ADD MiddleName nvarchar(50) NULL;
    IF COL_LENGTH(N''dbo.Candidates'', N''City'') IS NULL
        ALTER TABLE dbo.Candidates ADD City nvarchar(100) NULL;
    IF COL_LENGTH(N''dbo.Candidates'', N''PostalCode'') IS NULL
        ALTER TABLE dbo.Candidates ADD PostalCode nvarchar(12) NULL;

    IF EXISTS (
        SELECT 1 FROM sys.columns
        WHERE object_id = OBJECT_ID(N''dbo.Candidates'') AND name = N''LastName'' AND is_nullable = 0
    )
        ALTER TABLE dbo.Candidates ALTER COLUMN LastName nvarchar(50) NULL;

    IF COL_LENGTH(N''dbo.Applications'', N''FirstName'') IS NULL
        ALTER TABLE dbo.Applications ADD FirstName nvarchar(50) NULL;
    IF COL_LENGTH(N''dbo.Applications'', N''LastName'') IS NULL
        ALTER TABLE dbo.Applications ADD LastName nvarchar(50) NULL;
    IF COL_LENGTH(N''dbo.Applications'', N''MiddleName'') IS NULL
        ALTER TABLE dbo.Applications ADD MiddleName nvarchar(50) NULL;
    IF COL_LENGTH(N''dbo.Applications'', N''Phone'') IS NULL
        ALTER TABLE dbo.Applications ADD Phone nvarchar(20) NULL;
    IF COL_LENGTH(N''dbo.Applications'', N''City'') IS NULL
        ALTER TABLE dbo.Applications ADD City nvarchar(100) NULL;
    IF COL_LENGTH(N''dbo.Applications'', N''PostalCode'') IS NULL
        ALTER TABLE dbo.Applications ADD PostalCode nvarchar(12) NULL;
    IF COL_LENGTH(N''dbo.Applications'', N''Experience'') IS NULL
        ALTER TABLE dbo.Applications ADD Experience int NULL;
    IF COL_LENGTH(N''dbo.Applications'', N''SchedulingDeadlineUtc'') IS NULL
        ALTER TABLE dbo.Applications ADD SchedulingDeadlineUtc datetime2(0) NULL;

    -- Сохраняем историю. Индекс ограничивает только незавершённые заявки.
    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N''dbo.Applications'') AND name = N''UX_Applications_ActiveCandidate''
    )
        CREATE UNIQUE INDEX UX_Applications_ActiveCandidate ON dbo.Applications (CandidateID)
        WHERE Status IN (N''На рассмотрении'', N''Ожидает записи'', N''Собеседование'', N''Ответы отправлены'');

    IF OBJECT_ID(N''dbo.InterviewSlots'', N''U'') IS NULL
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

    IF COL_LENGTH(N''dbo.Interviews'', N''SelectedSlotID'') IS NULL
        ALTER TABLE dbo.Interviews ADD SelectedSlotID int NULL;

    IF OBJECT_ID(N''dbo.FK_Interviews_SelectedSlot'', N''F'') IS NULL
        EXEC sys.sp_executesql N''
            ALTER TABLE dbo.Interviews WITH CHECK
            ADD CONSTRAINT FK_Interviews_SelectedSlot FOREIGN KEY (InterviewID, SelectedSlotID)
                REFERENCES dbo.InterviewSlots (InterviewID, SlotID);'';

    IF OBJECT_ID(N''dbo.InterviewQuestions'', N''U'') IS NULL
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

    IF OBJECT_ID(N''dbo.InterviewAnswers'', N''U'') IS NULL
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
        (N''Отдел разработки ПО и драйверов (Software & R&D)'', N''Веб-разработчик''),
        (N''Отдел разработки ПО и драйверов (Software & R&D)'', N''Разработчик ПО и драйверов''),
        (N''Дизайн (Design)'', N''Дизайнер''),
        (N''Дизайн (Design)'', N''UI/UX и графический дизайнер''),
        (N''Бухгалтерия'', N''Бухгалтер'');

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
        THROW 51002, N''Для добавления вакансий нужен действующий аккаунт менеджера или администратора.'', 1;

    INSERT dbo.Vacancies (DepartmentID, CreatedBy, Position, OpenDate, Status)
    SELECT d.DepartmentID, @CreatedBy, p.Position, CAST(GETDATE() AS date), N''Открыта''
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
    EXEC sys.sp_executesql N''
        CREATE OR ALTER PROCEDURE dbo.ExpireUnscheduledApplications
        AS
        BEGIN
            SET NOCOUNT ON;

            UPDATE dbo.Applications
            SET Status = N''''Аннулирована''''
            WHERE Status = N''''Ожидает записи''''
              AND SchedulingDeadlineUtc <= SYSUTCDATETIME();
        END;'';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT RoleID, RoleName FROM dbo.Roles ORDER BY RoleID;

SELECT d.DepartmentName, v.Position, v.Status
FROM dbo.Vacancies AS v
JOIN dbo.Departments AS d ON d.DepartmentID = v.DepartmentID
WHERE v.Position IN
    (N''Веб-разработчик'', N''Разработчик ПО и драйверов'', N''Дизайнер'', N''UI/UX и графический дизайнер'', N''Бухгалтер'')
ORDER BY d.DepartmentName, v.Position;
';
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
