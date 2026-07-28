USE [master]
GO

IF DB_ID('BadmintonShopDB') IS NOT NULL
BEGIN
    ALTER DATABASE [BadmintonShopDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [BadmintonShopDB];
END
GO

CREATE DATABASE [BadmintonShopDB]
GO

USE [BadmintonShopDB]
GO

-- Roles
CREATE TABLE [dbo].[Roles] (
    [Id]          INT            IDENTITY(1,1) NOT NULL,
    [Name]        NVARCHAR(50)   NOT NULL,
    [Description] NVARCHAR(200)  NULL,
    CONSTRAINT [PK_dbo.Roles] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_dbo.Roles_Name] UNIQUE ([Name])
);
GO

-- Users
CREATE TABLE [dbo].[Users] (
    [Id]           INT            IDENTITY(1,1) NOT NULL,
    [Username]     NVARCHAR(50)   NOT NULL,
    [Email]        NVARCHAR(100)  NOT NULL,
    [PasswordHash] NVARCHAR(500)  NOT NULL,
    [Salt]         NVARCHAR(100)  NULL,
    [FullName]     NVARCHAR(100)  NULL,
    [Address]      NVARCHAR(500)  NULL,
    [Phone]        NVARCHAR(20)   NULL,
    [AvatarUrl]    NVARCHAR(500)  NULL,
    [RoleId]       INT            NOT NULL CONSTRAINT [DF_dbo.Users_RoleId] DEFAULT 2,
    [IsActive]     BIT            NOT NULL CONSTRAINT [DF_dbo.Users_IsActive] DEFAULT 1,
    [CreatedDate]  DATETIME       NOT NULL CONSTRAINT [DF_dbo.Users_CreatedDate] DEFAULT GETDATE(),
    CONSTRAINT [PK_dbo.Users] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ_dbo.Users_Username] UNIQUE ([Username]),
    CONSTRAINT [UQ_dbo.Users_Email] UNIQUE ([Email]),
    CONSTRAINT [FK_dbo.Users_dbo.Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([Id])
);
GO

-- Categories
CREATE TABLE [dbo].[Categories] (
    [Id]          INT            IDENTITY(1,1) NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    [Description] NVARCHAR(500)  NULL,
    [ImageUrl]    NVARCHAR(500)  NULL,
    [IsActive]    BIT            NOT NULL CONSTRAINT [DF_dbo.Categories_IsActive] DEFAULT 1,
    [CreatedDate] DATETIME       NOT NULL CONSTRAINT [DF_dbo.Categories_CreatedDate] DEFAULT GETDATE(),
    CONSTRAINT [PK_dbo.Categories] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- Brands
CREATE TABLE [dbo].[Brands] (
    [Id]          INT            IDENTITY(1,1) NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    [Description] NVARCHAR(500)  NULL,
    [LogoUrl]     NVARCHAR(500)  NULL,
    [IsActive]    BIT            NOT NULL CONSTRAINT [DF_dbo.Brands_IsActive] DEFAULT 1,
    [CreatedDate] DATETIME       NOT NULL CONSTRAINT [DF_dbo.Brands_CreatedDate] DEFAULT GETDATE(),
    CONSTRAINT [PK_dbo.Brands] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- Products
CREATE TABLE [dbo].[Products] (
    [Id]               INT             IDENTITY(1,1) NOT NULL,
    [Name]             NVARCHAR(200)   NOT NULL,
    [CategoryId]       INT             NOT NULL,
    [BrandId]          INT             NOT NULL,
    [Price]            DECIMAL(18,2)   NOT NULL,
    [SalePrice]        DECIMAL(18,2)   NULL,
    [Description]      NVARCHAR(MAX)   NULL,
    [ShortDescription] NVARCHAR(1000)  NULL,
    [Stock]            INT             NOT NULL CONSTRAINT [DF_dbo.Products_Stock] DEFAULT 0,
    [SKU]              NVARCHAR(50)    NULL,
    [IsActive]         BIT             NOT NULL CONSTRAINT [DF_dbo.Products_IsActive] DEFAULT 1,
    [CreatedDate]      DATETIME        NOT NULL CONSTRAINT [DF_dbo.Products_CreatedDate] DEFAULT GETDATE(),
    [UpdatedDate]      DATETIME        NULL,
    [ViewCount]        INT             NOT NULL CONSTRAINT [DF_dbo.Products_ViewCount] DEFAULT 0,
    CONSTRAINT [PK_dbo.Products] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_dbo.Products_dbo.Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories] ([Id]),
    CONSTRAINT [FK_dbo.Products_dbo.Brands_BrandId] FOREIGN KEY ([BrandId]) REFERENCES [dbo].[Brands] ([Id])
);
GO

-- ProductImages
CREATE TABLE [dbo].[ProductImages] (
    [Id]         INT            IDENTITY(1,1) NOT NULL,
    [ProductId]  INT            NOT NULL,
    [ImageUrl]   NVARCHAR(500)  NOT NULL,
    [IsDefault]  BIT            NOT NULL CONSTRAINT [DF_dbo.ProductImages_IsDefault] DEFAULT 0,
    [SortOrder]  INT            NOT NULL CONSTRAINT [DF_dbo.ProductImages_SortOrder] DEFAULT 0,
    CONSTRAINT [PK_dbo.ProductImages] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_dbo.ProductImages_dbo.Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([Id])
);
GO

-- Orders
CREATE TABLE [dbo].[Orders] (
    [Id]               INT             IDENTITY(1,1) NOT NULL,
    [UserId]           INT             NULL,
    [CustomerName]     NVARCHAR(100)   NOT NULL,
    [OrderDate]        DATETIME        NOT NULL CONSTRAINT [DF_dbo.Orders_OrderDate] DEFAULT GETDATE(),
    [TotalAmount]      DECIMAL(18,2)   NOT NULL,
    [Status]           NVARCHAR(50)    NOT NULL CONSTRAINT [DF_dbo.Orders_Status] DEFAULT N'Pending',
    [ShippingAddress]  NVARCHAR(500)   NULL,
    [Phone]            NVARCHAR(20)    NULL,
    [Email]            NVARCHAR(100)   NULL,
    [Note]             NVARCHAR(500)   NULL,
    [PaymentMethod]    NVARCHAR(50)    NOT NULL CONSTRAINT [DF_dbo.Orders_PaymentMethod] DEFAULT N'COD',
    [PaymentStatus]    NVARCHAR(50)    NOT NULL CONSTRAINT [DF_dbo.Orders_PaymentStatus] DEFAULT N'Unpaid',
    CONSTRAINT [PK_dbo.Orders] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_dbo.Orders_dbo.Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id])
);
GO

