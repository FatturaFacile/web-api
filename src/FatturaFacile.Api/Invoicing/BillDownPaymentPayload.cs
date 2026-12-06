// <copyright file="BillDownPaymentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the request that issues a down-payment invoice, read with absent, null or value semantics.
/// </summary>
public sealed class BillDownPaymentPayload
{
    private readonly JsonFieldReader _reader;
    private readonly BillDownPaymentCommand _template;

    private BillDownPaymentPayload(JsonFieldReader reader, BillDownPaymentCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static BillDownPaymentPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new BillDownPaymentCommand(Guid.Empty)
        {
            Percentage = reader.ReadDecimal(body, "percentage"),
            Amount = reader.ReadDecimal(body, "amount"),
            Overrides = BillingOverridesReader.Read(reader, body),
        };
        return new BillDownPaymentPayload(reader, template);
    }

    /// <summary>
    /// Builds the command, refusing the type errors found while reading.
    /// </summary>
    /// <param name="orderId">The order identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<BillDownPaymentCommand> EnsureTypesAsync(Guid orderId, IValidator<BillDownPaymentCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { OrderId = orderId }, validator, cancellationToken);
}
