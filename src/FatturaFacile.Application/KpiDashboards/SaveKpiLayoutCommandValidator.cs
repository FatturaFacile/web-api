// <copyright file="SaveKpiLayoutCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Validates <see cref="SaveKpiLayoutCommand"/>.</summary>
public sealed class SaveKpiLayoutCommandValidator : AbstractValidator<SaveKpiLayoutCommand>
{
    private const int MaxTitle = 160;
    private const int MinRefresh = 30;
    private const int MaxRefresh = 86_400;
    private const int MaxWidgets = 40;

    /// <summary>Initializes a new instance of the <see cref="SaveKpiLayoutCommandValidator"/> class.</summary>
    public SaveKpiLayoutCommandValidator()
    {
        _ = RuleFor(c => c.Role.Value).Must(r => r is null || KpiVocabulary.Roles.Contains(r, StringComparer.Ordinal))
            .OverridePropertyName("role").WithMessage("The selected role is invalid.");
        _ = RuleFor(c => c.CustomTitle.Value).MaximumLength(MaxTitle)
            .OverridePropertyName("custom_title").WithMessage("The custom title field must not be greater than 160 characters.");
        _ = RuleFor(c => c.RefreshIntervalSeconds.Value).NotNull()
            .OverridePropertyName("refresh_interval_seconds").WithMessage("The refresh interval seconds field is required.");
        _ = RuleFor(c => c.RefreshIntervalSeconds.Value).Must(v => v is null or (>= MinRefresh and <= MaxRefresh))
            .OverridePropertyName("refresh_interval_seconds").WithMessage("The refresh interval seconds field must be between 30 and 86400.");
        _ = RuleFor(c => c.ExpectedVersion.Value).Must(v => v is null or >= 1)
            .OverridePropertyName("expected_version").WithMessage("The expected version field must be at least 1.");
        _ = RuleFor(c => c.Widgets).Must(w => w.Count is >= 1 and <= MaxWidgets)
            .OverridePropertyName("widgets").WithMessage("The widgets field must have between 1 and 40 items.");
        _ = RuleForEach(c => c.Widgets).SetValidator(new KpiWidgetInputValidator()).OverridePropertyName("widgets");
    }
}
