// <copyright file="PayrollSettingsPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class PayrollSettingsPayloadTests
{
    [Fact]
    public async Task Parse_ReadsTheAccountsAndTheWageTypeMap()
    {
        var salary = Guid.NewGuid();
        var advance = Guid.NewGuid();

        var command = await PayrollSettingsPayload
            .Parse(Json($$"""{ "salary_expense_account_id": "{{salary}}", "rounding_account_id": null, "wage_type_accounts": { "ADVANCE": "{{advance}}" } }"""))
            .EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.Equal(2, command.Accounts.Count);
        Assert.Equal(salary, command.Accounts[PayrollAccountFields.SalaryExpense]);
        Assert.Null(command.Accounts[PayrollAccountFields.Rounding]);
        Assert.Equal(advance, command.WageTypeAccounts.Value!["ADVANCE"]);
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await PayrollSettingsPayload.Parse(Json("{}")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.Empty(command.Accounts);
        Assert.False(command.WageTypeAccounts.HasValue);
    }

    [Fact]
    public async Task Parse_KeepsANullWageTypeMap()
    {
        var command = await PayrollSettingsPayload.Parse(Json(/*lang=json,strict*/ """{ "wage_type_accounts": null }""")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.True(command.WageTypeAccounts.HasValue);
        Assert.Null(command.WageTypeAccounts.Value);
    }

    [Fact]
    public async Task Parse_KeepsABlankWageTypeEntryAsNull()
    {
        var command = await PayrollSettingsPayload.Parse(Json(/*lang=json,strict*/ """{ "wage_type_accounts": { "TFR": "" } }""")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.Null(command.WageTypeAccounts.Value!["TFR"]);
    }

    [Fact]
    public async Task Parse_ReportsEveryTypeErrorAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PayrollSettingsPayload
            .Parse(Json(/*lang=json,strict*/ """{ "salary_expense_account_id": "nope", "tax_payable_account_id": 5, "wage_type_accounts": { "TFR": "x", "OK": null } }"""))
            .EnsureTypesAsync(new Pass(), CancellationToken.None));

        Assert.Equal(["salary_expense_account_id", "tax_payable_account_id", "wage_type_accounts.TFR"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Parse_AWageTypeMapThatIsNotAnObjectIsATypeError()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => PayrollSettingsPayload
            .Parse(Json(/*lang=json,strict*/ """{ "wage_type_accounts": "x" }"""))
            .EnsureTypesAsync(new Pass(), CancellationToken.None));

        Assert.Equal("wage_type_accounts", Assert.Single(error.Errors.Keys));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<UpdatePayrollLedgerSettingsCommand>;
}
