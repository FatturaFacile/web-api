// <copyright file="KpiWidgetInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Validates <see cref="KpiWidgetInput"/>.</summary>
public sealed class KpiWidgetInputValidator : AbstractValidator<KpiWidgetInput>
{
    private const int LastColumn = 11;
    private const int MaxSize = 12;
    private const int MaxRow = 10_000;

    /// <summary>Initializes a new instance of the <see cref="KpiWidgetInputValidator"/> class.</summary>
    public KpiWidgetInputValidator()
    {
        _ = RuleFor(w => w.KpiCode).Must(c => KpiCatalogue.Find(c) is not null)
            .OverridePropertyName("kpi_code").WithMessage("The selected kpi code is invalid.");
        _ = RuleFor(w => w.WidgetType).Must(v => v is null || KpiVocabulary.WidgetTypes.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("widget_type").WithMessage("The selected widget type is invalid.");
        _ = RuleFor(w => w.DefaultTimeComparison).Must(v => v is null || KpiVocabulary.Comparisons.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("default_time_comparison").WithMessage("The selected default time comparison is invalid.");
        _ = RuleFor(w => w.X).Must(v => v is >= 0 and <= LastColumn).OverridePropertyName("x").WithMessage("The x field must be between 0 and 11.");
        _ = RuleFor(w => w.Y).Must(v => v is >= 0 and <= MaxRow).OverridePropertyName("y").WithMessage("The y field must be at least 0.");
        _ = RuleFor(w => w.W).Must(v => v is >= 1 and <= MaxSize).OverridePropertyName("w").WithMessage("The w field must be between 1 and 12.");
        _ = RuleFor(w => w.H).Must(v => v is >= 1 and <= MaxSize).OverridePropertyName("h").WithMessage("The h field must be between 1 and 12.");
        _ = RuleFor(w => w.ThresholdRulesInvalid).Equal(toCompare: false)
            .OverridePropertyName("threshold_rules").WithMessage("The threshold rules field must be an object.");
    }
}
