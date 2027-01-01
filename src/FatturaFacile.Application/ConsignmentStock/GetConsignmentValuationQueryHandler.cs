// <copyright file="GetConsignmentValuationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="GetConsignmentValuationQuery"/>.
/// </summary>
/// <param name="valuer">The valuer.</param>
/// <param name="views">The views.</param>
/// <param name="documents">The documents.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenantProvider.</param>
public sealed class GetConsignmentValuationQueryHandler(
    ConsignmentValuer valuer,
    ConsignmentViews views,
    ConsignmentDocumentGenerator documents,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
    : IRequestHandler<GetConsignmentValuationQuery, ConsignmentValuationDto>
{
    /// <inheritdoc/>
    public Task<ConsignmentValuationDto> Handle(GetConsignmentValuationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsignmentValuationDto> HandleCoreAsync(GetConsignmentValuationQuery request, CancellationToken cancellationToken)
    {
        var open = await valuer.OpenAsync(cancellationToken).ConfigureAwait(false);
        var items = await views.ProductsAsync(open.Select(o => o.Lot.ProductId), cancellationToken).ConfigureAwait(false);
        var partners = await views.PartnersAsync(open.Select(o => o.Agreement.PartnerId), cancellationToken).ConfigureAwait(false);
        var lines = open
            .GroupBy(o => (AgreementId: o.Agreement.Id, o.Lot.ProductId))
            .Select(g =>
            {
                var agreement = g.First().Agreement;
                var product = items.GetValueOrDefault(g.Key.ProductId);
                var value = g.Sum(o => Math.Round(o.Lot.RemainingQuantity * ConsignmentValuer.UnitValue(o.Lot, product, agreement.Direction), 2, MidpointRounding.AwayFromZero));
                return new ConsignmentValuationLineDto(
                    agreement.Id,
                    ConsignmentViews.NameOf(partners.GetValueOrDefault(agreement.PartnerId)),
                    agreement.Direction,
                    g.Key.ProductId,
                    product?.Name,
                    g.Sum(o => o.Lot.RemainingQuantity),
                    ConsignmentValuer.UnitValue(g.First().Lot, product, agreement.Direction),
                    value,
                    ConsignmentRules.IsOutbound(agreement.Direction) ? "balance_sheet" : "insurance_only");
            })
            .ToList();
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var jurisdiction = ConsignmentRules.JurisdictionFor(tenant?.Country);
        return new ConsignmentValuationDto(
            await documents.CurrencyAsync(cancellationToken).ConfigureAwait(false),
            new ConsignmentOwnStockDto(lines.Where(l => ConsignmentRules.IsOutbound(l.Direction)).Sum(l => l.Value)),
            new ConsignmentThirdPartyStockDto(lines.Where(l => !ConsignmentRules.IsOutbound(l.Direction)).Sum(l => l.Value)),
            lines,
            "CONSIGNMENT.LEGAL." + jurisdiction + ".VALUATION");
    }
}
