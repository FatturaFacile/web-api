// <copyright file="ItalianVatF24Payloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianVat.F24;
using FluentValidation;

namespace FatturaFacile.Api.ItalianVat;

/// <summary>
/// Reads the bodies of the F24 endpoints.
/// </summary>
public static class ItalianVatF24Payloads
{
    /// <summary>Reads a payment.</summary>
    /// <param name="id">The F24 payment.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordItalianVatF24PaymentCommand> ReadPaymentAsync(Guid id, JsonElement body, IValidator<RecordItalianVatF24PaymentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordItalianVatF24PaymentCommand
        {
            Id = id,
            Amount = reader.ReadDecimal(body, "amount").Value,
            PaidAt = reader.ReadDate(body, "paid_at").Value,
            Reference = reader.ReadString(body, "reference").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
