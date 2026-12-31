// <copyright file="GetFeeNoticesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Handles <see cref="GetFeeNoticesQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="items">The items.</param>
/// <param name="document">The notices.</param>
public sealed class GetFeeNoticesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeCampaign> campaigns,
    IRepository<AssociationFeeCampaignItem> items,
    FeeNoticeDocument document)
    : IRequestHandler<GetFeeNoticesQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(GetFeeNoticesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(GetFeeNoticesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var campaign = await FeeCampaignLookup.RequireAsync(campaigns, request.CampaignId, cancellationToken).ConfigureAwait(false);
        var rows = await items.ListAsync(i => i.CampaignId == campaign.Id, cancellationToken).ConfigureAwait(false);
        if (request.ItemId is { } itemId && !rows.Any(i => i.Id == itemId))
        {
            throw AssociationErrors.NotFound("Fee campaign item not found.");
        }

        var billed = rows
            .Where(i => string.Equals(i.Status, AssociationFeeCampaignItem.InvoicedStatus, StringComparison.Ordinal) && (request.ItemId is null || i.Id == request.ItemId))
            .OrderBy(i => i.Id)
            .ToList();
        var content = await document.WriteAsync(campaign, billed, cancellationToken).ConfigureAwait(false);
        var name = request.ItemId is { } only ? $"fee-notice-{only:D}.pdf" : string.Create(CultureInfo.InvariantCulture, $"fee-notices-{campaign.FiscalYear}.pdf");
        return new AssociationFileDto(content, "application/pdf", name);
    }
}
