// <copyright file="RecycleBinAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>Builds the audit entries of the recycle bin.</summary>
public static class RecycleBinAudit
{
    /// <summary>A record was restored.</summary>
    public const string Restored = "RECYCLE_BIN_RESTORE";

    /// <summary>A record was destroyed.</summary>
    public const string Purged = "RECYCLE_BIN_PURGE";

    /// <summary>Builds an entry.</summary>
    /// <param name="action">The action.</param>
    /// <param name="type">The type.</param>
    /// <param name="record">The record.</param>
    /// <returns>The entry.</returns>
    public static AppendAuditEntry Entry(string action, string type, RecycleBinEntry record)
    {
        ArgumentNullException.ThrowIfNull(record);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = type, ["label"] = record.Label };
        var purged = string.Equals(action, Purged, StringComparison.Ordinal);
        return new AppendAuditEntry("platform", action, type, record.Id.ToString("D"), Before: purged ? details : null, After: purged ? null : details);
    }
}
