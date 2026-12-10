// <copyright file="ListShiftsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Validates <see cref="ListShiftsQuery"/>.
/// </summary>
public sealed class ListShiftsQueryValidator : AbstractValidator<ListShiftsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListShiftsQueryValidator"/> class.</summary>
    public ListShiftsQueryValidator()
    {
        _ = RuleFor(q => q.To)
            .GreaterThanOrEqualTo(q => q.From)
            .WithMessage("The to field must be a date after or equal to from.")
            .When(q => q.From is not null && q.To is not null)
            .OverridePropertyName("to");
    }
}
