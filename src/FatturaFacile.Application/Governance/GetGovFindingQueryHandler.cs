// <copyright file="GetGovFindingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="GetGovFindingQuery"/>.</summary>
/// <param name="rules">The finding rules.</param>
/// <param name="actionRules">The action rules.</param>
/// <param name="actions">The actions.</param>
public sealed class GetGovFindingQueryHandler(GovernanceFindings rules, GovernanceActions actionRules, IRepository<GovAction> actions) : IRequestHandler<GetGovFindingQuery, GovFindingDto>
{
    /// <inheritdoc/>
    public Task<GovFindingDto> Handle(GetGovFindingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovFindingDto> HandleCoreAsync(GetGovFindingQuery request, CancellationToken cancellationToken)
    {
        var finding = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await actions.ListAsync(a => a.FindingId == finding.Id, cancellationToken).ConfigureAwait(false);
        var presented = await actionRules.PresentAsync([.. rows.OrderBy(a => a.DueDate).ThenBy(a => a.Code, StringComparer.Ordinal)], cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(finding, cancellationToken).ConfigureAwait(false) with { Actions = presented };
    }
}
