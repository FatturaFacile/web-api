// <copyright file="BankReconciliationRulePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Banking;
using FatturaFacile.Application.Banking.Rules;
using FatturaFacile.Application.Exceptions;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class BankReconciliationRulePayloadTests
{
    private const string Full = /*lang=json,strict*/ "{\"name\":\"Fees\",\"priority\":3,\"is_active\":false,\"direction\":\"debit\",\"expected_amount\":10.5,\"amount_tolerance\":1,\"min_amount\":1,\"max_amount\":20,\"reference_contains\":\"r\",\"description_contains\":\"d\",\"counterparty_iban\":\"CH93\",\"counterparty_name_contains\":\"n\",\"category\":\"tax\",\"ledger_account_code\":\"6100\"}";

    [Fact]
    public async Task EnsureCreate_CarriesEveryFieldOfTheBody()
    {
        var payload = BankReconciliationRulePayload.Parse(Json(Full));

        var command = await payload.EnsureCreateAsync(new InlineValidator<CreateBankReconciliationRuleCommand>(), CancellationToken.None);

        Assert.Equal(("Fees", 3, false, "debit", 10.5m, "tax", "6100"), (command.Name.Value, command.Priority.Value, command.IsActive.Value, command.Direction.Value, command.ExpectedAmount.Value, command.Category.Value, command.LedgerAccountCode.Value));
        Assert.Equal((1m, 1m, 20m, "r", "d", "CH93", "n"), (command.AmountTolerance.Value, command.MinAmount.Value, command.MaxAmount.Value, command.ReferenceContains.Value, command.DescriptionContains.Value, command.CounterpartyIban.Value, command.CounterpartyNameContains.Value));
    }

    [Fact]
    public async Task EnsureUpdate_KeepsAbsentFieldsAbsentAndCarriesTheId()
    {
        var id = Guid.NewGuid();
        var payload = BankReconciliationRulePayload.Parse(Json(/*lang=json,strict*/ """{"priority":9,"direction":null}"""));

        var command = await payload.EnsureUpdateAsync(id, new InlineValidator<UpdateBankReconciliationRuleCommand>(), CancellationToken.None);

        Assert.Equal(id, command.RuleId);
        Assert.Equal((true, 9, true, null), (command.Priority.HasValue, command.Priority.Value, command.Direction.HasValue, command.Direction.Value));
        Assert.False(command.Name.HasValue);
    }

    [Fact]
    public async Task Ensure_RejectsAWrongTypeAsAValidationError()
    {
        var payload = BankReconciliationRulePayload.Parse(Json(/*lang=json,strict*/ """{"name":"Fees","category":"tax","priority":"abc","expected_amount":"x"}"""));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => payload.EnsureCreateAsync(new InlineValidator<CreateBankReconciliationRuleCommand>(), CancellationToken.None));

        Assert.Contains("priority", error.Errors.Keys);
        Assert.Contains("expected_amount", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);
}
