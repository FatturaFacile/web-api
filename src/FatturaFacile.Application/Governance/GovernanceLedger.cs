// <copyright file="GovernanceLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.Application.Governance;

/// <summary>The events of governance on the audit ledger; payloads hold ids, statuses and counts, never free text.</summary>
/// <param name="ledger">The audit ledger.</param>
public sealed class GovernanceLedger(IAuditLedger ledger)
{
    /// <summary>Adds an event to the unit of work.</summary>
    /// <param name="action">The action.</param>
    /// <param name="resourceType">The type of the record.</param>
    /// <param name="resourceId">The record.</param>
    /// <param name="details">The details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(string action, string resourceType, Guid resourceId, IReadOnlyDictionary<string, object?>? details, CancellationToken cancellationToken) =>
        ledger.AppendAsync(new AppendAuditEntry(GovernanceModule.LedgerCode, action, resourceType, resourceId.ToString(), After: details), cancellationToken);
}
