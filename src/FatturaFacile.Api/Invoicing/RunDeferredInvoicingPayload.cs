// <copyright file="RunDeferredInvoicingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the request that runs the deferred billing, read with absent, null or value semantics.
/// </summary>
public sealed class RunDeferredInvoicingPayload
{
    private readonly JsonFieldReader _reader;
    private readonly RunDeferredInvoicingCommand _template;

    private RunDeferredInvoicingPayload(JsonFieldReader reader, RunDeferredInvoicingCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static RunDeferredInvoicingPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new RunDeferredInvoicingCommand
        {
            UpToDate = reader.ReadDateOnly(body, "up_to_date"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            Date = reader.ReadDateOnly(body, "date"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
        };
        return new RunDeferredInvoicingPayload(reader, template);
    }

    /// <summary>
    /// Builds the command, refusing the type errors found while reading.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RunDeferredInvoicingCommand> EnsureTypesAsync(IValidator<RunDeferredInvoicingCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template, validator, cancellationToken);
}
