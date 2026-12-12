// <copyright file="QuoteCarrierRatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Validates <see cref="QuoteCarrierRatesCommand"/> (the legacy "QuoteShipmentRatesRequest").
/// </summary>
public sealed class QuoteCarrierRatesCommandValidator : AbstractValidator<QuoteCarrierRatesCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="QuoteCarrierRatesCommandValidator"/> class.
    /// </summary>
    public QuoteCarrierRatesCommandValidator()
    {
        this.BetweenInt(c => c.PackagesCount.Value, "packages_count", 1, 99);
        this.Between(c => c.GrossWeightKg.Value, "gross_weight_kg", min: 0m, max: null);
        _ = RuleFor(c => c.Recipient.Value)
            .NotNull()
            .WithMessage("The recipient field is required.")
            .OverridePropertyName("recipient");
        _ = When(c => c.Recipient.Value is not null, () => RuleFor(c => c.Recipient.Value!).Custom((recipient, context) => CarrierRecipientRules.Check(recipient, context)));
    }
}
