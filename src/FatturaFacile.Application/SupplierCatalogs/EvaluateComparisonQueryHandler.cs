// <copyright file="EvaluateComparisonQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Handles <see cref="EvaluateComparisonQuery"/>.</summary>
/// <param name="materials">Collects the materials.</param>
/// <param name="finder">Finds the offers.</param>
/// <param name="duties">Adds the customs duties.</param>
/// <param name="data">The tables.</param>
/// <param name="tenants">The active company.</param>
public sealed class EvaluateComparisonQueryHandler(
    ComparisonMaterials materials,
    ComparisonOfferFinder finder,
    OriginDutyResolver duties,
    ComparisonRepositories data,
    ITenantProvider tenants) : IRequestHandler<EvaluateComparisonQuery, ComparisonResultDto>
{
    /// <inheritdoc/>
    public Task<ComparisonResultDto> Handle(EvaluateComparisonQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return EvaluateAsync(request.Input, cancellationToken);
    }

    private async Task<ComparisonResultDto> EvaluateAsync(EvaluateComparisonInput input, CancellationToken cancellationToken)
    {
        var tenant = tenants.TenantId is { } id ? await data.Tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var baseCurrency = tenant?.DefaultCurrency ?? "EUR";
        var wanted = await materials.CollectAsync(input, cancellationToken).ConfigureAwait(false);
        var warnings = new HashSet<string>(StringComparer.Ordinal);
        var lines = new List<ComparisonLineDto>();
        var unmatched = new List<string>();
        foreach (var material in wanted)
        {
            var found = await finder.FindAsync(material, baseCurrency, warnings, cancellationToken).ConfigureAwait(false);
            var enriched = await duties.EnrichAsync(found, tenant?.Country, cancellationToken).ConfigureAwait(false);
            var offers = enriched.Select(o => BestBuyEngine.Evaluate(o, material.Quantity, material.MaxLeadTimeDays)).ToList();
            var selectable = offers.Where(o => !o.ExcludedByLeadTime).ToList();
            if (selectable.Count == 0)
            {
                unmatched.Add(material.Key);
            }

            var cheapest = BestBuyEngine.Pick(selectable, Domain.SupplierCatalogs.CatalogVocabulary.StrategyLowestCost)?.ItemId;
            var fastest = BestBuyEngine.Pick(selectable.Where(o => o.LeadTimeDays is not null), Domain.SupplierCatalogs.CatalogVocabulary.StrategyFastest)?.ItemId;
            var landed = BestBuyEngine.Pick(selectable, Domain.SupplierCatalogs.CatalogVocabulary.StrategyLowestLandedCost)?.ItemId;
            lines.Add(new ComparisonLineDto(
                material.Key,
                material.Description,
                material.Quantity,
                material.MaxLeadTimeDays,
                material.Source,
                [.. offers.Select(o => o with { BestPrice = o.ItemId == cheapest, Fastest = o.ItemId == fastest, BestLanded = o.ItemId == landed })]));
        }

        return new ComparisonResultDto(lines, BestBuyEngine.Allocate(lines, input.Overrides), unmatched, baseCurrency, [.. warnings]);
    }
}
