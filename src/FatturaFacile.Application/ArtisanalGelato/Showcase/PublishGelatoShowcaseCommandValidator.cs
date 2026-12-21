// <copyright file="PublishGelatoShowcaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Validates <see cref="PublishGelatoShowcaseCommand"/>.
/// </summary>
public sealed class PublishGelatoShowcaseCommandValidator : AbstractValidator<PublishGelatoShowcaseCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PublishGelatoShowcaseCommandValidator"/> class.
    /// </summary>
    public PublishGelatoShowcaseCommandValidator()
    {
        _ = RuleFor(x => x.LocationKey)
            .NotEmpty()
            .MaximumLength(64);

        _ = RuleFor(x => x.Jurisdiction.Value)
            .Must(j => string.Equals(j, "IT", StringComparison.Ordinal) || string.Equals(j, "CH", StringComparison.Ordinal))
            .WithMessage("The selected jurisdiction must be IT or CH.")
            .When(x => x.Jurisdiction.Value is not null);

        _ = RuleFor(x => x.Slots.Value)
            .NotNull().WithMessage("The slots field is required.")
            .Must(s => s is { Count: >= 1 and <= 24 })
            .WithMessage("The slots field must contain between 1 and 24 items.");

        _ = RuleForEach(x => x.Slots.Value).ChildRules(slot =>
        {
            _ = slot.RuleFor(s => s.SlotNumber)
                .NotNull().WithMessage("The slot_number field is required.")
                .InclusiveBetween(1, 24);

            _ = slot.RuleFor(s => s.RecipeId)
                .NotNull().WithMessage("The recipe_id field is required.");
        }).When(x => x.Slots.Value is not null);
    }
}
