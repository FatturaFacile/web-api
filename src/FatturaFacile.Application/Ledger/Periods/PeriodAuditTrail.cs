// <copyright file="PeriodAuditTrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Writes the changes of periods and years to the hash-chained audit ledger, which records the actor and the instant.
/// </summary>
/// <param name="ledger">The audit ledger.</param>
public sealed class PeriodAuditTrail(IAuditLedger ledger)
{
    /// <summary>
    /// The module of the audit entries.
    /// </summary>
    public const string Module = "general_ledger";

    /// <summary>
    /// The resource type of a period.
    /// </summary>
    public const string PeriodResource = "fiscal_period";

    /// <summary>
    /// The resource type of a fiscal year.
    /// </summary>
    public const string YearResource = "fiscal_year";

    /// <summary>
    /// Records a change.
    /// </summary>
    /// <param name="action">The action, as "period.reopen".</param>
    /// <param name="resourceType">The resource type.</param>
    /// <param name="resourceId">The resource.</param>
    /// <param name="previousStatus">The status before, if any.</param>
    /// <param name="status">The status after.</param>
    /// <param name="reason">The reason, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entry is added to the unit of work.</returns>
    public Task RecordAsync(string action, string resourceType, Guid resourceId, string? previousStatus, string status, string? reason, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceType);
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        var after = new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status };
        if (reason is not null)
        {
            after["reason"] = reason;
        }

        var before = previousStatus is null ? null : new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = previousStatus };
        return ledger.AppendAsync(
            new AppendAuditEntry(Module, action, resourceType, resourceId.ToString("D", CultureInfo.InvariantCulture), before, after),
            cancellationToken);
    }
}
