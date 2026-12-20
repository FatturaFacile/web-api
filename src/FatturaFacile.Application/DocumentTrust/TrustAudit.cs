// <copyright file="TrustAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Writes what happens in the preservation archive in the audit ledger.</summary>
/// <param name="ledger">The audit ledger.</param>
public sealed class TrustAudit(IAuditLedger ledger)
{
    /// <summary>The module code of the entries.</summary>
    public const string ModuleCode = "DOCUMENT_TRUST";

    /// <summary>A document was handed to the preservation.</summary>
    public const string Preserved = "PRESERVATION_DOCUMENT_PRESERVED";

    /// <summary>A disposal was proposed.</summary>
    public const string DisposalProposed = "PRESERVATION_DISPOSAL_PROPOSED";

    /// <summary>A disposal was approved.</summary>
    public const string DisposalApproved = "PRESERVATION_DISPOSAL_APPROVED";

    /// <summary>A disposal was rejected.</summary>
    public const string DisposalRejected = "PRESERVATION_DISPOSAL_REJECTED";

    /// <summary>A disposal was executed.</summary>
    public const string DisposalExecuted = "PRESERVATION_DISPOSAL_EXECUTED";

    /// <summary>Records an event of a preserved document.</summary>
    /// <param name="action">The action.</param>
    /// <param name="record">The record.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendRecordAsync(string action, PreservationRecord record, IReadOnlyDictionary<string, object?> after, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, nameof(PreservationRecord), record.Id.ToString("D"), Before: null, after), cancellationToken);
    }

    /// <summary>Records an event of a disposal proposal.</summary>
    /// <param name="action">The action.</param>
    /// <param name="proposal">The proposal.</param>
    /// <param name="before">The values before the change.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendProposalAsync(
        string action,
        PreservationDisposalProposal proposal,
        IReadOnlyDictionary<string, object?>? before,
        IReadOnlyDictionary<string, object?>? after,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, nameof(PreservationDisposalProposal), proposal.Id.ToString("D"), before, after), cancellationToken);
    }
}
