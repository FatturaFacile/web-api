// <copyright file="GetContributionMarginQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.IndustrialCosting.Allocation;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Handles <see cref="GetContributionMarginQuery"/>.</summary>
/// <param name="calculations">The calculations.</param>
public sealed class GetContributionMarginQueryHandler(IRepository<AbcProductCostCalculation> calculations)
    : IRequestHandler<GetContributionMarginQuery, IReadOnlyList<ContributionMarginDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ContributionMarginDto>> Handle(GetContributionMarginQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateTime? Day(string? value) =>
        string.IsNullOrEmpty(value) ? null : DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    private static ContributionMarginDto Statement(string key, IReadOnlyList<AbcProductCostCalculation> rows)
    {
        var revenue = rows.Sum(r => r.BatchQuantity * r.SellingPrice);
        var cm1 = rows.Sum(r => r.ContributionMargin1);
        var cm2 = rows.Sum(r => r.ContributionMargin2);
        var cm3 = rows.Sum(r => r.ContributionMargin3);
        decimal Percent(decimal value) => revenue > 0m ? Math.Round(value / revenue * 100m, 2, MidpointRounding.AwayFromZero) : 0m;
        return new ContributionMarginDto
        {
            Group = key.Length == 0 ? null : key,
            Batches = rows.Count,
            Quantity = CostRounding.Rate(rows.Sum(r => r.BatchQuantity)),
            Revenue = CostRounding.Amount(revenue),
            Cm1 = CostRounding.Amount(cm1),
            Cm2 = CostRounding.Amount(cm2),
            Cm3 = CostRounding.Amount(cm3),
            Cm1Pct = Percent(cm1),
            Cm2Pct = Percent(cm2),
            Cm3Pct = Percent(cm3),
            ErodingBatches = rows.Count(r => r.IsLowVolumeMarginErosion),
        };
    }

    private async Task<IReadOnlyList<ContributionMarginDto>> HandleCoreAsync(GetContributionMarginQuery request, CancellationToken cancellationToken)
    {
        var from = Day(request.From) ?? DateTime.MinValue;
        var until = Day(request.To)?.AddDays(1) ?? DateTime.MaxValue;
        var rows = await calculations.ListAsync(c => c.CreatedAt >= from && c.CreatedAt < until, cancellationToken).ConfigureAwait(false);
        Func<AbcProductCostCalculation, string?> key = request.GroupBy switch
        {
            "family" => c => c.ProductFamily,
            "customer" => c => c.CustomerId?.ToString(),
            _ => c => c.ProductId?.ToString(),
        };
        return [.. rows.GroupBy(r => key(r) ?? string.Empty, StringComparer.Ordinal).Select(g => Statement(g.Key, [.. g]))];
    }
}