-- OrderDetails
CREATE TABLE [dbo].[OrderDetails] (
    [Id]        INT             IDENTITY(1,1) NOT NULL,
    [OrderId]   INT             NOT NULL,
    [ProductId] INT             NOT NULL,
    [Quantity]  INT             NOT NULL,
    [Price]     DECIMAL(18,2)   NOT NULL,
    CONSTRAINT [PK_dbo.OrderDetails] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_dbo.OrderDetails_dbo.Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([Id]),
    CONSTRAINT [FK_dbo.OrderDetails_dbo.Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([Id])
);
GO

-- Payments
CREATE TABLE [dbo].[Payments] (
    [Id]             INT             IDENTITY(1,1) NOT NULL,
    [OrderId]        INT             NOT NULL,
    [Amount]         DECIMAL(18,2)   NOT NULL,
    [PaymentDate]    DATETIME        NOT NULL CONSTRAINT [DF_dbo.Payments_PaymentDate] DEFAULT GETDATE(),
    [PaymentMethod]  NVARCHAR(50)    NOT NULL,
    [Status]         NVARCHAR(50)    NOT NULL CONSTRAINT [DF_dbo.Payments_Status] DEFAULT N'Pending',
    [TransactionId]  NVARCHAR(100)   NULL,
    CONSTRAINT [PK_dbo.Payments] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_dbo.Payments_dbo.Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([Id])
);
GO

-- Reviews
CREATE TABLE [dbo].[Reviews] (
    [Id]          INT            IDENTITY(1,1) NOT NULL,
    [ProductId]   INT            NOT NULL,
    [UserId]      INT            NOT NULL,
    [Rating]      INT            NOT NULL,
    [Comment]     NVARCHAR(MAX)  NULL,
    [IsApproved]  BIT            NOT NULL CONSTRAINT [DF_dbo.Reviews_IsApproved] DEFAULT 0,
    [CreatedDate] DATETIME       NOT NULL CONSTRAINT [DF_dbo.Reviews_CreatedDate] DEFAULT GETDATE(),
    CONSTRAINT [PK_dbo.Reviews] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_dbo.Reviews_dbo.Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([Id]),
    CONSTRAINT [FK_dbo.Reviews_dbo.Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id])
);
GO

