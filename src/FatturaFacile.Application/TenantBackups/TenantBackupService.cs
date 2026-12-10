// <copyright file="TenantBackupService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TenantBackups;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Creates the backups of a tenant, stores their archives and keeps only the most recent ones (Laravel "TenantBackupService").
/// </summary>
/// <param name="backups">The backups.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="archive">The tenant data archive.</param>
/// <param name="protector">The archive protector.</param>
/// <param name="files">The archive storage.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The backup settings.</param>
public sealed class TenantBackupService(
    IRepository<TenantBackup> backups,
    IUnitOfWork unitOfWork,
    ITenantDataArchive archive,
    IBackupArchiveProtector protector,
    IBackupFileStore files,
    IDateTimeProvider clock,
    IOptions<BackupOptions> options)
{
    /// <summary>Registers a pending backup of the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="userId">The user who asked for it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pending backup.</returns>
    public Task<TenantBackup> CreateAsync(Guid tenantId, Guid? userId, CancellationToken cancellationToken) =>
        RegisterAsync(tenantId, userId, safetyName: null, cancellationToken);

    /// <summary>
    /// Takes a safety snapshot of the tenant right before a restore ("pre-restore-safety-{timestamp}.zip"), so a wrong archive can be
    /// rolled back.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="userId">The user who asked for the restore.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot, completed or failed.</returns>
    public async Task<TenantBackup> SnapshotAsync(Guid tenantId, Guid? userId, CancellationToken cancellationToken)
    {
        var stamp = clock.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        var name = TenantBackup.SafetyPrefix + stamp;
        var all = await backups.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var taken = all.Count(b => b.Filename.StartsWith(name, StringComparison.Ordinal));
        var filename = taken == 0 ? $"{name}.zip" : string.Create(CultureInfo.InvariantCulture, $"{name}-{taken + 1}.zip");
        var snapshot = await RegisterAsync(tenantId, userId, filename, cancellationToken).ConfigureAwait(false);
        await GenerateAsync(snapshot, tenantId, cancellationToken).ConfigureAwait(false);
        return snapshot;
    }

    /// <summary>
    /// Builds, encrypts and stores the archive of a pending backup. A failure is recorded on the backup, never thrown.
    /// </summary>
    /// <param name="backup">The pending backup.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the backup is completed or failed.</returns>
    public Task GenerateAsync(TenantBackup backup, Guid tenantId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(backup);
        return GenerateCoreAsync(backup, tenantId, cancellationToken);
    }

    /// <summary>
    /// Keeps only the most recent completed backups of the tenant; older archives are removed from the storage and the database. The
    /// safety snapshots taken before restores have their own, smaller limit.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of backups removed.</returns>
    public async Task<int> ApplyRetentionAsync(CancellationToken cancellationToken)
    {
        var completed = await backups.ListAsync(b => b.Status == TenantBackupStatuses.Completed, cancellationToken).ConfigureAwait(false);
        var newestFirst = completed
            .OrderByDescending(b => b.CompletedAt)
            .ThenByDescending(b => b.CreatedAt)
            .ThenByDescending(b => b.Id)
            .ToList();
        var obsolete = newestFirst.Where(b => !b.IsSafetySnapshot).Skip(Math.Max(1, options.Value.Retention))
            .Concat(newestFirst.Where(b => b.IsSafetySnapshot).Skip(Math.Max(1, options.Value.SafetyRetention)))
            .ToList();
        foreach (var backup in obsolete)
        {
            await DeleteAsync(backup, cancellationToken).ConfigureAwait(false);
        }

        return obsolete.Count;
    }

    /// <summary>Removes the archive from the storage and the record from the database.</summary>
    /// <param name="backup">The backup.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the backup is removed.</returns>
    public Task DeleteAsync(TenantBackup backup, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(backup);
        return DeleteCoreAsync(backup, cancellationToken);
    }

    /// <summary>Reads the stored archive of a backup as the plain, restorable ZIP.</summary>
    /// <param name="backup">The backup.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plain ZIP, or <see langword="null"/> when the archive is gone from the storage.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The archive cannot be decrypted.</exception>
    public Task<byte[]?> ReadPlainAsync(TenantBackup backup, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(backup);
        return ReadPlainCoreAsync(backup, cancellationToken);
    }

    /// <summary>Turns an uploaded or stored archive into the plain ZIP: an encrypted archive is decrypted, a plain one passes through.</summary>
    /// <param name="content">The archive.</param>
    /// <returns>The plain ZIP.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The archive cannot be decrypted.</exception>
    public byte[] Unprotect(byte[] content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return protector.IsEncrypted(content)
            ? protector.Decrypt(content) ?? throw BackupErrors.Unreadable()
            : content;
    }

    private async Task GenerateCoreAsync(TenantBackup backup, Guid tenantId, CancellationToken cancellationToken)
    {
        backup.MarkProcessing();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var path = backup.StoragePath;
        try
        {
            var plain = await archive.CreateAsync(tenantId, cancellationToken).ConfigureAwait(false);
            var stored = options.Value.EncryptionEnabled ? protector.Encrypt(plain) : plain;
            await files.SaveAsync(path, stored, cancellationToken).ConfigureAwait(false);
            backup.MarkCompleted(stored.Length, clock.UtcNow);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            await files.DeleteAsync(path, cancellationToken).ConfigureAwait(false);
            backup.MarkFailed(exception.Message);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (backup.IsCompleted)
        {
            _ = await ApplyRetentionAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task DeleteCoreAsync(TenantBackup backup, CancellationToken cancellationToken)
    {
        await files.DeleteAsync(backup.StoragePath, cancellationToken).ConfigureAwait(false);
        backups.Remove(backup);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<byte[]?> ReadPlainCoreAsync(TenantBackup backup, CancellationToken cancellationToken)
    {
        var stored = await files.ReadAsync(backup.StoragePath, cancellationToken).ConfigureAwait(false);
        return stored is null ? null : Unprotect(stored);
    }

    private async Task<TenantBackup> RegisterAsync(Guid tenantId, Guid? userId, string? safetyName, CancellationToken cancellationToken)
    {
        var filename = safetyName ?? $"{Guid.CreateVersion7():D}.zip";
        var backup = new TenantBackup(filename, userId);
        backup.AssignTenant(tenantId);
        await backups.AddAsync(backup, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return backup;
    }
}
