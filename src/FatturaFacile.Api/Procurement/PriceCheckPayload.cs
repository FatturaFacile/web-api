// <copyright file="PriceCheckPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.PriceChecks;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// Reads the JSON body of "POST /procurement/price-checks": the order, the optional invoice, the day, the tolerance and the lines.
/// </summary>
public sealed class PriceCheckPayload
{
    private readonly JsonFieldReader _reader;

    private PriceCheckPayload(JsonFieldReader reader, PriceCheckInput input)
    {
        _reader = reader;
        Input = input;
    }

    /// <summary>
    /// Gets the request read from the body.
    /// </summary>
    public PriceCheckInput Input { get; }

    /// <summary>
    /// Reads the body; a field of the wrong type is remembered and reported with the validation errors.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PriceCheckPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var lines = reader.ReadArray(body, "lines").Value;
        var input = new PriceCheckInput
        {
            PurchaseOrderId = reader.ReadGuid(body, "purchase_order_id").Value,
            PassiveInvoiceId = reader.ReadGuid(body, "passive_invoice_id").Value,
            Date = reader.ReadDateOnly(body, "date").Value,
            TolerancePercent = reader.ReadDecimal(body, "tolerance_percent").Value,
            Lines = lines is null ? null : [.. lines.Select((item, index) => Line(reader, item, index))],
        };
        return new PriceCheckPayload(reader, input);
    }

    /// <summary>
    /// Builds the query, failing with every field error at once.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<CheckPurchasePricesQuery> EnsureAsync(IValidator<CheckPurchasePricesQuery> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CheckPurchasePricesQuery(Input), validator, cancellationToken);

    private static PriceCheckLineInput Line(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new PriceCheckLineInput
        {
            Code = reader.ReadString(item, "code", key + "code").Value,
            Description = reader.ReadString(item, "description", key + "description").Value,
            Quantity = reader.ReadDecimal(item, "quantity", key + "quantity").Value,
            UnitPrice = reader.ReadDecimal(item, "unit_price", key + "unit_price").Value,
        };
    }
}
