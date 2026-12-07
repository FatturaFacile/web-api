// <copyright file="PayTaxSettlementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The body of the payment of a VAT settlement (Laravel "PayTaxSettlementRequest"): "payment_date" (required) and "bank_account_id".
/// </summary>
public sealed class PayTaxSettlementPayload
{
    private readonly JsonFieldReader _reader;
    private readonly DateOnly? _paymentDate;
    private readonly Guid? _bankAccountId;

    private PayTaxSettlementPayload(JsonFieldReader reader, DateOnly? paymentDate, Guid? bankAccountId)
    {
        _reader = reader;
        _paymentDate = paymentDate;
        _bankAccountId = bankAccountId;
    }

    /// <summary>
    /// Reads the body; a field of the wrong JSON type is kept as a type error.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PayTaxSettlementPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new PayTaxSettlementPayload(
            reader,
            reader.ReadDateOnly(body, "payment_date").Value,
            reader.ReadGuid(body, "bank_account_id").Value);
    }

    /// <summary>
    /// Builds the command, failing with the type errors and the rule violations together.
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<PayTaxSettlementCommand> ToCommandAsync(Guid id, IValidator<PayTaxSettlementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new PayTaxSettlementCommand(id) { PaymentDate = _paymentDate, BankAccountId = _bankAccountId }, validator, cancellationToken);
}
