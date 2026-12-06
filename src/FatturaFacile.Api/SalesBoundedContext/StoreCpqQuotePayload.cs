// <copyright file="StoreCpqQuotePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.Quotes;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/quotes" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class StoreCpqQuotePayload
{
    private readonly JsonFieldReader _reader;
    private readonly StoreCpqQuoteCommand _command;

    private StoreCpqQuotePayload(JsonFieldReader reader, StoreCpqQuoteCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static StoreCpqQuotePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new StoreCpqQuoteCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            OpportunityId = reader.ReadGuid(body, "opportunity_id"),
            QuoteNumber = reader.ReadString(body, "quote_number"),
            Title = reader.ReadString(body, "title"),
            ValidUntil = reader.ReadDateOnly(body, "valid_until"),
            Currency = reader.ReadString(body, "currency"),
            PaymentTermsCode = reader.ReadString(body, "payment_terms_code"),
            SignatureStandard = reader.ReadString(body, "signature_standard"),
            Lines = CpqQuoteLineReader.Read(reader, body, "lines"),
        };
        return new StoreCpqQuotePayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<StoreCpqQuoteCommand> EnsureTypesAsync(IValidator<StoreCpqQuoteCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
