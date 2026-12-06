// <copyright file="InvoiceMatchRunPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the matching of one invoice: passive_invoice_id and purchase_order_id.
/// </summary>
public sealed class InvoiceMatchRunPayload
{
    private readonly JsonFieldReader _reader;
    private readonly Guid? _invoiceId;
    private readonly Guid? _orderId;

    private InvoiceMatchRunPayload(JsonFieldReader reader, Guid? invoiceId, Guid? orderId)
    {
        _reader = reader;
        _invoiceId = invoiceId;
        _orderId = orderId;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static InvoiceMatchRunPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new InvoiceMatchRunPayload(reader, reader.ReadGuid(body, "passive_invoice_id").Value, reader.ReadGuid(body, "purchase_order_id").Value);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RunInvoiceMatchCommand> EnsureAsync(IValidator<RunInvoiceMatchCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RunInvoiceMatchCommand(_invoiceId, _orderId), validator, cancellationToken);
}
