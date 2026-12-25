// <copyright file="KpiReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Analytics;

/// <summary>Checks the period and the indicators of a report.</summary>
public sealed class KpiReportQueryValidator : AbstractValidator<KpiReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="KpiReportQueryValidator"/> class.</summary>
    public KpiReportQueryValidator()
    {
        _ = RuleFor(q => q.From).IsoDate();
        _ = RuleFor(q => q.To).IsoDate();
        _ = RuleFor(q => q.To).Must((q, to) => AnalyticsRules.InOrder(q.From, to)).WithMessage("The end of the period is before its start.");
        _ = RuleFor(q => q.Compare)
            .Must(v => v is null || AnalyticsVocabulary.Comparisons.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected comparison is invalid.");
        _ = RuleFor(q => q.Source)
            .Must(v => v is null || AnalyticsVocabulary.Sources.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected source is invalid.");
        _ = RuleFor(q => q.Kpis)
            .Must(v => v.Count <= AnalyticsVocabulary.Kpis.Count)
            .WithMessage("Too many indicators.");
        _ = RuleForEach(q => q.Kpis)
            .Must(v => AnalyticsVocabulary.Kpis.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected indicator is invalid.")
            .OverridePropertyName("Kpis");
    }
}
