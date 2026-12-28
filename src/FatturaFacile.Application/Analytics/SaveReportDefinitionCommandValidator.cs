// <copyright file="SaveReportDefinitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Analytics;

/// <summary>Checks a saved report.</summary>
public sealed class SaveReportDefinitionCommandValidator : AbstractValidator<SaveReportDefinitionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveReportDefinitionCommandValidator"/> class.</summary>
    public SaveReportDefinitionCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(150);
        _ = RuleFor(c => c.Description).MaximumLength(2000);
        _ = RuleFor(c => c.Kpis)
            .NotEmpty()
            .Must(v => v is null || v.Count <= AnalyticsVocabulary.Kpis.Count)
            .WithMessage("Too many indicators.")
            .Must(v => v is null || new HashSet<string>(v, StringComparer.Ordinal).Count == v.Count)
            .WithMessage("The indicators must be distinct.")
            .Must(v => v?.All(k => AnalyticsVocabulary.Kpis.Contains(k, StringComparer.Ordinal)) != false)
            .WithMessage("The selected indicator is invalid.");
        _ = RuleFor(c => c.PeriodPreset)
            .NotEmpty()
            .Must(v => v is null || AnalyticsVocabulary.Presets.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected period preset is invalid.");
        _ = RuleFor(c => c.FromDate).IsoDate();
        _ = RuleFor(c => c.ToDate).IsoDate();
        _ = When(c => string.Equals(c.PeriodPreset, AnalyticsVocabulary.PresetCustom, StringComparison.Ordinal), () =>
        {
            _ = RuleFor(c => c.FromDate).NotEmpty();
            _ = RuleFor(c => c.ToDate).NotEmpty();
            _ = RuleFor(c => c.ToDate).Must((c, to) => AnalyticsRules.InOrder(c.FromDate, to)).WithMessage("The end of the period is before its start.");
        });
        _ = RuleFor(c => c.Compare)
            .Must(v => v is null || AnalyticsVocabulary.Comparisons.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected comparison is invalid.");
    }
}
