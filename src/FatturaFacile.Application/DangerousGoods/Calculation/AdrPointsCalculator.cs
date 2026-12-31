// <copyright file="AdrPointsCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;

namespace FatturaFacile.Application.DangerousGoods.Calculation;

/// <summary>The 1,000 point rule of ADR 1.1.3.6 (reference values, to be confirmed by the dangerous goods safety adviser).</summary>
public static class AdrPointsCalculator
{
    private const decimal LimitedQuantityGrossLimitKg = 8000m;

    /// <summary>Calculates the points of a load.</summary>
    /// <param name="lines">The classified lines.</param>
    /// <returns>The outcome.</returns>
    public static AdrPointsDto Calculate(IReadOnlyList<AdrLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        int?[] multipliers = [null, 50, 3, 1, 0];
        var quantity = new decimal[5];
        var points = new decimal[5];
        var counts = new int[5];
        var details = new List<AdrPointsLineDto>();
        var warnings = new List<AdrWarningDto>();
        var tunnels = new List<string?>();
        var total = 0m;
        var limitedGross = 0m;
        var categoryZero = false;

        foreach (var line in lines)
        {
            var category = line.TransportCategory;
            if (category is < 0 or > 4)
            {
                // An unclassified line counts as category 0, the strictest.
                warnings.Add(Warning("INVALID_TRANSPORT_CATEGORY", ("line", line.Key), ("un_number", line.UnNumber), ("category", category)));
                category = 0;
            }

            if (line.NeedsDensity)
            {
                warnings.Add(Warning("DENSITY_MISSING", ("line", line.Key), ("un_number", line.UnNumber)));
            }

            var net = line.NetQuantity();
            if (line.IsExemptedQuantity)
            {
                limitedGross += line.NetMassKg();
                details.Add(new AdrPointsLineDto(line.Key, line.Label, category, net, Points: null, ExemptedQuantity: true));
                continue;
            }

            if (net <= 0m)
            {
                continue;
            }

            var value = decimal.Round(net * (multipliers[category] ?? 0), 6, MidpointRounding.AwayFromZero);
            categoryZero |= category == 0;
            total += value;
            quantity[category] += net;
            points[category] += value;
            counts[category]++;
            tunnels.Add(line.TunnelCode);
            details.Add(new AdrPointsLineDto(line.Key, line.Label, category, net, value, ExemptedQuantity: false));
        }

        total = decimal.Round(total, 3, MidpointRounding.AwayFromZero);
        limitedGross = decimal.Round(limitedGross, 3, MidpointRounding.AwayFromZero);
        var full = categoryZero || total > AdrValues.PointsThreshold;
        var exceeded = limitedGross > LimitedQuantityGrossLimitKg;
        List<string> requirements = [];
        if (categoryZero)
        {
            warnings.Add(Warning("CATEGORY_ZERO_PRESENT"));
        }

        if (full)
        {
            warnings.Add(Warning("FULL_ADR_REQUIRED", ("total_points", total), ("threshold", AdrValues.PointsThreshold)));
            requirements = ["ORANGE_PLATES", "ADR_EQUIPMENT_KIT", "WRITTEN_INSTRUCTIONS", "DRIVER_CFP_ADR"];
        }

        if (exceeded)
        {
            warnings.Add(Warning("LQ_GROSS_MASS_EXCEEDED", ("gross_kg", limitedGross), ("limit_kg", LimitedQuantityGrossLimitKg)));
            if (!requirements.Contains("ORANGE_PLATES", StringComparer.Ordinal))
            {
                requirements.Add("ORANGE_PLATES");
            }
        }

        return new AdrPointsDto
        {
            TotalPoints = total,
            Threshold = AdrValues.PointsThreshold,
            RequiresFullAdr = full,
            HasCategoryZero = categoryZero,
            CategoryBreakdown = [.. Enumerable.Range(0, 5).Select(c => new AdrCategoryRowDto(c, multipliers[c], quantity[c], points[c], counts[c]))],
            Lines = details,
            RestrictiveTunnelCode = AdrCodes.MostRestrictiveTunnel(tunnels),
            LimitedQuantityGrossKg = limitedGross,
            LimitedQuantityLimitExceeded = exceeded,
            Warnings = warnings,
            Requirements = requirements,
        };
    }

    private static AdrWarningDto Warning(string code, params (string Key, object? Value)[] context) =>
        new(code, "warning", context.ToDictionary(c => c.Key, c => c.Value, StringComparer.Ordinal));
}
