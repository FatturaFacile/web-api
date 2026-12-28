// <copyright file="CalculateVatQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>Validates a VAT calculation.</summary>
public sealed class CalculateVatQueryValidator : AbstractValidator<CalculateVatQuery>
{
    /// <summary>The largest number of amounts of a calculation.</summary>
    public const int MaximumRows = 200;

    private static readonly string[] Modes = [VatCalculationModes.Net, VatCalculationModes.Gross];

    /// <summary>Initializes a new instance of the <see cref="CalculateVatQueryValidator"/> class.</summary>
    public CalculateVatQueryValidator()
    {
        _ = RuleFor(q => q.Input.Country)
            .Must(c => c is not null && ToolCountries.All.Contains(c, StringComparer.Ordinal))
            .WithMessage("The country is not supported.")
            .OverridePropertyName("country");
        _ = RuleFor(q => q.Input.Mode)
            .Must(m => Modes.Contains(m, StringComparer.Ordinal))
            .WithMessage("The mode must be net or gross.")
            .OverridePropertyName("mode");
        _ = RuleFor(q => q.Input.Rows)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(r => r!.Count <= MaximumRows).WithMessage("Too many amounts.")
            .Must(r => r!.All(IsValid)).WithMessage("Every amount must be zero or positive and every rate between 0 and 100.")
            .OverridePropertyName("rows");
    }

    private static bool IsValid(VatRowInput row) =>
        row is { Amount: null or (>= 0m and <= ToolAmounts.MaximumAmount), Rate: null or (>= 0m and <= 100m) };
}
