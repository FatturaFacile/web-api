// <copyright file="CreateGelatoOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Orders;

/// <summary>
/// Validates <see cref="CreateGelatoOrderCommand"/>.
/// </summary>
public sealed class CreateGelatoOrderCommandValidator : AbstractValidator<CreateGelatoOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateGelatoOrderCommandValidator"/> class.
    /// </summary>
    public CreateGelatoOrderCommandValidator()
    {
        _ = RuleFor(x => x.Kind.Value)
            .NotEmpty().WithMessage("The kind field is required.")
            .Must(GelatoOrderKinds.IsValid).WithMessage("The selected kind is invalid.");

        _ = RuleFor(x => x.CustomerName.Value)
            .NotEmpty().WithMessage("The customer_name field is required.")
            .MaximumLength(160);

        _ = RuleFor(x => x.CustomerPhone.Value)
            .MaximumLength(40)
            .When(x => x.CustomerPhone.Value is not null);

        _ = RuleFor(x => x.Components.Value)
            .NotNull().WithMessage("The components field is required.")
            .Must(c => c is { Count: >= 1 and <= 100 })
            .WithMessage("The components field must have between 1 and 100 items.");

        _ = RuleForEach(x => x.Components.Value)
            .ChildRules(component =>
            {
                _ = component.RuleFor(c => c.Label).MaximumLength(160).When(c => c.Label is not null);
                _ = component.RuleFor(c => c.Grams).InclusiveBetween(0m, 100_000m).When(c => c.Grams.HasValue);
                _ = component.RuleFor(c => c.Quantity).InclusiveBetween(0m, 10_000m).When(c => c.Quantity.HasValue);
                _ = component.RuleFor(c => c.UnitCost).InclusiveBetween(0m, 100_000m).When(c => c.UnitCost.HasValue);
            })
            .When(x => x.Components.Value is not null);

        _ = RuleFor(x => x.TotalPrice.Value)
            .NotNull().WithMessage("The total_price field is required.")
            .InclusiveBetween(0m, 1_000_000m);

        _ = RuleFor(x => x.Notes.Value)
            .MaximumLength(2000)
            .When(x => x.Notes.Value is not null);
    }
}
