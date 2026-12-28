// <copyright file="AddTicketTypeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Validates <see cref="AddTicketTypeCommand"/>.</summary>
public sealed class AddTicketTypeCommandValidator : AbstractValidator<AddTicketTypeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddTicketTypeCommandValidator"/> class.</summary>
    public AddTicketTypeCommandValidator()
    {
        _ = RuleFor(x => x.Name).NotEmpty().MaximumLength(255).OverridePropertyName("name");
        _ = RuleFor(x => x.Price).GreaterThanOrEqualTo(0m).LessThan(10_000_000_000m).PrecisionScale(12, 2, ignoreTrailingZeros: true).OverridePropertyName("price");
        _ = RuleFor(x => x.Quantity).GreaterThanOrEqualTo(1).OverridePropertyName("quantity");
    }
}
