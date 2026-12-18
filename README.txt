***
This was a school project, haven't touched this in multiple years now.

Roughly a year ago, my PC's boot drive died, and so my access to my original github account was gone. I was able to extract some data out of it.
Plenty other data was lost, including this project. Some of the data I managed to recover was a submission folder of this project, without the repository data.
Thus, my beautiful commit history was gone.
***

This is a collection of the notes made for each project. Before running the projects, be sure to fully read this.

//
The command: 
New-NetFirewallRule -DisplayName "Allow Port 8081" -Direction Inbound -Protocol TCP -LocalPort 8081 -Action Allow

Needs to be ran on Developer PowerShell with administrator privilege. For some reason, the program doesn't 
request the port to be opened to it and even setting the port open for this program, MasterMind.exe, seems
to not properly work.
//

//
The connection string setup in the BaseDB.cs file isn't very dynamic. Changes need to be made
in some scenarios.

The Nuget package Microsoft.Data.SqlClient needs to be reintalled in the ViewModel project due to some
error causing one of its necessary files not properly transfering to te bin folder.
//

//
As of 1.3.2025 22:52 

In case some unfortunate accident happens, here:

DROP TABLE Admins
DROP TABLE Turns
DROP TABLE GameLogs
DROP TABLE Users

CREATE TABLE [dbo].[Users] (
    [ID]        INT            IDENTITY (1, 1) NOT NULL,
    [Name]      VARCHAR (30)   NOT NULL,
    [BulletElo] INT            DEFAULT ((1000)) NOT NULL,
    [BlitzElo]  INT            DEFAULT ((1000)) NOT NULL,
    [RapidElo]  INT            DEFAULT ((1000)) NOT NULL,
    [Email]     VARCHAR (320)  NOT NULL,
    [Password]  NVARCHAR (128) NOT NULL,
    [CreatedAt] DATETIME2 (7)  DEFAULT (sysdatetime()) NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC),
    UNIQUE NONCLUSTERED ([Email] ASC),
    UNIQUE NONCLUSTERED ([Name] ASC)
);


CREATE TABLE [dbo].[GameLogs] (
    [LogID]         INT           IDENTITY (1, 1) NOT NULL,
    [TimeControl]   INT           NOT NULL,
    [User1ID]       INT           NOT NULL,
    [User2ID]       INT           NOT NULL,
    [Winner]        INT           NOT NULL,
    [CreatedAt]     DATETIME2 (7) DEFAULT (sysdatetime()) NULL,
    [MatchupScore]  DECIMAL(5, 4) NOT NULL, -- Allows precision up to 0.0001
    PRIMARY KEY CLUSTERED ([LogID] ASC),
    FOREIGN KEY ([User1ID]) REFERENCES [dbo].[Users] ([ID]),
    FOREIGN KEY ([User2ID]) REFERENCES [dbo].[Users] ([ID]),
    FOREIGN KEY ([Winner]) REFERENCES [dbo].[Users] ([ID]),
    CHECK ([LogID]>=(0) AND [LogID]<=(99999999)),
    CHECK ([MatchupScore] >= 0 AND [MatchupScore] <= 1) -- Ensures valid score range
);

CREATE TABLE [dbo].[Turns] (
    [TurnID]    INT      NOT NULL,
    [GameLogID] INT      NOT NULL,
    [PlayerID]  INT      NOT NULL,
    [TurnValue] CHAR (4) NOT NULL,
    [TurnTime]  INT      NOT NULL,
    [Score]     CHAR (2) NOT NULL,
    CONSTRAINT [PK_Turns] PRIMARY KEY CLUSTERED ([GameLogID] ASC,[PlayerID] ASC, [TurnID] ASC),
    FOREIGN KEY ([GameLogID]) REFERENCES [dbo].[GameLogs] ([LogID]),
    FOREIGN KEY ([PlayerID]) REFERENCES [dbo].[Users] ([ID]),
    CHECK ([TurnValue] LIKE '[1-9][1-9][1-9][1-9]'),
    CHECK ([Score] LIKE '[0-4][0-4]')
);


CREATE TABLE [dbo].[Admins] (
    [AdminID] INT IDENTITY (1,1) NOT NULL,
    [UserID]  INT NOT NULL,
    [CreatedAt] DATETIME2(7) DEFAULT (sysdatetime()) NOT NULL,
    PRIMARY KEY CLUSTERED ([AdminID] ASC),
    FOREIGN KEY (UserID) REFERENCES Users(ID) ON DELETE CASCADE
);
//
