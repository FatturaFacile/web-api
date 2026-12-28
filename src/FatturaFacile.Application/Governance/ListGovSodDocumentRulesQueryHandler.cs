// <copyright file="ListGovSodDocumentRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ListGovSodDocumentRulesQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="documentRules">The rules.</param>
public sealed class ListGovSodDocumentRulesQueryHandler(GovernanceAccess access, IRepository<GovSodDocumentRule> documentRules) : IRequestHandler<ListGovSodDocumentRulesQuery, IReadOnlyList<GovSodDocumentRuleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<GovSodDocumentRuleDto>> Handle(ListGovSodDocumentRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<GovSodDocumentRuleDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var rows = await documentRules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return
        [
            .. GovSegregatedDocuments.All.Select(type => rows.FirstOrDefault(r => string.Equals(r.DocumentType, type, StringComparison.Ordinal)) is { } rule
                ? new GovSodDocumentRuleDto(type, rule.Severity, rule.IsActive, Configured: true)
                : new GovSodDocumentRuleDto(type, GovSodSeverities.Block, IsActive: false, Configured: false)),
        ];
    }
}
