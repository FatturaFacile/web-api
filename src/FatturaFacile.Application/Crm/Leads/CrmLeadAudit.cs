// <copyright file="CrmLeadAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Writes the CRM actions to the audit ledger.</summary>
/// <param name="ledger">The ledger.</param>
public sealed class CrmLeadAudit(IAuditLedger ledger)
{
    private const string Module = "CRM";

    /// <summary>Records an action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="resourceType">The type of the record.</param>
    /// <param name="id">The id of the record.</param>
    /// <param name="details">The values after the action; never secrets.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(string action, string resourceType, Guid id, IReadOnlyDictionary<string, object?>? details, CancellationToken cancellationToken) =>
        ledger.AppendAsync(new AppendAuditEntry(Module, action, resourceType, id.ToString("D", CultureInfo.InvariantCulture), After: details), cancellationToken);
}
