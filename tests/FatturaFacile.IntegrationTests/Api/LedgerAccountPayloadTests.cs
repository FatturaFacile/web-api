// <copyright file="LedgerAccountPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Accounts;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class LedgerAccountPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var parent = Guid.NewGuid();
        var vat = Guid.NewGuid();
        var cost = Guid.NewGuid();
        var payload = LedgerAccountPayload.Parse(Json($$"""{ "account_code": "1000", "name": "Cash", "account_name": "Cash 2", "description": "d", "account_class": "detail", "account_type": "asset", "normal_balance": "debit", "parent_account_id": "{{parent}}", "currency": "CHF", "vat_code_id": "{{vat}}", "default_cost_center_id": "{{cost}}", "open_items_enabled": true, "allowed_currencies": ["CHF", "EUR"], "is_postable": false, "is_reconciliation_account": true, "reconciliation_type": "bank", "allows_manual_posting": false, "is_cost_center_mandatory": true, "is_active": false, "template_code": "ch_kmu_pme", "statutory_code": "S1", "reporting_class": "cash" }"""));

        var command = await payload.EnsureTypesAsync(id: null, new Pass(), CancellationToken.None);

        Assert.Null(command.Id);
        Assert.Equal(("1000", "Cash", "Cash 2", "d", "detail"), (command.AccountCode.Value, command.Name.Value, command.AccountName.Value, command.Description.Value, command.AccountClass.Value));
        Assert.Equal(("asset", "debit", parent, "CHF"), (command.AccountType.Value, command.NormalBalance.Value, command.ParentAccountId.Value, command.Currency.Value));
        Assert.Equal((vat, cost, true), (command.VatCodeId.Value, command.DefaultCostCenterId.Value, command.OpenItemsEnabled.Value));
        Assert.Equal(["CHF", "EUR"], command.AllowedCurrencies.Value);
        Assert.Equal((false, true, "bank", false, true, false), (command.IsPostable.Value, command.IsReconciliationAccount.Value, command.ReconciliationType.Value, command.AllowsManualPosting.Value, command.IsCostCenterMandatory.Value, command.IsActive.Value));
        Assert.Equal(("ch_kmu_pme", "S1", "cash"), (command.TemplateCode.Value, command.StatutoryCode.Value, command.ReportingClass.Value));
    }

    [Fact]
    public async Task Parse_DistinguishesAbsentFromNull()
    {
        var command = await LedgerAccountPayload.Parse(Json(/*lang=json,strict*/ """{ "description": null }""")).EnsureTypesAsync(Guid.NewGuid(), new Pass(), CancellationToken.None);

        Assert.True(command.Description.HasValue);
        Assert.Null(command.Description.Value);
        Assert.False(command.Name.HasValue);
        Assert.NotNull(command.Id);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            LedgerAccountPayload.Parse(Json(/*lang=json,strict*/ """{ "account_code": 1, "is_postable": "x", "parent_account_id": "nope", "allowed_currencies": "EUR" }""")).EnsureTypesAsync(null, new Pass(), CancellationToken.None));

        Assert.Equal(["account_code", "allowed_currencies", "is_postable", "parent_account_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveLedgerAccountCommand>;
}
