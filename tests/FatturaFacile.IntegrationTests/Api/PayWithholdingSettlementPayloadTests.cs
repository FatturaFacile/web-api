// <copyright file="PayWithholdingSettlementPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Withholding;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class PayWithholdingSettlementPayloadTests
{
    [Fact]
    public async Task Parse_ReadsThePaymentDateAndTheBankAccount()
    {
        var bank = Guid.NewGuid();
        var id = Guid.NewGuid();

        var command = await PayWithholdingSettlementPayload.Parse(Json($$"""{ "payment_date": "2026-04-16", "bank_account_id": "{{bank}}" }""")).ToCommandAsync(id, new Pass(), CancellationToken.None);

        Assert.Equal((id, new DateOnly(2026, 4, 16), bank), (command.Id, command.PaymentDate, command.BankAccountId));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesTheFieldsUnset()
    {
        var command = await PayWithholdingSettlementPayload.Parse(Json("{}")).ToCommandAsync(Guid.NewGuid(), new Pass(), CancellationToken.None);

        Assert.Equal((null, null), (command.PaymentDate, command.BankAccountId));
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            PayWithholdingSettlementPayload.Parse(Json(/*lang=json,strict*/ """{ "payment_date": "16/04/2026", "bank_account_id": "no" }""")).ToCommandAsync(Guid.NewGuid(), new Pass(), CancellationToken.None));

        Assert.Equal(["bank_account_id", "payment_date"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<PayWithholdingSettlementCommand>;
}
