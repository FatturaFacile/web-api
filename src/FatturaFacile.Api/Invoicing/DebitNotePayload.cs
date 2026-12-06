// <copyright file="DebitNotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Application.Sales.CreditNotes;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of a debit note request body.
/// </summary>
public sealed class DebitNotePayload
{
    private readonly JsonFieldReader _reader;
    private readonly IssueDebitNoteCommand _command;

    private DebitNotePayload(JsonFieldReader reader, IssueDebitNoteCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static DebitNotePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new IssueDebitNoteCommand
        {
            OriginalInvoiceId = reader.ReadGuid(body, "original_invoice_id"),
            Date = reader.ReadDateOnly(body, "date"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            Notes = reader.ReadString(body, "notes"),
            Items = InvoiceLinePayload.ReadItems(reader, body),
        };
        return new DebitNotePayload(reader, command);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<IssueDebitNoteCommand> EnsureTypesAsync(IValidator<IssueDebitNoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
