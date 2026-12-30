// <copyright file="AcceptCustomsShipmentRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Validates <see cref="AcceptCustomsShipmentRequestCommand"/>.</summary>
public sealed class AcceptCustomsShipmentRequestCommandValidator : AbstractValidator<AcceptCustomsShipmentRequestCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AcceptCustomsShipmentRequestCommandValidator"/> class.</summary>
    public AcceptCustomsShipmentRequestCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Currency.Value))
            {
                CustomsChecks.Required(context, "currency");
            }
            else if (command.Currency.Value.Length != 3)
            {
                context.AddFailure("currency", "The currency field must be 3 characters.");
            }
        });
    }
}
