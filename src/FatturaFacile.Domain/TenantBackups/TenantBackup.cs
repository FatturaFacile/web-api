// <copyright file="TenantBackup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TenantBackups;

/// <summary>
/// One backup archive of a tenant: its state, and the name of the stored archive once completed (table "tenant_backups").
/// </summary>
/// <param name="filename">The name of the archive in the backup storage.</param>
/// <param name="userId">The user who asked for the backup, when known.</param>
public sealed class TenantBackup(string filename, Guid? userId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The file name prefix of the safety snapshots taken before a restore.</summary>
    public const string SafetyPrefix = "pre-restore-safety-";

    private const int MaxErrorLength = 1000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the user who asked for the backup.</summary>
    public Guid? UserId { get; } = userId;

    /// <summary>Gets the name of the archive in the backup storage.</summary>
    public string Filename { get; } = filename;

    /// <summary>Gets the state of the backup, see <see cref="TenantBackupStatuses"/>.</summary>
    public string Status { get; private set; } = TenantBackupStatuses.Pending;

    /// <summary>Gets the size of the stored archive in bytes.</summary>
    public long? FileSizeBytes { get; private set; }

    /// <summary>Gets the reason the backup failed.</summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>Gets when the backup completed.</summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>Gets a value indicating whether the backup completed and its archive can be used.</summary>
    public bool IsCompleted => string.Equals(Status, TenantBackupStatuses.Completed, StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether this is a safety snapshot taken before a restore.</summary>
    public bool IsSafetySnapshot => Filename.StartsWith(SafetyPrefix, StringComparison.Ordinal);

    /// <summary>Gets the location of the archive in the backup storage.</summary>
    public string StoragePath => $"{TenantId:D}/{Filename}";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Marks the backup as being generated.</summary>
    public void MarkProcessing()
    {
        Status = TenantBackupStatuses.Processing;
        ErrorMessage = null;
    }

    /// <summary>Marks the backup as completed.</summary>
    /// <param name="sizeBytes">The size of the stored archive.</param>
    /// <param name="at">When it completed.</param>
    public void MarkCompleted(long sizeBytes, DateTime at)
    {
        Status = TenantBackupStatuses.Completed;
        FileSizeBytes = sizeBytes;
        CompletedAt = at;
        ErrorMessage = null;
    }

    /// <summary>Marks the backup as failed.</summary>
    /// <param name="error">The reason (cut at 1000 characters).</param>
    public void MarkFailed(string error)
    {
        ArgumentNullException.ThrowIfNull(error);
        Status = TenantBackupStatuses.Failed;
        ErrorMessage = error.Length > MaxErrorLength ? error[..MaxErrorLength] : error;
    }
}
