IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [customers] (
    [CustomerId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Phone] int NOT NULL,
    CONSTRAINT [PK_customers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [rooms] (
    [RoomId] int NOT NULL IDENTITY,
    [RoomNumber] nvarchar(max) NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Price] int NOT NULL,
    CONSTRAINT [PK_rooms] PRIMARY KEY ([RoomId])
);
GO

CREATE TABLE [bookings] (
    [BookingId] int NOT NULL IDENTITY,
    [CheckInDate] datetime2 NOT NULL,
    [CheckOutDate] datetime2 NOT NULL,
    [RoomId] int NOT NULL,
    [CustomerId] int NOT NULL,
    CONSTRAINT [PK_bookings] PRIMARY KEY ([BookingId]),
    CONSTRAINT [FK_bookings_customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [customers] ([CustomerId]) ON DELETE CASCADE,
    CONSTRAINT [FK_bookings_rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [rooms] ([RoomId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_bookings_CustomerId] ON [bookings] ([CustomerId]);
GO

CREATE INDEX [IX_bookings_RoomId] ON [bookings] ([RoomId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241228132721_init', N'8.0.21');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20241228133413_first', N'8.0.21');
GO

COMMIT;
GO

