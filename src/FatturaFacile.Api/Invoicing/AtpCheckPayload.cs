// <copyright file="AtpCheckPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Orders;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of an ATP/CTP check request body: the candidate lines, reported as "lines.{index}.{field}", and the warehouse
/// of the lines that name none.
/// </summary>
public sealed class AtpCheckPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CheckSalesOrderAtpQuery _query;

    private AtpCheckPayload(JsonFieldReader reader, CheckSalesOrderAtpQuery query)
    {
        _reader = reader;
        _query = query;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static AtpCheckPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var lines = reader.ReadArray(body, "lines").Select((item, index) => ReadLine(reader, item, index));
        var query = new CheckSalesOrderAtpQuery(lines.Value, reader.ReadGuid(body, "warehouse_id").Value);
        return new AtpCheckPayload(reader, query);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<CheckSalesOrderAtpQuery> EnsureTypesAsync(IValidator<CheckSalesOrderAtpQuery> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_query, validator, cancellationToken);

    private static AtpCheckLineInput ReadLine(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
        return new AtpCheckLineInput(
            reader.ReadGuid(item, "product_id", key + ".product_id").Value,
            reader.ReadDecimal(item, "quantity", key + ".quantity").Value,
            reader.ReadGuid(item, "warehouse_id", key + ".warehouse_id").Value,
            reader.ReadDateOnly(item, "requested_date", key + ".requested_date").Value);
    }
}
