// <copyright file="ToleranceEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Evaluates a characteristic against its specification.</summary>
public static class ToleranceEvaluator
{
    /// <summary>
    /// Evaluates a measure: it fails outside the limits and warns inside them when closer to one than the margin of the band
    /// (with a single limit, of the distance between nominal and limit, or of the limit itself).
    /// </summary>
    /// <param name="measured">The measure.</param>
    /// <param name="lsl">The lower limit.</param>
    /// <param name="usl">The upper limit.</param>
    /// <param name="warningMarginPct">The margin as a percentage.</param>
    /// <param name="nominal">The nominal value.</param>
    /// <returns>The outcome.</returns>
    public static string Quantitative(decimal measured, decimal? lsl, decimal? usl, decimal warningMarginPct, decimal? nominal)
    {
        if (lsl is null && usl is null)
        {
            return QmcVocabulary.Pass;
        }

        if (measured < lsl || measured > usl)
        {
            return QmcVocabulary.Fail;
        }

        var margin = Math.Max(0m, warningMarginPct) / 100m;
        if (lsl is { } low && usl is { } high)
        {
            var zone = (high - low) * margin;
            return measured - low < zone || high - measured < zone ? QmcVocabulary.Warning : QmcVocabulary.Pass;
        }

        var limit = (lsl ?? usl)!.Value;
        var reference = nominal is { } target ? Math.Abs(target - limit) : Math.Abs(limit);
        return Math.Abs(measured - limit) < reference * margin ? QmcVocabulary.Warning : QmcVocabulary.Pass;
    }

    /// <summary>Evaluates the value matching the characteristic type; null when it has not been given.</summary>
    /// <param name="row">The specification.</param>
    /// <param name="input">The recorded values.</param>
    /// <returns>The outcome.</returns>
    public static string? Evaluate(QmcInspectionResult row, InspectionResultInput input)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(input);
        return row.InspectionType switch
        {
            QmcVocabulary.Quantitative => input.MeasuredValue is { } value ? Quantitative(value, row.Lsl, row.Usl, row.WarningMarginPct, row.Nominal) : null,
            QmcVocabulary.Qualitative => input.QualitativeResult,
            _ => input.DefectCount is not { } defects ? null : Attribute(defects, row.MaxDefects),
        };
    }

    /// <summary>Gets the disposition of the recorded results.</summary>
    /// <param name="results">The results.</param>
    /// <returns>The inspection status.</returns>
    public static string Disposition(IReadOnlyCollection<QmcInspectionResult> results)
    {
        ArgumentNullException.ThrowIfNull(results);
        var failed = results.Where(x => string.Equals(x.Outcome, QmcVocabulary.Fail, StringComparison.Ordinal)).ToList();
        var reserved = failed.Count > 0 || results.Any(x => string.Equals(x.Outcome, QmcVocabulary.Warning, StringComparison.Ordinal));
        var accepted = reserved ? QmcVocabulary.ConditionallyApproved : QmcVocabulary.Passed;
        return failed.Exists(x => !string.Equals(x.Severity, QmcVocabulary.Minor, StringComparison.Ordinal))
            ? QmcVocabulary.Rejected
            : accepted;
    }

    private static string Attribute(int defects, int? maxDefects) => defects > (maxDefects ?? 0) ? QmcVocabulary.Fail : QmcVocabulary.Pass;
}
