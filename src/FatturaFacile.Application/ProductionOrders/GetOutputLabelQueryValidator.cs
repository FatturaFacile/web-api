// <copyright file="GetOutputLabelQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Validates <see cref="GetOutputLabelQuery"/>.</summary>
public sealed class GetOutputLabelQueryValidator : AbstractValidator<GetOutputLabelQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetOutputLabelQueryValidator"/> class.</summary>
    public GetOutputLabelQueryValidator()
    {
        _ = RuleFor(q => q.Format)
            .Must(f => f is null || string.Equals(f, "svg", StringComparison.Ordinal) || string.Equals(f, "png", StringComparison.Ordinal))
            .WithMessage("The selected format is invalid.")
            .OverridePropertyName("format");
    }
}
