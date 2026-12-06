// <copyright file="ReturnCreditNotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body that links the credit note of the supplier to a return: the received document and/or its reference.
/// </summary>
public sealed class ReturnCreditNotePayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreditNoteInput _input;

    private ReturnCreditNotePayload(JsonFieldReader reader, CreditNoteInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body (an absent or empty body has no fields); values of the wrong type are remembered and reported with the
    /// rule violations.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static ReturnCreditNotePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new CreditNoteInput
        {
            PassiveInvoiceId = reader.ReadGuid(body, "passive_invoice_id").Value,
            CreditNoteReference = reader.ReadString(body, "credit_note_reference").Value,
        };
        return new ReturnCreditNotePayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The return of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RecordReturnCreditNoteCommand> EnsureAsync(Guid id, IValidator<RecordReturnCreditNoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RecordReturnCreditNoteCommand(id, _input), validator, cancellationToken);
}
