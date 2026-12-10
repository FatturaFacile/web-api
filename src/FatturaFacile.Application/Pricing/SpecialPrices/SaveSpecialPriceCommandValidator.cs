// <copyright file="SaveSpecialPriceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Pricing.SpecialPrices;

/// <summary>
/// Validates <see cref="SaveSpecialPriceCommand"/> (Laravel "SpecialPriceRequest": a PUT validates only the fields it sends).
/// </summary>
public sealed class SaveSpecialPriceCommandValidator : AbstractValidator<SaveSpecialPriceCommand>
{
    private readonly IRepository<Contact> _contacts;
    private readonly IProductLookup _products;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveSpecialPriceCommandValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contacts.</param>
    /// <param name="products">The product lookup.</param>
    public SaveSpecialPriceCommandValidator(IRepository<Contact> contacts, IProductLookup products)
    {
        _contacts = contacts;
        _products = products;
        _ = RuleFor(c => c).CustomAsync(async (command, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            await CheckAsync(failures, command, cancellationToken).ConfigureAwait(false);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void CheckPrice(List<ValidationFailure> failures, SaveSpecialPriceCommand command)
    {
        PricingRules.Price(failures, "fixed_price", command.FixedPrice, Presence.Optional);
        PricingRules.Cascade(failures, "discount_cascade", command.DiscountCascade);
        PricingRules.Mode(failures, "discount_mode", command.DiscountMode);
        PricingRules.Window(failures, command.ValidFrom, command.ValidTo);
        ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, PricingRules.ReasonMaxLength);
        if (command.Id is null && command.FixedPrice.Value is null && string.IsNullOrWhiteSpace(command.DiscountCascade.Value))
        {
            ContractRules.Add(failures, "fixed_price", "A special price needs a fixed price or a discount cascade.");
        }
    }

    private async Task CheckAsync(List<ValidationFailure> failures, SaveSpecialPriceCommand command, CancellationToken cancellationToken)
    {
        var presence = command.Id is null ? Presence.Required : Presence.RequiredWhenSent;
        if (ContractRules.Filled(failures, "customer_id", command.CustomerId, presence))
        {
            var customer = command.CustomerId.Value!.Value;
            if (!await _contacts.AnyAsync(c => c.Id == customer, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "customer_id", "The selected customer id is invalid.");
            }
        }

        if (ContractRules.Filled(failures, "product_id", command.ProductId, presence)
            && !await _products.ExistsAsync(command.ProductId.Value!.Value, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "product_id", "The selected product id is invalid.");
        }

        PricingRules.Currency(failures, "currency", command.Currency, presence);
        CheckPrice(failures, command);
    }
}
