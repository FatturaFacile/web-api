// <copyright file="TenantBackupStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TenantBackups;

/// <summary>
/// The states of a tenant backup (Laravel "TenantBackup" constants).
/// </summary>
public static class TenantBackupStatuses
{
    /// <summary>The value "pending".</summary>
    public const string Pending = "pending";

    /// <summary>The value "processing".</summary>
    public const string Processing = "processing";

    /// <summary>The value "completed".</summary>
    public const string Completed = "completed";

    /// <summary>The value "failed".</summary>
    public const string Failed = "failed";
}
