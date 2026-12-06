// <copyright file="GetSalesKpisQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Kpis;

/// <summary>
/// Validates <see cref="GetSalesKpisQuery"/>: both dates are required and the end is not before the start.
/// </summary>
public sealed class GetSalesKpisQueryValidator : AbstractValidator<GetSalesKpisQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSalesKpisQueryValidator"/> class.
    /// </summary>
    public GetSalesKpisQueryValidator()
    {
        _ = RuleFor(q => q.From.Value)
            .NotNull()
            .WithMessage("The from field is required.")
            .OverridePropertyName("from");

        _ = RuleFor(q => q.To.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The to field is required.")
            .Must((query, to) => query.From.Value is { } from && to >= from)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}
