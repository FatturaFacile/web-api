// <copyright file="BillSalesOrderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the request that invoices a sales order, read with absent, null or value semantics.
/// </summary>
public sealed class BillSalesOrderPayload
{
    private readonly JsonFieldReader _reader;
    private readonly BillSalesOrderCommand _template;

    private BillSalesOrderPayload(JsonFieldReader reader, BillSalesOrderCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static BillSalesOrderPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new BillSalesOrderCommand(Guid.Empty)
        {
            Overrides = BillingOverridesReader.Read(reader, body),
            Lines = reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index)),
        };
        return new BillSalesOrderPayload(reader, template);
    }

    /// <summary>
    /// Builds the command, refusing the type errors found while reading.
    /// </summary>
    /// <param name="orderId">The order identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<BillSalesOrderCommand> EnsureTypesAsync(Guid orderId, IValidator<BillSalesOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { OrderId = orderId }, validator, cancellationToken);

    private static RequestedOrderLine ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
        return new RequestedOrderLine(
            reader.ReadGuid(line, "sales_order_item_id", key + ".sales_order_item_id").Value,
            reader.ReadDecimal(line, "quantity", key + ".quantity").Value);
    }
}
