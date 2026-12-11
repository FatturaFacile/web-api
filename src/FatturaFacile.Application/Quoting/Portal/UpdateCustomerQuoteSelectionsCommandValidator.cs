// <copyright file="UpdateCustomerQuoteSelectionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// Validates <see cref="UpdateCustomerQuoteSelectionsCommand"/>.
/// </summary>
public sealed class UpdateCustomerQuoteSelectionsCommandValidator : AbstractValidator<UpdateCustomerQuoteSelectionsCommand>
{
    /// <summary>The most lines a customer can choose on.</summary>
    public const int MaxSelections = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateCustomerQuoteSelectionsCommandValidator"/> class.
    /// </summary>
    public UpdateCustomerQuoteSelectionsCommandValidator()
    {
        _ = RuleFor(c => c.Selections)
            .NotNull()
            .WithMessage("The selections field is required.")
            .OverridePropertyName("selections");
        _ = RuleFor(c => c.Selections)
            .Must(selections => selections!.Count <= MaxSelections)
            .When(c => c.Selections is not null)
            .WithMessage("The selections field must not have more than 500 items.")
            .OverridePropertyName("selections");
        _ = RuleFor(c => c)
            .Custom((command, context) =>
            {
                foreach (var key in command.Selections?.Keys ?? [])
                {
                    if (!Guid.TryParse(key, out _))
                    {
                        context.AddFailure("selections." + key, "The selections." + key + " field is not a valid line.");
                    }
                }
            });
    }
}
