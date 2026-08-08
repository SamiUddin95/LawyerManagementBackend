BEGIN TRANSACTION;
ALTER TABLE [LawyerInfos] ADD [UserId] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260622093549_PendingLawyers', N'9.0.9');

COMMIT;
GO

