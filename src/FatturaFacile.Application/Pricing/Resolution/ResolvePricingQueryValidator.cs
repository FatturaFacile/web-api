// <copyright file="ResolvePricingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// Validates <see cref="ResolvePricingQuery"/> (Laravel "ResolvePricingRequest").
/// </summary>
public sealed class ResolvePricingQueryValidator : AbstractValidator<ResolvePricingQuery>
{
    private readonly IRepository<Contact> _contacts;
    private readonly IRepository<CatalogProduct> _products;

    /// <summary>
    /// Initializes a new instance of the <see cref="ResolvePricingQueryValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contacts.</param>
    /// <param name="products">The catalogue products.</param>
    public ResolvePricingQueryValidator(IRepository<Contact> contacts, IRepository<CatalogProduct> products)
    {
        _contacts = contacts;
        _products = products;
        _ = RuleFor(q => q).CustomAsync(async (query, context, cancellationToken) =>
        {
            var failures = new List<ValidationFailure>();
            await CheckAsync(failures, query, cancellationToken).ConfigureAwait(false);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private async Task CheckAsync(List<ValidationFailure> failures, ResolvePricingQuery query, CancellationToken cancellationToken)
    {
        if (query.CustomerId.Value is { } customer && !await _contacts.AnyAsync(c => c.Id == customer, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "customer_id", "The selected customer id is invalid.");
        }

        PricingRules.Currency(failures, "currency", query.Currency, Presence.Required);
        ContractRules.OneOf(failures, "channel", query.Channel, Presence.Optional, PriceListChannels.All);
        await CheckLinesAsync(failures, query, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckLinesAsync(List<ValidationFailure> failures, ResolvePricingQuery query, CancellationToken cancellationToken)
    {
        if (query.Lines.Value is not { } lines)
        {
            ContractRules.Add(failures, "lines", "The lines field is required.");
            return;
        }

        if (lines.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field must have at least 1 items.");
        }
        else if (lines.Count > ResolveLineInput.MaxLines)
        {
            ContractRules.Add(failures, "lines", "The lines field must not have more than 200 items.");
        }

        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = lines[index];
            var productField = prefix + "product_id";
            if (ContractRules.Filled(failures, productField, line.ProductId, Presence.Required))
            {
                var productId = line.ProductId.Value!.Value;
                if (!await _products.AnyAsync(p => p.Id == productId, cancellationToken).ConfigureAwait(false))
                {
                    ContractRules.Add(failures, productField, $"The selected {ContractRules.Label(productField)} is invalid.");
                }
            }

            ContractRules.Amount(failures, prefix + "quantity", line.Quantity, Presence.Required, min: 0m, max: ResolveLineInput.MaxQuantity, minExclusive: true);
            PricingRules.Cascade(failures, prefix + "manual_discount_cascade", line.ManualDiscountCascade);
        }
    }
}
