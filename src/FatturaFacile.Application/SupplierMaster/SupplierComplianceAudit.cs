// <copyright file="SupplierComplianceAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Writes the supplier master events to the audit ledger of the tenant.</summary>
/// <param name="ledger">The ledger.</param>
public sealed class SupplierComplianceAudit(IAuditLedger ledger)
{
    /// <summary>Adds an entry to the unit of work.</summary>
    /// <param name="action">The action.</param>
    /// <param name="resourceType">The record type.</param>
    /// <param name="resourceId">The record.</param>
    /// <param name="after">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(string action, string resourceType, Guid resourceId, IReadOnlyDictionary<string, object?> after, CancellationToken cancellationToken) =>
        ledger.AppendAsync(
            new AppendAuditEntry(SupplierMasterRules.AuditModule, action, resourceType, resourceId.ToString(), After: after),
            cancellationToken);
}
