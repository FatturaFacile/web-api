// <copyright file="CalculateUsSalesTaxPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of the sales tax calculation (Laravel "UsTaxController@calculate"): "state", "date", "taxable_amount", "shipping_amount",
/// "county", "city", "zip" and "customer_id".
/// </summary>
public sealed class CalculateUsSalesTaxPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CalculateUsSalesTaxQuery _query;

    private CalculateUsSalesTaxPayload(JsonFieldReader reader, CalculateUsSalesTaxQuery query)
    {
        _reader = reader;
        _query = query;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static CalculateUsSalesTaxPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var query = new CalculateUsSalesTaxQuery
        {
            State = reader.ReadString(body, "state").Value,
            Date = reader.ReadDateOnly(body, "date").Value,
            TaxableAmount = reader.ReadDecimal(body, "taxable_amount").Value,
            ShippingAmount = reader.ReadDecimal(body, "shipping_amount").Value,
            County = reader.ReadString(body, "county").Value,
            City = reader.ReadString(body, "city").Value,
            Zip = reader.ReadString(body, "zip").Value,
            CustomerId = reader.ReadGuid(body, "customer_id").Value,
        };
        return new CalculateUsSalesTaxPayload(reader, query);
    }

    /// <summary>
    /// Builds the query, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<CalculateUsSalesTaxQuery> ToQueryAsync(IValidator<CalculateUsSalesTaxQuery> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_query, validator, cancellationToken);
}
