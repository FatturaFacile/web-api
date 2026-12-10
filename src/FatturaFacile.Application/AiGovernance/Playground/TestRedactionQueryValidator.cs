// <copyright file="TestRedactionQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FluentValidation;

namespace FatturaFacile.Application.AiGovernance.Playground;

/// <summary>
/// Validates <see cref="TestRedactionQuery"/>.
/// </summary>
public sealed class TestRedactionQueryValidator : AbstractValidator<TestRedactionQuery>
{
    /// <summary>The longest text the sandbox accepts.</summary>
    public const int TextMaxLength = 20_000;

    /// <summary>Initializes a new instance of the <see cref="TestRedactionQueryValidator"/> class.</summary>
    public TestRedactionQueryValidator()
    {
        _ = RuleFor(q => q.Text)
            .NotNull()
            .WithMessage("The text field is required.");
        _ = RuleFor(q => q.Text)
            .MaximumLength(TextMaxLength)
            .WithMessage("The text field must not be greater than 20000 characters.");
        Choice(q => q.DataSensitivityClass, "data_sensitivity_class", DataSensitivityClasses.All);
        Choice(q => q.FeatureCode, "feature_code", FeatureCodes.Features);
        Choice(q => q.RedactionMode, "redaction_mode", RedactionModes.All);
        Choice(q => q.ActionCategory, "action_category", ActionCategories.All);
    }

    private void Choice(Func<TestRedactionQuery, string?> get, string field, IReadOnlyList<string> allowed)
    {
        _ = RuleFor(q => get(q))
            .Must(value => allowed.Contains(value, StringComparer.Ordinal))
            .WithMessage($"The selected {field.Replace('_', ' ')} is invalid.")
            .When(q => get(q) is not null)
            .OverridePropertyName(field);
    }
}
