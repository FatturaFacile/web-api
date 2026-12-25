// <copyright file="DssMatrixBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>
/// Collects revenue and cost per entity of a dimension. Costs booked on the entity in the ledger are direct; the remaining
/// pool is shared by revenue.
/// </summary>
/// <param name="ledger">The ledger reader.</param>
/// <param name="sales">The sales reader.</param>
/// <param name="operations">The operations reader.</param>
/// <param name="master">The master data.</param>
public sealed class DssMatrixBuilder(DssLedgerReader ledger, DssSalesReader sales, DssOperationsReader operations, DssMasterData master)
{
    private const string Unassigned = "-";

    /// <summary>Builds the matrix.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="dimension">The dimension.</param>
    /// <param name="limit">The most rows returned.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrix.</returns>
    internal async Task<DssMatrixDto> BuildAsync(DssFilter filter, string dimension, int limit, CancellationToken cancellationToken)
    {
        var workspace = await ledger.LoadAsync(filter, cancellationToken).ConfigureAwait(false);
        var commercial = await sales.ReadAsync(workspace, filter.From, filter.To, cancellationToken).ConfigureAwait(false);
        var inputs = await InputsAsync(workspace, commercial, dimension, cancellationToken).ConfigureAwait(false);
        var result = DssProfitabilityCalculator.Calculate(inputs);

        return new DssMatrixDto
        {
            Dimension = dimension,
            Currency = filter.Currency,
            Period = new DssRangeDto(filter.From, filter.To),
            Rows = [.. result.Rows.Take(limit)],
            WhaleCurve = [.. result.Curve.Take(limit)],
            Totals = result.Totals,
            ParetoCutoffRank = result.ParetoCutoffRank,
            EntityCount = result.Rows.Count,
        };
    }

    private static string Key(Guid? id) => id?.ToString() ?? string.Empty;

    private static Func<DssFact, Guid?>? FactEntity(string dimension) => dimension switch
    {
        DssVocabulary.Customer => f => f.CounterpartyId,
        DssVocabulary.CostCenter => f => f.CostCenterId,
        DssVocabulary.LegalEntity => f => f.LegalEntityId,
        _ => null,
    };

    private static Dictionary<string, decimal> AverageDelays(DssCommercial commercial, DateOnly asOf) =>
        commercial.Sales
            .Where(s => s.DueDate is not null && (s.PaidDate is not null || s.IsOpen))
            .GroupBy(s => Key(s.CounterpartyId), StringComparer.Ordinal)
            .ToDictionary(
                g => g.Key,
                g => Math.Round((decimal)g.Average(s => Math.Max((s.PaidDate ?? asOf).DayNumber - s.DueDate!.Value.DayNumber, 0)), 2, MidpointRounding.AwayFromZero),
                StringComparer.Ordinal);

    private static List<DssFact> CountedFacts(DssWorkspace workspace) =>
        [.. workspace.Facts.Where(f => f.Date >= workspace.Filter.From && f.Date <= workspace.Filter.To && DssLedgerMath.Counts(f))];

    private static List<DssProfitabilityInput> Allocate(
        Dictionary<string, (decimal Gross, decimal Discount)> revenue,
        Dictionary<string, string> labels,
        List<DssFact> facts,
        Func<DssFact, Guid?>? entity,
        Dictionary<string, decimal> productCost,
        Dictionary<string, decimal> delays)
    {
        var direct = new Dictionary<(DssCategory Category, string Key), decimal>();
        if (entity is not null)
        {
            foreach (var fact in facts.Where(f => f.Category is DssCategory.Cogs or DssCategory.Opex or DssCategory.Depreciation && entity(f) is not null))
            {
                var slot = (fact.Category, Key(entity(fact)));
                direct[slot] = direct.GetValueOrDefault(slot) + (fact.Amount ?? 0m);
            }
        }

        foreach (var (key, cost) in productCost)
        {
            direct[(DssCategory.Cogs, key)] = cost;
        }

        decimal Pool(DssCategory category) =>
            Math.Max(facts.Where(f => f.Category == category).Sum(f => f.Amount ?? 0m) - direct.Where(d => d.Key.Category == category).Sum(d => d.Value), 0m);

        var (cogsPool, opexPool, depreciationPool) = (Pool(DssCategory.Cogs), Pool(DssCategory.Opex), Pool(DssCategory.Depreciation));
        var positive = revenue.Values.Sum(r => Math.Max(r.Gross - r.Discount, 0m));

        return
        [
            .. revenue.Select(pair =>
            {
                var (key, (gross, discount)) = (pair.Key, pair.Value);
                var share = positive > 0m ? Math.Max(gross - discount, 0m) / positive : 0m;
                var label = labels.GetValueOrDefault(key, key);
                return new DssProfitabilityInput
                {
                    Key = key,
                    Label = label.Length == 0 ? Unassigned : label,
                    GrossRevenue = gross,
                    Discounts = discount,
                    Cogs = direct.GetValueOrDefault((DssCategory.Cogs, key)) + (cogsPool * share),
                    DirectOpex = direct.GetValueOrDefault((DssCategory.Opex, key)),
                    AllocatedOverhead = opexPool * share,
                    Depreciation = direct.GetValueOrDefault((DssCategory.Depreciation, key)) + (depreciationPool * share),
                    AveragePaymentDelayDays = delays.GetValueOrDefault(key),
                };
            }),
        ];
    }

