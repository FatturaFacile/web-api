// <copyright file="IssueDeferredInvoicePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the request that issues a deferred invoice, read with absent, null or value semantics.
/// </summary>
public sealed class IssueDeferredInvoicePayload
{
    private readonly JsonFieldReader _reader;
    private readonly IssueDeferredInvoiceCommand _template;

    private IssueDeferredInvoicePayload(JsonFieldReader reader, IssueDeferredInvoiceCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static IssueDeferredInvoicePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new IssueDeferredInvoiceCommand
        {
            DeliveryNoteIds = reader.ReadStringList(body, "delivery_note_ids"),
            Overrides = BillingOverridesReader.Read(reader, body),
        };
        return new IssueDeferredInvoicePayload(reader, template);
    }

    /// <summary>
    /// Builds the command, refusing the type errors found while reading.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<IssueDeferredInvoiceCommand> EnsureTypesAsync(IValidator<IssueDeferredInvoiceCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template, validator, cancellationToken);
}
