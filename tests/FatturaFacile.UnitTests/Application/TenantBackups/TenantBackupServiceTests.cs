// <copyright file="TenantBackupServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.TenantBackups;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.TenantBackups;

namespace FatturaFacile.UnitTests.Application.TenantBackups;

/// <summary>
/// The creation, storage, retention and reading of the backups.
/// </summary>
public sealed class TenantBackupServiceTests
{
    private readonly BackupHarness _h = new();

    [Fact]
    public async Task Create_RegistersAPendingBackupOfTheTenant()
    {
        var backup = await _h.Service.CreateAsync(BackupHarness.TenantId, BackupHarness.UserId, CancellationToken.None);

        Assert.Equal(TenantBackupStatuses.Pending, backup.Status);
        Assert.Equal(BackupHarness.TenantId, backup.TenantId);
        Assert.Equal(BackupHarness.UserId, backup.UserId);
        Assert.EndsWith(".zip", backup.Filename, StringComparison.Ordinal);
        Assert.False(backup.IsSafetySnapshot);
        Assert.Equal($"{BackupHarness.TenantId:D}/{backup.Filename}", backup.StoragePath);
        Assert.Contains(backup, _h.Backups.Items);
        _h.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task Generate_StoresTheEncryptedArchive_AndCompletesTheBackup()
    {
        var backup = await _h.Service.CreateAsync(BackupHarness.TenantId, null, CancellationToken.None);

        await _h.Service.GenerateAsync(backup, BackupHarness.TenantId, CancellationToken.None);

        Assert.Equal(TenantBackupStatuses.Completed, backup.Status);
        Assert.True(backup.IsCompleted);
        Assert.Equal(_h.Now, backup.CompletedAt);
        var stored = _h.Files.Files[backup.StoragePath];
        Assert.True(_h.Protector.IsEncrypted(stored));
        Assert.Equal(stored.Length, backup.FileSizeBytes);
        Assert.Null(backup.ErrorMessage);
    }

    [Fact]
    public async Task Generate_WithEncryptionOff_StoresThePlainArchive()
    {
        _h.Settings.EncryptionEnabled = false;
        var backup = await _h.Service.CreateAsync(BackupHarness.TenantId, null, CancellationToken.None);

        await _h.Service.GenerateAsync(backup, BackupHarness.TenantId, CancellationToken.None);

        Assert.Equal(_h.ArchiveBytes.ToArray(), _h.Files.Files[backup.StoragePath]);
        Assert.Equal(_h.ArchiveBytes.Length, backup.FileSizeBytes);
    }

    [Fact]
    public async Task Generate_RecordsTheFailure_AndRemovesTheFile()
    {
        _ = _h.Archive.Setup(a => a.CreateAsync(BackupHarness.TenantId, It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("disk full"));
        var backup = await _h.Service.CreateAsync(BackupHarness.TenantId, null, CancellationToken.None);
        _h.Files.Files[backup.StoragePath] = [9];

        await _h.Service.GenerateAsync(backup, BackupHarness.TenantId, CancellationToken.None);

        Assert.Equal(TenantBackupStatuses.Failed, backup.Status);
        Assert.Equal("disk full", backup.ErrorMessage);
        Assert.Empty(_h.Files.Files);
        Assert.Null(backup.CompletedAt);
    }

    [Fact]
    public async Task Generate_LetsACancellationThrough()
    {
        _ = _h.Archive.Setup(a => a.CreateAsync(BackupHarness.TenantId, It.IsAny<CancellationToken>())).ThrowsAsync(new OperationCanceledException());
        var backup = await _h.Service.CreateAsync(BackupHarness.TenantId, null, CancellationToken.None);

        _ = await Assert.ThrowsAsync<OperationCanceledException>(() => _h.Service.GenerateAsync(backup, BackupHarness.TenantId, CancellationToken.None));
    }

    [Fact]
    public Task Generate_OfANullBackup_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _h.Service.GenerateAsync(null!, BackupHarness.TenantId, CancellationToken.None));

    [Fact]
    public async Task Retention_KeepsTheMostRecentBackups_AndTheSafetySnapshotsApart()
    {
        _h.Settings.Retention = 2;
        _h.Settings.SafetyRetention = 1;
        var ordinary = new List<TenantBackup>();
        for (var i = 0; i < 4; i++)
        {
            ordinary.Add(await CompletedAsync($"{Guid.NewGuid():D}.zip", _h.Now.AddHours(i)));
        }

        var safety = new List<TenantBackup>();
        for (var i = 0; i < 3; i++)
        {
            safety.Add(await CompletedAsync(TenantBackup.SafetyPrefix + i.ToString(CultureInfo.InvariantCulture) + ".zip", _h.Now.AddHours(i)));
        }

        _ = await CompletedAsync("failed.zip", _h.Now, TenantBackupStatuses.Failed);

        var removed = await _h.Service.ApplyRetentionAsync(CancellationToken.None);

        Assert.Equal(4, removed);
        Assert.DoesNotContain(ordinary[0], _h.Backups.Items);
        Assert.DoesNotContain(ordinary[1], _h.Backups.Items);
        Assert.Contains(ordinary[2], _h.Backups.Items);
        Assert.Contains(ordinary[3], _h.Backups.Items);
        Assert.DoesNotContain(safety[0], _h.Backups.Items);
        Assert.DoesNotContain(safety[1], _h.Backups.Items);
        Assert.Contains(safety[2], _h.Backups.Items);
        Assert.False(_h.Files.Files.ContainsKey(ordinary[0].StoragePath));
        Assert.True(_h.Files.Files.ContainsKey(ordinary[3].StoragePath));
        Assert.Equal(4, _h.Backups.Items.Count);
    }

    [Fact]
    public async Task Generate_AppliesTheRetentionAfterASuccess()
    {
        _h.Settings.Retention = 1;
        var old = await CompletedAsync($"{Guid.NewGuid():D}.zip", _h.Now.AddDays(-1));
        var backup = await _h.Service.CreateAsync(BackupHarness.TenantId, null, CancellationToken.None);

        await _h.Service.GenerateAsync(backup, BackupHarness.TenantId, CancellationToken.None);

        Assert.DoesNotContain(old, _h.Backups.Items);
        Assert.Contains(backup, _h.Backups.Items);
    }

    [Fact]
    public async Task Snapshot_IsNamedAfterTheClock_AndAFollowingOneGetsASuffix()
    {
        var first = await _h.Service.SnapshotAsync(BackupHarness.TenantId, BackupHarness.UserId, CancellationToken.None);
        var second = await _h.Service.SnapshotAsync(BackupHarness.TenantId, BackupHarness.UserId, CancellationToken.None);

        Assert.Equal("pre-restore-safety-20260615-103000.zip", first.Filename);
        Assert.Equal("pre-restore-safety-20260615-103000-2.zip", second.Filename);
        Assert.True(first.IsSafetySnapshot);
        Assert.True(first.IsCompleted);
    }

    [Fact]
    public async Task Delete_RemovesTheArchiveAndTheRecord()
    {
        var backup = await CompletedAsync($"{Guid.NewGuid():D}.zip", _h.Now);

        await _h.Service.DeleteAsync(backup, CancellationToken.None);

        Assert.Empty(_h.Backups.Items);
        Assert.Empty(_h.Files.Files);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _h.Service.DeleteAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ReadPlain_DecryptsAnEncryptedArchive_AndPassesAPlainOneThrough()
    {
        var encrypted = await CompletedAsync($"{Guid.NewGuid():D}.zip", _h.Now);
        var plain = await CompletedAsync($"{Guid.NewGuid():D}.zip", _h.Now);
        _h.Files.Files[encrypted.StoragePath] = _h.Protector.Encrypt([5, 6, 7]);
        _h.Files.Files[plain.StoragePath] = [8, 9];

        Assert.Equal(new byte[] { 5, 6, 7 }, await _h.Service.ReadPlainAsync(encrypted, CancellationToken.None));
        Assert.Equal(new byte[] { 8, 9 }, await _h.Service.ReadPlainAsync(plain, CancellationToken.None));
    }

    [Fact]
    public async Task ReadPlain_OfAMissingArchive_IsNull()
    {
        var backup = await CompletedAsync($"{Guid.NewGuid():D}.zip", _h.Now);
        _ = _h.Files.Files.Remove(backup.StoragePath);

        Assert.Null(await _h.Service.ReadPlainAsync(backup, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _h.Service.ReadPlainAsync(null!, CancellationToken.None));
    }

    [Fact]
    public void Unprotect_RefusesAnArchiveThatCannotBeDecrypted()
    {
        var damaged = "ENC:!"u8.ToArray();

        var exception = Assert.Throws<BusinessRuleViolationException>(() => _h.Service.Unprotect(damaged));

        Assert.Equal(BackupErrors.UnreadableArchive, exception.Code);
        _ = Assert.Throws<ArgumentNullException>(() => _h.Service.Unprotect(null!));
    }

    private async Task<TenantBackup> CompletedAsync(string filename, DateTime completedAt, string status = TenantBackupStatuses.Completed)
    {
        var backup = new TenantBackup(filename, BackupHarness.UserId);
        backup.AssignTenant(BackupHarness.TenantId);
        if (string.Equals(status, TenantBackupStatuses.Completed, StringComparison.Ordinal))
        {
            backup.MarkCompleted(3, completedAt);
        }
        else
        {
            backup.MarkFailed("x");
        }

        await _h.Backups.AddAsync(backup);
        _h.Files.Files[backup.StoragePath] = [1, 2, 3];
        return backup;
    }
}
