// <copyright file="ConfigureKpiAlertCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Validates <see cref="ConfigureKpiAlertCommand"/>.</summary>
public sealed class ConfigureKpiAlertCommandValidator : AbstractValidator<ConfigureKpiAlertCommand>
{
    private const int MaxCooldown = 43_200;
    private const decimal MaxBoundary = 99_999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="ConfigureKpiAlertCommandValidator"/> class.</summary>
    public ConfigureKpiAlertCommandValidator()
    {
        _ = RuleFor(c => c.KpiCode.Value).Must(v => KpiCatalogue.Find(v) is not null)
            .OverridePropertyName("kpi_code").WithMessage("The selected kpi code is invalid.");
        _ = RuleFor(c => c.Operator.Value).Must(v => v is not null && KpiVocabulary.Operators.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("operator").WithMessage("The selected operator is invalid.");
        _ = RuleFor(c => c.WarningValue.Value).Must((c, v) => v is not null || c.CriticalValue.Value is not null)
            .OverridePropertyName("warning_value").WithMessage("A threshold needs a warning or a critical value.");
        _ = RuleFor(c => c.WarningValue.Value).Must(IsStorable)
            .OverridePropertyName("warning_value").WithMessage("The warning value field is out of range.");
        _ = RuleFor(c => c.CriticalValue.Value).Must(IsStorable)
            .OverridePropertyName("critical_value").WithMessage("The critical value field is out of range.");
        _ = RuleFor(c => c.Channels.Value)
            .Must(v => v is null || (v.Count > 0 && v.All(channel => KpiVocabulary.Channels.Contains(channel, StringComparer.Ordinal))))
            .OverridePropertyName("channels").WithMessage("Channels are in_app, push or email.");
        _ = RuleFor(c => c.CooldownMinutes.Value).Must(v => v is null or (>= 1 and <= MaxCooldown))
            .OverridePropertyName("cooldown_minutes").WithMessage("The cooldown minutes field must be between 1 and 43200.");
    }

    private static bool IsStorable(decimal? value) => value is null || Math.Abs(value.Value) <= MaxBoundary;
}
