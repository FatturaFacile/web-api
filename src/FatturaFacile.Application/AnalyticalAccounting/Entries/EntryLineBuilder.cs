// <copyright file="EntryLineBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Derivation;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>
/// Turns the lines of a manual adjustment into ledger lines (Laravel "AnalyticalPostingService::post"): a line with allocation vectors
/// becomes one line per vector, split by percentage (Largest Remainder on cents) or by exact amount; the missing dimensions are derived
/// by the rules and the center defaults; postings are accepted only on centers that are active on the posting date.
/// </summary>
public static class EntryLineBuilder
{
    private const decimal FullPercentage = 100m;

    /// <summary>Builds the ledger lines of an entry.</summary>
    /// <param name="entry">The entry the lines belong to (its identifier, posting date and period are copied).</param>
    /// <param name="inputs">The lines of the form.</param>
    /// <param name="rules">The active derivation rules.</param>
    /// <param name="centers">The centers of the tenant, by identifier.</param>
    /// <returns>The lines, numbered from 1.</returns>
    public static IReadOnlyList<AnalyticalEntryLine> Build(
        AnalyticalEntry entry,
        IReadOnlyList<EntryLineInput> inputs,
        IReadOnlyList<AnalyticalDerivationRule> rules,
        IReadOnlyDictionary<Guid, AnalyticalCenter> centers)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(centers);

        var defaults = DerivationCenters.Defaults(centers.Values);
        var lines = new List<AnalyticalEntryLine>();
        foreach (var input in inputs)
        {
            foreach (var part in Expand(input))
            {
                lines.Add(Resolve(entry, part, rules, defaults, centers, lines.Count + 1));
            }
        }

        return lines;
    }

    private static List<Part> Expand(EntryLineInput line)
    {
        var cents = AnalyticalMoney.ToCents(line.Amount ?? 0m);
        var own = new DerivationDimensions(line.CostCenterId, line.ProfitCenterId, line.ProjectId, line.ProductLineId, line.CostElementType);
        if (line.Vectors is not { Count: > 0 } vectors)
        {
            return [new Part(line, own, cents, Split: null)];
        }

        var byPercentage = vectors.Count(v => v.Percentage is not null);
        var byAmount = vectors.Count(v => v.Amount is not null && v.Percentage is null);
        if (byAmount > 0 && byPercentage > 0)
        {
            throw AnalyticalErrors.VectorMixedModes();
        }

        if (byAmount + byPercentage != vectors.Count)
        {
            throw AnalyticalErrors.VectorValueRequired();
        }

        var shares = new List<long>();
        var percentages = new List<decimal>();
        if (byAmount > 0)
        {
            shares.AddRange(vectors.Select(v => AnalyticalMoney.ToCents(v.Amount!.Value)));
            if (shares.Sum() != cents)
            {
                throw AnalyticalErrors.VectorAmountSum();
            }

            percentages.AddRange(shares.Select(s => cents == 0 ? 0m : AnalyticalMoney.Truncate4((decimal)s / cents * FullPercentage)));
        }
        else
        {
            percentages.AddRange(vectors.Select(v => AnalyticalMoney.Truncate4(v.Percentage!.Value)));
            if (percentages.Sum() != FullPercentage)
            {
                throw AnalyticalErrors.VectorPercentageSum();
            }

            shares.AddRange(AllocationVectorSplitter.Allocate(cents, percentages));
        }

        return [.. vectors.Select((vector, index) => new Part(line, Merge(own, vector), shares[index], percentages[index]))];
    }

    private static DerivationDimensions Merge(DerivationDimensions own, EntryVectorInput vector) =>
        new(
            vector.CostCenterId.HasValue ? vector.CostCenterId.Value : own.CostCenterId,
            vector.ProfitCenterId.HasValue ? vector.ProfitCenterId.Value : own.ProfitCenterId,
            vector.ProjectId.HasValue ? vector.ProjectId.Value : own.ProjectId,
            vector.ProductLineId.HasValue ? vector.ProductLineId.Value : own.ProductLineId,
            vector.CostElementType.HasValue ? vector.CostElementType.Value : own.CostElementType);

    private static AnalyticalEntryLine Resolve(
        AnalyticalEntry entry,
        Part part,
        IReadOnlyList<AnalyticalDerivationRule> rules,
        IReadOnlyDictionary<Guid, CenterDefaults> defaults,
        IReadOnlyDictionary<Guid, AnalyticalCenter> centers,
        int lineNumber)
    {
        var line = part.Line;
        var context = new DerivationContext(entry.PostingDate, line.AccountingCauseId, ProductId: line.ProductId, ProductCategoryId: line.ProductCategoryId, AccountId: line.AccountId);
        var resolution = DerivationEngine.Resolve(rules, context, part.Chosen, defaults);
        var dimensions = resolution.Dimensions;
        if (dimensions.CostCenterId is null && dimensions.ProfitCenterId is null && dimensions.ProjectId is null)
        {
            throw AnalyticalErrors.LineTargetRequired();
        }

        if (dimensions.CostElementType is null || !AnalyticalContract.CostElementTypes.Contains(dimensions.CostElementType, StringComparer.Ordinal))
        {
            throw AnalyticalErrors.LineElementRequired();
        }

        AssertPostable(centers, dimensions.CostCenterId, entry.PostingDate);
        AssertPostable(centers, dimensions.ProfitCenterId, entry.PostingDate);
        return new AnalyticalEntryLine
        {
            AnalyticalEntryId = entry.Id,
            LineNumber = lineNumber,
            CostCenterId = dimensions.CostCenterId,
            ProfitCenterId = dimensions.ProfitCenterId,
            ProjectId = dimensions.ProjectId,
            ProductLineId = dimensions.ProductLineId,
            CostElementType = dimensions.CostElementType,
            Amount = AnalyticalMoney.FromCents(part.Cents),
            SplitPercentage = part.Split,
            PostingDate = entry.PostingDate,
            PeriodKey = entry.PeriodKey,
            DerivationSource = resolution.Source,
            DerivationMetaJson = JsonSerializer.Serialize(new Dictionary<string, object>(StringComparer.Ordinal)
            {
                ["provenance"] = resolution.Provenance,
                ["rule_ids"] = resolution.RuleIds,
            }),
            Description = line.Description,
        };
    }

    private static void AssertPostable(IReadOnlyDictionary<Guid, AnalyticalCenter> centers, Guid? centerId, DateOnly date)
    {
        if (centerId is not { } id)
        {
            return;
        }

        if (!centers.TryGetValue(id, out var center))
        {
            throw AnalyticalErrors.PostingCenterMissing(id);
        }

        if (!AcceptsPostings(center, date))
        {
            throw AnalyticalErrors.PostingCenterInactive(center.Code, date);
        }
    }

    private static bool AcceptsPostings(AnalyticalCenter center, DateOnly date) =>
        center.IsActive && DerivationEngine.IsWithin(center.ValidFrom, center.ValidTo, date);

    private sealed record Part(EntryLineInput Line, DerivationDimensions Chosen, long Cents, decimal? Split);
}
