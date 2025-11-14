CREATE TABLE dbo.Account
(
	Id INT IDENTITY NOT NULL,
	BusinessCode CHAR(5) NOT NULL,
	CONSTRAINT PK_dbo_Account_Id PRIMARY KEY CLUSTERED (Id)
);

CREATE TABLE dbo.[User]
(
	Id INT IDENTITY NOT NULL,
	Username NVARCHAR(50) NOT NULL,
	EmailAddress NVARCHAR(50) NOT NULL,
	Company NVARCHAR(50) NOT NULL,
	LastLoginDt DATETIME NOT NULL,
	CONSTRAINT PK_dbo_User_Id PRIMARY KEY CLUSTERED (Id)
);

CREATE TABLE dbo.AccountXUser
(
	AccountId INT NOT NULL,
	UserId INT NOT NULL,
	CONSTRAINT PK_dbo_AccountXUser_AccountId_UserId PRIMARY KEY CLUSTERED (AccountId, UserId),
	CONSTRAINT FK_dbo_AccountXUser_AccountId_dbo_Account_Id FOREIGN KEY (AccountId) REFERENCES dbo.Account(Id),
	CONSTRAINT FK_dbo_AccountXUser_UserId_dbo_User_Id FOREIGN KEY (UserId) REFERENCES dbo.[User](Id),
);

CREATE TABLE dbo.InternalUser
(
	Username NVARCHAR(50) NOT NULL,
	Company NVARCHAR(50) NOT NULL,
	CONSTRAINT PK_dbo_InternalUser_Username_Company PRIMARY KEY CLUSTERED (Username, Company)
);

CREATE TABLE dbo.Permission
(
	Username NVARCHAR(50) NOT NULL,
	Permission NVARCHAR(50) NOT NULL
	CONSTRAINT PK_dbo_Permission_Username_Permission PRIMARY KEY CLUSTERED (Username, Permission)
);

INSERT INTO dbo.Account(BusinessCode)
VALUES
('12345');

INSERT INTO dbo.[User](Username, EmailAddress, Company, LastLoginDt)
VALUES
('DustinKingen', 'me@dustinkingen.com', 'Demo', GETDATE());

INSERT INTO dbo.AccountXUser(AccountId, UserId)
VALUES
(1, 1);

INSERT INTO dbo.InternalUser(Username, Company)
VALUES
('*', 'Demo');

INSERT INTO dbo.Permission(Username, Permission)
VALUES
('DustinKingen', 'Read'),
('DustinKingen', 'Write'),
('DustinKingen', 'Manage');