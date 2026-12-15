// <copyright file="BackupHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.TenantBackups;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.TenantBackups;

namespace FatturaFacile.UnitTests.Application.TenantBackups;

/// <summary>
/// The handlers of the backups: show, create, delete, download and restore.
/// </summary>
public sealed class BackupHandlerTests
{
    private readonly BackupHarness _h = new();

    [Fact]
    public async Task Get_ShowsTheBackup_AndRefusesAnUnknownOne()
    {
        var backup = await StoredAsync(TenantBackupStatuses.Completed);
        var handler = new GetTenantBackupQueryHandler(_h.Backups);

        var dto = await handler.Handle(new GetTenantBackupQuery(backup.Id), CancellationToken.None);

        Assert.Equal(backup.Id, dto.Id);
        Assert.Equal($"/api/v1/system/backups/{backup.Id}/download", dto.DownloadUrl);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetTenantBackupQuery(Guid.NewGuid()), CancellationToken.None));
        Assert.Equal(BackupErrors.NotFound, missing.Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Presenter_OnlyLinksTheDownloadOfACompletedBackup()
    {
        var pending = await StoredAsync(TenantBackupStatuses.Pending);

        var dto = TenantBackupPresenter.Present(pending);

        Assert.Null(dto.DownloadUrl);
        Assert.Equal(TenantBackupStatuses.Pending, dto.Status);
        Assert.Equal(BackupHarness.UserId, dto.RequestedBy);
        _ = Assert.Throws<ArgumentNullException>(() => TenantBackupPresenter.Present(null!));
    }

    [Fact]
    public async Task Create_BuildsTheArchiveInTheRequest_AndReturnsTheCompletedBackup()
    {
        var handler = new CreateTenantBackupCommandHandler(_h.Service, _h.TenantProvider.Object, _h.User.Object);

        var dto = await handler.Handle(new CreateTenantBackupCommand(), CancellationToken.None);

        Assert.Equal(TenantBackupStatuses.Completed, dto.Status);
        Assert.Equal(BackupHarness.UserId, dto.RequestedBy);
        Assert.Single(_h.Files.Files);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Create_WithoutATenant_IsUnauthenticated()
    {
        _ = _h.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var handler = new CreateTenantBackupCommandHandler(_h.Service, _h.TenantProvider.Object, _h.User.Object);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new CreateTenantBackupCommand(), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesACompletedBackup_AndRefusesOneThatIsBeingGenerated()
    {
        var done = await StoredAsync(TenantBackupStatuses.Completed);
        var running = await StoredAsync(TenantBackupStatuses.Processing);
        var handler = new DeleteTenantBackupCommandHandler(_h.Backups, _h.Service);

        _ = await handler.Handle(new DeleteTenantBackupCommand(done.Id), CancellationToken.None);
        var conflict = await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(new DeleteTenantBackupCommand(running.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteTenantBackupCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.DoesNotContain(done, _h.Backups.Items);
        Assert.Contains(running, _h.Backups.Items);
        Assert.Equal(BackupErrors.InProgress, conflict.Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Download_ReturnsThePlainZip_UnderATimestampedName()
    {
        var backup = await StoredAsync(TenantBackupStatuses.Completed);
        _h.Files.Files[backup.StoragePath] = _h.Protector.Encrypt([7, 7, 7]);
        var handler = new DownloadTenantBackupQueryHandler(_h.Backups, _h.Service);

        var file = await handler.Handle(new DownloadTenantBackupQuery(backup.Id), CancellationToken.None);

        Assert.Equal("backup-20260615-103000.zip", file.FileName);
        Assert.Equal(new byte[] { 7, 7, 7 }, file.Content.ToArray());
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Download_RefusesABackupThatIsNotCompleted_OneWhoseArchiveIsGone_AndAnUnknownOne()
    {
        var pending = await StoredAsync(TenantBackupStatuses.Pending);
        var gone = await StoredAsync(TenantBackupStatuses.Completed);
        _ = _h.Files.Files.Remove(gone.StoragePath);
        var handler = new DownloadTenantBackupQueryHandler(_h.Backups, _h.Service);

        var notReady = await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(new DownloadTenantBackupQuery(pending.Id), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DownloadTenantBackupQuery(gone.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DownloadTenantBackupQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(BackupErrors.NotReady, notReady.Code);
        Assert.Equal(BackupErrors.FileMissing, missing.Code);
    }

    [Fact]
    public async Task Restore_ReadsTheArchive_AndHandsItToTheRestoreService()
    {
        var backup = await StoredAsync(TenantBackupStatuses.Completed);
        var summary = new TenantRestoreSummary(3, 10, 0, 0, 0, null);
        _ = _h.Archive.Setup(a => a.RestoreAsync(BackupHarness.TenantId, It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>())).ReturnsAsync(summary);
        var handler = new RestoreTenantBackupCommandHandler(_h.Backups, _h.Service, _h.Restore, _h.TenantProvider.Object, _h.User.Object);

        var result = await handler.Handle(new RestoreTenantBackupCommand(backup.Id), CancellationToken.None);

        Assert.Equal(3, result.Tables);
        Assert.Equal(10, result.Rows);
        Assert.NotNull(result.SafetyBackupId);
        Assert.Contains(_h.Backups.Items, b => b.Id == result.SafetyBackupId && b.IsSafetySnapshot);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Restore_RefusesAnUnknownBackup_OneThatIsNotCompleted_AndOneWhoseArchiveIsGone()
    {
        var pending = await StoredAsync(TenantBackupStatuses.Pending);
        var gone = await StoredAsync(TenantBackupStatuses.Completed);
        _ = _h.Files.Files.Remove(gone.StoragePath);
        var handler = new RestoreTenantBackupCommandHandler(_h.Backups, _h.Service, _h.Restore, _h.TenantProvider.Object, _h.User.Object);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RestoreTenantBackupCommand(Guid.NewGuid()), CancellationToken.None));
        var conflict = await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(new RestoreTenantBackupCommand(pending.Id), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new RestoreTenantBackupCommand(gone.Id), CancellationToken.None));

        Assert.Equal(BackupErrors.NotRestorable, conflict.Code);
        Assert.Equal(BackupErrors.FileMissing, missing.Code);
    }

    [Fact]
    public async Task Restore_WithoutATenant_IsUnauthenticated()
    {
        var backup = await StoredAsync(TenantBackupStatuses.Completed);
        _ = _h.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var handler = new RestoreTenantBackupCommandHandler(_h.Backups, _h.Service, _h.Restore, _h.TenantProvider.Object, _h.User.Object);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new RestoreTenantBackupCommand(backup.Id), CancellationToken.None));
    }

    [Fact]
    public async Task RestoreUpload_DecryptsAnEncryptedUpload_AndRestoresIt()
    {
        var summary = new TenantRestoreSummary(1, 2, 0, 0, 0, null);
        _ = _h.Archive.Setup(a => a.RestoreAsync(BackupHarness.TenantId, It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>())).ReturnsAsync(summary);
        var handler = new RestoreUploadedBackupCommandHandler(_h.Service, _h.Restore, _h.TenantProvider.Object, _h.User.Object);

        var result = await handler.Handle(new RestoreUploadedBackupCommand(_h.Protector.Encrypt([4, 5])), CancellationToken.None);

        Assert.Equal(2, result.Rows);
        _h.Archive.Verify(a => a.InspectAsync(BackupHarness.TenantId, It.Is<ReadOnlyMemory<byte>>(m => m.ToArray().SequenceEqual(new byte[] { 4, 5 })), It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task RestoreUpload_WithoutATenant_IsUnauthenticated()
    {
        _ = _h.TenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var handler = new RestoreUploadedBackupCommandHandler(_h.Service, _h.Restore, _h.TenantProvider.Object, _h.User.Object);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => handler.Handle(new RestoreUploadedBackupCommand(new byte[] { 1 }), CancellationToken.None));
    }

    [Fact]
    public void RestoreUploadValidator_RequiresAZipOfAtMost25Megabytes()
    {
        var validator = new RestoreUploadedBackupCommandValidator();

        Assert.True(validator.Validate(new RestoreUploadedBackupCommand(new byte[] { 1 })).IsValid);
        Assert.True(validator.Validate(new RestoreUploadedBackupCommand(new byte[RestoreUploadedBackupCommandValidator.MaxFileBytes])).IsValid);
        var none = validator.Validate(new RestoreUploadedBackupCommand(null));
        var empty = validator.Validate(new RestoreUploadedBackupCommand(Array.Empty<byte>()));
        var large = validator.Validate(new RestoreUploadedBackupCommand(new byte[RestoreUploadedBackupCommandValidator.MaxFileBytes + 1]));
        Assert.All([none, empty, large], r => Assert.Equal("file", Assert.Single(r.Errors).PropertyName));
    }

    [Fact]
    public async Task Restore_PutsTheTenantInMaintenanceOnlyWhileItRuns()
    {
        var inMaintenanceDuringRestore = false;
        _ = _h.Archive.Setup(a => a.RestoreAsync(BackupHarness.TenantId, It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()))
            .Callback(() => inMaintenanceDuringRestore = _h.Tenant.IsMaintenance)
            .ReturnsAsync(new TenantRestoreSummary(0, 0, 0, 0, 0, null));

        _ = await _h.Restore.RestoreAsync(BackupHarness.TenantId, BackupHarness.UserId, [1], CancellationToken.None);

        Assert.True(inMaintenanceDuringRestore);
        Assert.False(_h.Tenant.IsMaintenance);
    }

    [Fact]
    public async Task Restore_LiftsTheMaintenanceWhenTheRestoreFails()
    {
        _ = _h.Archive.Setup(a => a.RestoreAsync(BackupHarness.TenantId, It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("constraint"));

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => _h.Restore.RestoreAsync(BackupHarness.TenantId, null, [1], CancellationToken.None));

        Assert.False(_h.Tenant.IsMaintenance);
    }

    [Fact]
    public async Task Restore_OfAnInvalidArchive_ChangesNothingAndTakesNoSnapshot()
    {
        _ = _h.Archive.Setup(a => a.InspectAsync(BackupHarness.TenantId, It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(BackupErrors.BadChecksum());

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _h.Restore.RestoreAsync(BackupHarness.TenantId, null, [1], CancellationToken.None));

        Assert.Empty(_h.Backups.Items);
        _h.Archive.Verify(a => a.RestoreAsync(It.IsAny<Guid>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Restore_RefusesWhenTheSafetySnapshotFails()
    {
        _ = _h.Archive.Setup(a => a.CreateAsync(BackupHarness.TenantId, It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("no space"));

        var exception = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _h.Restore.RestoreAsync(BackupHarness.TenantId, null, [1], CancellationToken.None));

        Assert.Equal(BackupErrors.SnapshotFailed, exception.Code);
        _h.Archive.Verify(a => a.RestoreAsync(It.IsAny<Guid>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.False(_h.Tenant.IsMaintenance);
    }

    [Fact]
    public async Task Restore_OfATenantThatCannotBeFound_StillRestores()
    {
        _ = _h.Tenants.Setup(t => t.GetByIdAsync(BackupHarness.TenantId, It.IsAny<CancellationToken>())).ReturnsAsync((FatturaFacile.Domain.Platform.Tenant?)null);
        _ = _h.Archive.Setup(a => a.RestoreAsync(BackupHarness.TenantId, It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TenantRestoreSummary(1, 1, 0, 0, 0, null));

        var summary = await _h.Restore.RestoreAsync(BackupHarness.TenantId, null, [1], CancellationToken.None);

        Assert.Equal(1, summary.Tables);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _h.Restore.RestoreAsync(BackupHarness.TenantId, null, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Status_IsNeverWithoutABackup_AndFailingWhenOnlyFailuresExist()
    {
        var handler = new GetBackupStatusQueryHandler(_h.Backups, _h.Clock.Object, Microsoft.Extensions.Options.Options.Create(_h.Settings));

        var never = await handler.Handle(new GetBackupStatusQuery(), CancellationToken.None);
        _ = await StoredAsync(TenantBackupStatuses.Failed);
        var failing = await handler.Handle(new GetBackupStatusQuery(), CancellationToken.None);

        Assert.Equal(GetBackupStatusQueryHandler.Never, never.State);
        Assert.Null(never.AgeHours);
        Assert.Equal(GetBackupStatusQueryHandler.Failing, failing.State);
        Assert.Equal("boom", failing.LastError);
        Assert.NotNull(failing.LastFailedAt);
        Assert.Equal(24, failing.RpoHours);
        Assert.Equal(240, failing.RtoMinutes);
        Assert.Equal(7, failing.Retention);
        Assert.True(failing.Encrypted);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Status_IsOkWhenFresh_StaleWhenOlderThanTheObjective_AndFailingWhenAFailureFollows()
    {
        var handler = new GetBackupStatusQueryHandler(_h.Backups, _h.Clock.Object, Microsoft.Extensions.Options.Options.Create(_h.Settings));
        var completed = await StoredAsync(TenantBackupStatuses.Completed);
        _ = await StoredAsync(TenantBackupStatuses.Pending);
        _ = await StoredAsync(TenantBackupStatuses.Processing);

        _h.Now = completed.CompletedAt!.Value.AddHours(5);
        var ok = await handler.Handle(new GetBackupStatusQuery(), CancellationToken.None);
        _h.Now = completed.CompletedAt.Value.AddHours(30);
        var stale = await handler.Handle(new GetBackupStatusQuery(), CancellationToken.None);

        Assert.Equal(GetBackupStatusQueryHandler.Ok, ok.State);
        Assert.Equal(5, ok.AgeHours);
        Assert.Equal(2, ok.Pending);
        Assert.Equal(1, ok.CompletedCount);
        Assert.Equal(3L, ok.LastCompletedSizeBytes);
        Assert.Equal(GetBackupStatusQueryHandler.Stale, stale.State);
        Assert.Equal(30, stale.AgeHours);
    }

    [Fact]
    public async Task Status_IsFailingWhenAFailureFollowsTheLastSuccess()
    {
        var handler = new GetBackupStatusQueryHandler(_h.Backups, _h.Clock.Object, Microsoft.Extensions.Options.Options.Create(_h.Settings));
        var completed = new TenantBackup($"{Guid.NewGuid():D}.zip", null);
        completed.StampCreated(_h.Now.AddHours(-3), null);
        completed.MarkCompleted(1, _h.Now.AddHours(-2));
        var failed = new TenantBackup($"{Guid.NewGuid():D}.zip", null);
        failed.StampCreated(_h.Now.AddHours(-1), null);
        failed.MarkFailed("late");
        await _h.Backups.AddAsync(completed);
        await _h.Backups.AddAsync(failed);

        var status = await handler.Handle(new GetBackupStatusQuery(), CancellationToken.None);

        Assert.Equal(GetBackupStatusQueryHandler.Failing, status.State);
        Assert.Equal("late", status.LastError);
    }

    [Fact]
    public void MarkFailed_CutsALongMessage_AndRefusesNull()
    {
        var backup = new TenantBackup("x.zip", null);

        backup.MarkFailed(new string('a', 1500));

        Assert.Equal(1000, backup.ErrorMessage!.Length);
        _ = Assert.Throws<ArgumentNullException>(() => backup.MarkFailed(null!));
    }

    private async Task<TenantBackup> StoredAsync(string status)
    {
        var backup = new TenantBackup($"{Guid.NewGuid():D}.zip", BackupHarness.UserId);
        backup.AssignTenant(BackupHarness.TenantId);
        backup.StampCreated(_h.Now, by: null);
        if (string.Equals(status, TenantBackupStatuses.Completed, StringComparison.Ordinal))
        {
            backup.MarkCompleted(3, _h.Now);
            _h.Files.Files[backup.StoragePath] = [1, 2, 3];
        }
        else if (string.Equals(status, TenantBackupStatuses.Failed, StringComparison.Ordinal))
        {
            backup.MarkFailed("boom");
        }
        else if (string.Equals(status, TenantBackupStatuses.Processing, StringComparison.Ordinal))
        {
            backup.MarkProcessing();
        }

        await _h.Backups.AddAsync(backup);
        return backup;
    }
}
