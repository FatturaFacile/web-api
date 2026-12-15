// <copyright file="ScoreCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>
/// Scores a customer (Laravel "CreditScoringService::score"). The score is the weighted average of the 0-100 sub-scores
/// of the active factors. Sub-scores: overdue_ratio is 100 with nothing overdue and 0 with everything overdue;
/// max_days_overdue is 100 with nothing overdue and falls linearly to 0 at 90 days; limit_utilisation is 100 up to 70% of
/// the limit, falls linearly to 0 at 150% and is 50 without a limit; relationship_months is 100 from 36 months, linear
/// below; manual is the 0-100 value the analyst entered for the factor code.
/// </summary>
public static class ScoreCalculator
{
    private const decimal Full = 100m;
    private const decimal OverdueDaysLimit = 90m;
    private const decimal UtilisationFloor = 70m;
    private const decimal UtilisationSpan = 80m;
    private const decimal RelationshipMonthsLimit = 36m;

    /// <summary>Rounds a figure to two decimals, half away from zero, as PHP does.</summary>
    /// <param name="value">The figure.</param>
    /// <returns>The rounded figure.</returns>
    public static decimal Round2(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Writes a figure with two decimals.</summary>
    /// <param name="value">The figure.</param>
    /// <returns>The text.</returns>
    public static string Text(decimal value) => Round2(value).ToString("F2", CultureInfo.InvariantCulture);

    /// <summary>Scores a customer against the active factors.</summary>
    /// <param name="factors">The active factors, in calculation order; at least one.</param>
    /// <param name="figures">What the automatic factors measure.</param>
    /// <param name="manualInputs">The 0-100 value per factor code of a manual factor.</param>
    /// <returns>The score and its breakdown.</returns>
    public static ScoreOutcome Compute(IReadOnlyList<CreditScorecardFactor> factors, CustomerScoringFigures figures, IReadOnlyDictionary<string, decimal> manualInputs)
    {
        ArgumentNullException.ThrowIfNull(factors);
        ArgumentNullException.ThrowIfNull(figures);
        ArgumentNullException.ThrowIfNull(manualInputs);
        var lines = new List<ScoreBreakdownLineDto>(factors.Count);
        var weighted = 0m;
        var weights = 0m;
        foreach (var factor in factors)
        {
            var (raw, sub) = SubScore(factor, figures, manualInputs);
            weighted += factor.Weight * sub;
            weights += factor.Weight;
            lines.Add(new ScoreBreakdownLineDto
            {
                FactorId = factor.Id,
                Code = factor.Code,
                Name = factor.Name,
                Source = factor.Source,
                Weight = Text(factor.Weight),
                RawValue = raw,
                SubScore = Text(sub),
                Contribution = Text(factor.Weight * sub),
            });
        }

        return new ScoreOutcome(weights > 0m ? Round2(weighted / weights) : 0m, lines);
    }

    private static (string? Raw, decimal Sub) SubScore(CreditScorecardFactor factor, CustomerScoringFigures figures, IReadOnlyDictionary<string, decimal> manualInputs)
    {
        switch (factor.Source)
        {
            case ScorecardFactorSources.OverdueRatio:
                var ratio = figures.OpenInvoices > 0m ? Math.Min(1m, figures.OverdueAmount / figures.OpenInvoices) : 0m;
                return (Text(ratio * Full), Round2(Full * (1m - ratio)));
            case ScorecardFactorSources.MaxDaysOverdue:
                var days = figures.MaxDaysOverdue;
                return (days.ToString(CultureInfo.InvariantCulture), Round2(Math.Max(0m, Full * (1m - (days / OverdueDaysLimit)))));
            case ScorecardFactorSources.LimitUtilisation:
                if (figures.UtilisationPercent is not { } utilisation)
                {
                    return (null, 50m);
                }

                var sub = utilisation <= UtilisationFloor ? Full : Math.Max(0m, Full * (1m - ((utilisation - UtilisationFloor) / UtilisationSpan)));
                return (Text(utilisation), Round2(sub));
            case ScorecardFactorSources.RelationshipMonths:
                return (figures.RelationshipMonths.ToString(CultureInfo.InvariantCulture), Round2(Math.Min(Full, figures.RelationshipMonths / RelationshipMonthsLimit * Full)));
            default:
                if (!manualInputs.TryGetValue(factor.Code, out var input) || input is < 0m or > Full)
                {
                    throw CreditManagementErrors.ManualMissing(factor.Code);
                }

                return (Text(input), Round2(input));
        }
    }
}
