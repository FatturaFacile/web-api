// <copyright file="BackupOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// The settings of the tenant backups (Laravel "config/backup.php"), section "Backup".
/// </summary>
public sealed class BackupOptions
{
    /// <summary>The name of the configuration section.</summary>
    public const string SectionName = "Backup";

    /// <summary>Gets or sets the directory that receives the archives ("App_Data/backups" under the application directory when empty).</summary>
    public string? Directory { get; set; }

    /// <summary>Gets or sets how many completed backups are kept per tenant (Laravel "BACKUP_RETENTION").</summary>
    public int Retention { get; set; } = 7;

    /// <summary>Gets or sets how many safety snapshots taken before a restore are kept per tenant (Laravel "BACKUP_SAFETY_RETENTION").</summary>
    public int SafetyRetention { get; set; } = 3;

    /// <summary>Gets or sets the recovery point objective in hours (Laravel "BACKUP_RPO_HOURS").</summary>
    public int RpoHours { get; set; } = 24;

    /// <summary>Gets or sets the recovery time objective in minutes (Laravel "BACKUP_RTO_MINUTES").</summary>
    public int RtoMinutes { get; set; } = 240;

    /// <summary>Gets or sets a value indicating whether the stored archives are encrypted (Laravel "BACKUP_ENCRYPTION_ENABLED").</summary>
    public bool EncryptionEnabled { get; set; } = true;
}
