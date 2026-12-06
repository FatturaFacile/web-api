// <copyright file="PurchasePricingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a pricing preview request: quantity, unit_price, discount_cascade, uom_conversion_factor, exchange_rate and
/// tax_rate.
/// </summary>
public sealed class PurchasePricingPayload
{
    private readonly JsonFieldReader _reader;
    private readonly PurchasePricingInput _input;

    private PurchasePricingPayload(JsonFieldReader reader, PurchasePricingInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PurchasePricingPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new PurchasePricingInput
        {
            Quantity = reader.ReadDecimal(body, "quantity"),
            UnitPrice = reader.ReadDecimal(body, "unit_price"),
            DiscountCascade = reader.ReadDecimalList(body, "discount_cascade"),
            UomConversionFactor = reader.ReadDecimal(body, "uom_conversion_factor"),
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate"),
            TaxRate = reader.ReadDecimal(body, "tax_rate"),
        };
        return new PurchasePricingPayload(reader, input);
    }

    /// <summary>
    /// Builds the query once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<PreviewOrderPricingQuery> EnsureAsync(IValidator<PreviewOrderPricingQuery> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new PreviewOrderPricingQuery(_input), validator, cancellationToken);
}
