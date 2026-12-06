// <copyright file="BillDeliveryNotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Invoices;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the request that invoices a delivery note, read with absent, null or value semantics.
/// </summary>
public sealed class BillDeliveryNotePayload
{
    private readonly JsonFieldReader _reader;
    private readonly BillDeliveryNoteCommand _template;

    private BillDeliveryNotePayload(JsonFieldReader reader, BillDeliveryNoteCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static BillDeliveryNotePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new BillDeliveryNoteCommand(Guid.Empty) { Overrides = BillingOverridesReader.Read(reader, body) };
        return new BillDeliveryNotePayload(reader, template);
    }

    /// <summary>
    /// Builds the command, refusing the type errors found while reading.
    /// </summary>
    /// <param name="noteId">The delivery note identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<BillDeliveryNoteCommand> EnsureTypesAsync(Guid noteId, IValidator<BillDeliveryNoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { NoteId = noteId }, validator, cancellationToken);
}
