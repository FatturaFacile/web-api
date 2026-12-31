// <copyright file="CreateCustomsConsolidationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>Validates <see cref="CreateCustomsConsolidationCommand"/>.</summary>
public sealed class CreateCustomsConsolidationCommandValidator : AbstractValidator<CreateCustomsConsolidationCommand>
{
    private const decimal Highest = 999_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="CreateCustomsConsolidationCommandValidator"/> class.</summary>
    public CreateCustomsConsolidationCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Reference.Value))
            {
                CustomsChecks.Required(context, "reference");
            }

            CustomsChecks.Text(context, "reference", command.Reference, 40);
            CustomsChecks.Text(context, "carrier_name", command.CarrierName, 120);
            if (command.FreightCost.Value is null)
            {
                CustomsChecks.Required(context, "freight_cost");
            }

            CustomsChecks.Range(context, "freight_cost", command.FreightCost.Value, 0, Highest);
            if (string.IsNullOrWhiteSpace(command.Currency.Value))
            {
                CustomsChecks.Required(context, "currency");
            }
            else if (command.Currency.Value.Length != 3 || !command.Currency.Value.All(char.IsAsciiLetter))
            {
                context.AddFailure("currency", "The currency field must be 3 letters.");
            }
        });
    }
}