    private async Task<List<DssProfitabilityInput>> InputsAsync(DssWorkspace workspace, DssCommercial commercial, string dimension, CancellationToken cancellationToken)
    {
        var facts = CountedFacts(workspace);
        var revenue = new Dictionary<string, (decimal Gross, decimal Discount)>(StringComparer.Ordinal);
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        var productCost = new Dictionary<string, decimal>(StringComparer.Ordinal);

        if (string.Equals(dimension, DssVocabulary.CostCenter, StringComparison.Ordinal) || string.Equals(dimension, DssVocabulary.LegalEntity, StringComparison.Ordinal))
        {
            var entity = FactEntity(dimension)!;
            foreach (var group in facts.Where(f => f.Category == DssCategory.Revenue).GroupBy(f => Key(entity(f)), StringComparer.Ordinal))
            {
                revenue[group.Key] = (-group.Sum(f => f.Amount ?? 0m), 0m);
                labels[group.Key] = string.Equals(dimension, DssVocabulary.LegalEntity, StringComparison.Ordinal) && Guid.TryParse(group.Key, out var id) ? workspace.Directory.NameOf(id) : group.Key;
            }

            if (string.Equals(dimension, DssVocabulary.CostCenter, StringComparison.Ordinal))
            {
                await master.CostCenterNamesAsync(labels, cancellationToken).ConfigureAwait(false);
            }
        }
        else if (string.Equals(dimension, DssVocabulary.Product, StringComparison.Ordinal))
        {
            var products = await operations.ProductsAsync([.. commercial.Lines.Where(l => l.ProductId != null).Select(l => l.ProductId!.Value)], cancellationToken).ConfigureAwait(false);
            var currency = workspace.Directory.TenantCurrency;
            foreach (var group in commercial.Lines.GroupBy(l => Key(l.ProductId), StringComparer.Ordinal))
            {
                revenue[group.Key] = (group.Sum(l => l.Amount), 0m);
                if (group.First().ProductId is { } id && products.TryGetValue(id, out var product))
                {
                    labels[group.Key] = product.Name;
                    productCost[group.Key] = workspace.Convert(group.Sum(l => l.Quantity) * product.Cost, currency, workspace.Filter.To);
                }
            }
        }
        else
        {
            var byChannel = string.Equals(dimension, DssVocabulary.Channel, StringComparison.Ordinal);
            var names = byChannel ? null : await master.ContactNamesAsync([.. commercial.Sales.Select(s => s.CounterpartyId)], cancellationToken).ConfigureAwait(false);
            foreach (var group in commercial.Sales.GroupBy(s => byChannel ? s.Channel : Key(s.CounterpartyId), StringComparer.Ordinal))
            {
                var discount = group.Sum(s => s.Discount);
                revenue[group.Key] = (group.Sum(s => s.Net) + discount, discount);
                labels[group.Key] = names is null ? group.Key : names.GetValueOrDefault(group.First().CounterpartyId, group.Key);
            }
        }

        var delays = string.Equals(dimension, DssVocabulary.Customer, StringComparison.Ordinal)
            ? AverageDelays(commercial, workspace.Filter.To)
            : [with(StringComparer.Ordinal)];

        return Allocate(revenue, labels, facts, FactEntity(dimension), productCost, delays);
    }
}
