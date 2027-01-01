// <copyright file="EvaluateComparisonQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Rules of <see cref="EvaluateComparisonQuery"/>.</summary>
public sealed class EvaluateComparisonQueryValidator : AbstractValidator<EvaluateComparisonQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EvaluateComparisonQueryValidator"/> class.
    /// </summary>
    public EvaluateComparisonQueryValidator()
    {
        _ = RuleFor(q => q.Input.Lines).Must(v => v is null || v.Count <= 500).OverridePropertyName("lines");
        _ = RuleFor(q => q.Input.Lines).Must(v => v?.All(l => l.Quantity is > 0m) != false).OverridePropertyName("lines.quantity");
        _ = RuleFor(q => q.Input.Quantity).GreaterThan(0m).OverridePropertyName("quantity");
    }
}
