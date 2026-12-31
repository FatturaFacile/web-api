// <copyright file="GovernanceDocumentSegregation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>
/// Per-document segregation of duties: a configured and active blocking rule refuses the approval by somebody who
/// prepared the document, a warning rule records it and lets it through. Without a rule nothing is checked here.
/// </summary>
/// <param name="documentRules">The rules.</param>
/// <param name="ledger">The audit ledger.</param>
public sealed class GovernanceDocumentSegregation(IRepository<GovSodDocumentRule> documentRules, GovernanceLedger ledger)
{
    /// <summary>Checks the person who approves against the people who prepared the document.</summary>
    /// <param name="documentType">The kind of document.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="actorId">Who approves.</param>
    /// <param name="preparerIds">Who created, submitted or calculated it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The actor prepared the document and the rule blocks.</exception>
    public Task EnsureDifferentPeopleAsync(string documentType, Guid documentId, Guid? actorId, IReadOnlyCollection<Guid?> preparerIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documentType);
        ArgumentNullException.ThrowIfNull(preparerIds);
        return EnsureCoreAsync(documentType, documentId, actorId, preparerIds, cancellationToken);
    }

    private async Task EnsureCoreAsync(string documentType, Guid documentId, Guid? actorId, IReadOnlyCollection<Guid?> preparerIds, CancellationToken cancellationToken)
    {
        if (actorId is not { } actor || !preparerIds.Contains(actor))
        {
            return;
        }

        var found = await documentRules.ListAsync(r => r.DocumentType == documentType && r.IsActive, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return;
        }

        if (!string.Equals(found[0].Severity, GovSodSeverities.Warn, StringComparison.Ordinal))
        {
            throw GovernanceErrors.SodDocumentConflict(documentType);
        }

        await ledger.RecordAsync(
            "GOV_SOD_DOCUMENT_WARNED",
            nameof(GovSodDocumentRule),
            found[0].Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["document_type"] = documentType, ["document_id"] = documentId, ["user_id"] = actor },
            cancellationToken).ConfigureAwait(false);
    }
}
