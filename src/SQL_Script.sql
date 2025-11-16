USE [userDb]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 16-11-2025 13:56:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [nvarchar](50) NULL,
	[Password] [nvarchar](50) NULL,
	[Email] [nvarchar](50) NULL,
	[CreateDateTime] [datetime] NULL,
	[CreatedBy] [int] NULL,
	[UpdatedDateTime] [datetime] NULL,
	[UpdatedBy] [int] NULL,
 CONSTRAINT [PK_User] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Users] ON 
GO
INSERT [dbo].[Users] ([Id], [UserName], [Password], [Email], [CreateDateTime], [CreatedBy], [UpdatedDateTime], [UpdatedBy]) VALUES (6, N'santhosh', N'1234', N's@mail.com', CAST(N'2025-11-15T18:10:11.903' AS DateTime), 9, CAST(N'2025-11-15T18:10:11.903' AS DateTime), 6)
GO
INSERT [dbo].[Users] ([Id], [UserName], [Password], [Email], [CreateDateTime], [CreatedBy], [UpdatedDateTime], [UpdatedBy]) VALUES (7, N'sk', N'ddddddd', N'sk2@gmal.com', CAST(N'2025-11-15T15:42:32.317' AS DateTime), 9, CAST(N'2025-11-15T21:27:08.880' AS DateTime), 7)
GO
INSERT [dbo].[Users] ([Id], [UserName], [Password], [Email], [CreateDateTime], [CreatedBy], [UpdatedDateTime], [UpdatedBy]) VALUES (8, N'bsk', N'123456', N'bsk@gmail.com', CAST(N'2025-11-15T16:06:29.950' AS DateTime), 9, NULL, NULL)
GO
INSERT [dbo].[Users] ([Id], [UserName], [Password], [Email], [CreateDateTime], [CreatedBy], [UpdatedDateTime], [UpdatedBy]) VALUES (9, N'bbbbbbb', N'sksksk', N'sk@gmail.com', CAST(N'2025-11-15T16:06:29.950' AS DateTime), 9, CAST(N'2025-11-16T13:10:00.170' AS DateTime), 9)
GO
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
/****** Object:  StoredProcedure [dbo].[usp_AddUser]    Script Date: 16-11-2025 13:57:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_AddUser]
    @UserName     NVARCHAR(100),
    @Password     NVARCHAR(200),
    @Email        NVARCHAR(200),
    @CreateDateTime  DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[Users]
    (
        UserName,
        [Password],
        Email,
        CreateDateTime
    )
    VALUES
    (
        @UserName,
        @Password,
        @Email,
        @CreateDateTime
    );


	if(SCOPE_IDENTITY() > 0)
		begin
			update [dbo].[Users] set CreatedBy = SCOPE_IDENTITY()
			where id=SCOPE_IDENTITY()
		end

		    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_DeleteUser]    Script Date: 16-11-2025 13:57:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_DeleteUser] 
    @Id INT
AS
BEGIN
    SET NOCOUNT OFF;

    DELETE FROM [dbo].[Users]
    WHERE Id = @Id;

END;
GO
/****** Object:  StoredProcedure [dbo].[usp_GetAllUsers]    Script Date: 16-11-2025 13:57:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GetAllUsers]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
       *
    FROM [dbo].[Users]
    ORDER BY Id;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_GetUserById]    Script Date: 16-11-2025 13:57:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_GetUserById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
       *
    FROM [dbo].[Users]
    WHERE Id = @Id;
END;
GO
/****** Object:  StoredProcedure [dbo].[usp_UpdateUser]    Script Date: 16-11-2025 13:57:00 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[usp_UpdateUser]
    @Id          INT,
    @UserName    NVARCHAR(100),
    @Password    NVARCHAR(200),
    @Email       NVARCHAR(200),
    @UpdatedDateTime DATETIME,
    @UpdatedBy   NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT OFF;

    UPDATE [dbo].[Users]
    SET 
        UserName   = @UserName,
        [Password] = @Password,
        Email      = @Email,
        UpdatedDateTime= @UpdatedDateTime,
        UpdatedBy  = @UpdatedBy
    WHERE 
        Id = @Id;

    -- rows affected returned to C#
    -- ExecuteNonQueryAsync() will give number of rows
END;
GO
