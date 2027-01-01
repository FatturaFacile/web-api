// <copyright file="EvaluateComparisonQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="EvaluateComparisonQuery"/>.</summary>
public sealed class EvaluateComparisonQueryValidator : AbstractValidator<EvaluateComparisonQuery>
{
    /// <summary>Creates the evaluate comparison query validator.</summary>
    public EvaluateComparisonQueryValidator()
    {
        _ = RuleFor(q => q.Input.Lines).Must(v => v is null || v.Count <= 500).OverridePropertyName("lines");
        _ = RuleFor(q => q.Input.Lines).Must(v => v is null || v.All(l => l.Quantity is > 0m)).OverridePropertyName("lines.quantity");
        _ = RuleFor(q => q.Input.Quantity).GreaterThan(0m).OverridePropertyName("quantity");
    }
}