-- Contacts
CREATE TABLE [dbo].[Contacts] (
    [Id]           INT            IDENTITY(1,1) NOT NULL,
    [Name]         NVARCHAR(100)  NOT NULL,
    [Email]        NVARCHAR(100)  NOT NULL,
    [Phone]        NVARCHAR(20)   NULL,
    [Subject]      NVARCHAR(200)  NOT NULL,
    [Message]      NVARCHAR(MAX)  NOT NULL,
    [IsReplied]    BIT            NOT NULL CONSTRAINT [DF_dbo.Contacts_IsReplied] DEFAULT 0,
    [ReplyMessage] NVARCHAR(MAX)  NULL,
    [CreatedDate]  DATETIME       NOT NULL CONSTRAINT [DF_dbo.Contacts_CreatedDate] DEFAULT GETDATE(),
    [RepliedDate]  DATETIME       NULL,
    CONSTRAINT [PK_dbo.Contacts] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- News
CREATE TABLE [dbo].[News] (
    [Id]          INT            IDENTITY(1,1) NOT NULL,
    [Title]       NVARCHAR(200)  NOT NULL,
    [Summary]     NVARCHAR(500)  NULL,
    [Content]     NVARCHAR(MAX)  NULL,
    [ImageUrl]    NVARCHAR(500)  NULL,
    [Author]      NVARCHAR(100)  NULL,
    [IsPublished] BIT            NOT NULL CONSTRAINT [DF_dbo.News_IsPublished] DEFAULT 1,
    [ViewCount]   INT            NOT NULL CONSTRAINT [DF_dbo.News_ViewCount] DEFAULT 0,
    [CreatedDate] DATETIME       NOT NULL CONSTRAINT [DF_dbo.News_CreatedDate] DEFAULT GETDATE(),
    CONSTRAINT [PK_dbo.News] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- GuideCategories
CREATE TABLE [dbo].[GuideCategories] (
    [Id]          INT            IDENTITY(1,1) NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    [Description] NVARCHAR(500)  NULL,
    [IsActive]    BIT            NOT NULL CONSTRAINT [DF_dbo.GuideCategories_IsActive] DEFAULT 1,
    CONSTRAINT [PK_dbo.GuideCategories] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

-- Guides
CREATE TABLE [dbo].[Guides] (
    [Id]              INT            IDENTITY(1,1) NOT NULL,
    [Title]           NVARCHAR(200)  NOT NULL,
    [Content]         NVARCHAR(MAX)  NULL,
    [ImageUrl]        NVARCHAR(500)  NULL,
    [GuideCategoryId] INT            NOT NULL,
    [Author]          NVARCHAR(100)  NULL,
    [IsPublished]     BIT            NOT NULL CONSTRAINT [DF_dbo.Guides_IsPublished] DEFAULT 1,
    [ViewCount]       INT            NOT NULL CONSTRAINT [DF_dbo.Guides_ViewCount] DEFAULT 0,
    [CreatedDate]     DATETIME       NOT NULL CONSTRAINT [DF_dbo.Guides_CreatedDate] DEFAULT GETDATE(),
    CONSTRAINT [PK_dbo.Guides] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_dbo.Guides_dbo.GuideCategories_GuideCategoryId] FOREIGN KEY ([GuideCategoryId]) REFERENCES [dbo].[GuideCategories] ([Id])
);
GO

-- ============================================
-- SEED DATA
-- ============================================

-- Roles
INSERT INTO [dbo].[Roles] ([Name], [Description])
VALUES (N'Admin', N'Quản trị viên hệ thống');
INSERT INTO [dbo].[Roles] ([Name], [Description])
VALUES (N'Customer', N'Khách hàng');
GO

-- Default Admin user (username: admin, password: admin123)
-- SHA256 hash of "admin123": 240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9
INSERT INTO [dbo].[Users] ([Username], [Email], [PasswordHash], [Salt], [FullName], [RoleId], [IsActive])
VALUES (N'admin', N'admin@badmintonshop.com', N'240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', N'', N'Administrator', 1, 1);
GO

-- Categories
INSERT INTO [dbo].[Categories] ([Name], [Description]) VALUES (N'Vợt Cầu Lông', N'Các loại vợt cầu lông chính hãng từ các thương hiệu lớn');
INSERT INTO [dbo].[Categories] ([Name], [Description]) VALUES (N'Giày Cầu Lông', N'Giày chơi cầu lông chuyên dụng, êm ái và bám sân');
INSERT INTO [dbo].[Categories] ([Name], [Description]) VALUES (N'Quần Áo Cầu Lông', N'Bộ quần áo thi đấu và tập luyện cầu lông');
INSERT INTO [dbo].[Categories] ([Name], [Description]) VALUES (N'Phụ Kiện Cầu Lông', N'Phụ kiện hỗ trợ chơi cầu lông: quấn cán, túi vợt, bình nước...');
INSERT INTO [dbo].[Categories] ([Name], [Description]) VALUES (N'Cầu Lông', N'Quả cầu lông thi đấu và tập luyện');
GO

-- Brands
INSERT INTO [dbo].[Brands] ([Name], [Description]) VALUES (N'Yonex', N'Thương hiệu cầu lông hàng đầu Nhật Bản');
INSERT INTO [dbo].[Brands] ([Name], [Description]) VALUES (N'Victor', N'Thương hiệu cầu lông Đài Loan, đối tác của nhiều tuyển thủ quốc gia');
INSERT INTO [dbo].[Brands] ([Name], [Description]) VALUES (N'Li-Ning', N'Thương hiệu thể thao Trung Quốc, tài trợ nhiều giải đấu lớn');
INSERT INTO [dbo].[Brands] ([Name], [Description]) VALUES (N'Mizuno', N'Thương hiệu thể thao Nhật Bản, nổi tiếng với giày thể thao');
GO
