// <copyright file="ApplyCreditNotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.CreditNotes;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of a credit note application request body.
/// </summary>
public sealed class ApplyCreditNotePayload
{
    private readonly JsonFieldReader _reader;
    private readonly ApplyCreditNoteCommand _template;

    private ApplyCreditNotePayload(JsonFieldReader reader, ApplyCreditNoteCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ApplyCreditNotePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new ApplyCreditNoteCommand(Guid.Empty)
        {
            TargetInvoiceId = reader.ReadGuid(body, "target_invoice_id"),
            Amount = reader.ReadDecimal(body, "amount"),
        };
        return new ApplyCreditNotePayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="creditNoteId">The credit note to apply.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ApplyCreditNoteCommand> EnsureTypesAsync(Guid creditNoteId, IValidator<ApplyCreditNoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { CreditNoteId = creditNoteId }, validator, cancellationToken);
}
