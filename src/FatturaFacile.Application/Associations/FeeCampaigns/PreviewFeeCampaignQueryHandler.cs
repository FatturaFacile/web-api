// <copyright file="PreviewFeeCampaignQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Handles <see cref="PreviewFeeCampaignQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="types">The membership types.</param>
/// <param name="planner">The planner.</param>
public sealed class PreviewFeeCampaignQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMembershipType> types,
    FeeCampaignPlanner planner)
    : IRequestHandler<PreviewFeeCampaignQuery, FeeCampaignPreviewDto>
{
    /// <inheritdoc/>
    public Task<FeeCampaignPreviewDto> Handle(PreviewFeeCampaignQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FeeCampaignPreviewDto> HandleCoreAsync(PreviewFeeCampaignQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        await FeeCampaignReferences.EnsureTypesAsync(types, request.MembershipTypeIds, cancellationToken).ConfigureAwait(false);
        var rows = await planner.RowsAsync(request.FiscalYear!.Value, request.DueDate!.Value, request.MembershipTypeIds, cancellationToken).ConfigureAwait(false);
        return new FeeCampaignPreviewDto(rows, rows.Count, rows.Sum(r => r.FinalAmount));
    }
}
