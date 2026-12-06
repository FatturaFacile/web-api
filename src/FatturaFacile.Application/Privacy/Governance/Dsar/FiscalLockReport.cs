// <copyright file="FiscalLockReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// The records of a data subject that a statutory retention duty (the ten year fiscal archive) protects from erasure.
/// </summary>
/// <param name="Records">The protected records.</param>
public sealed record FiscalLockReport(IReadOnlyList<FiscalLockRecord> Records)
{
    /// <summary>
    /// Gets a report without protected records.
    /// </summary>
    public static FiscalLockReport None { get; } = new([]);

    /// <summary>
    /// Gets a value indicating whether any record is protected.
    /// </summary>
    public bool IsLocked => Records.Count > 0;

    /// <summary>
    /// Gets the number of protected rows.
    /// </summary>
    public int ProtectedRowCount => Records.Sum(r => r.Rows);

    /// <summary>
    /// Gets the last day of the longest retention period.
    /// </summary>
    public DateOnly? RetentionEndsAt => Records.Count == 0 ? null : Records.Max(r => r.RetentionEndsAt);
}
