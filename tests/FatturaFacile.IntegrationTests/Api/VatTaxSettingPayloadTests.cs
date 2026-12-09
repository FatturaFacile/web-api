// <copyright file="VatTaxSettingPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.TaxSettings;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class VatTaxSettingPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var account = Guid.NewGuid();
        var payload = VatTaxSettingPayload.Parse(Json($$"""{ "periodicity": "monthly", "regime": "effective", "sss_rate_1": 6.5, "sss_rate_2": 7, "flat_tax_rates": [1, 2], "flat_rate_adjustment_account_id": "{{account}}", "acquisition_tax_account_id": "{{account}}", "output_vat_account_ids": ["{{account}}"], "input_vat_account_ids": ["{{account}}"], "settlement_account_id": "{{account}}", "interest_expense_account_id": "{{account}}", "declarant_tax_code": "ABC123", "declarant_role_code": "1", "carry_over_below_minimum": false, "mwst_basis": "agreed", "lipe_prorata_percent": 50, "lipe_advance_amount": 10.25 }"""));

        var command = await payload.EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.Equal(("monthly", "effective", 6.5m, 7m), (command.Periodicity.Value, command.Regime.Value, command.SssRate1.Value, command.SssRate2.Value));
        Assert.Equal(account, command.SettlementAccountId.Value);
        Assert.Equal([account.ToString()], command.OutputVatAccountIds.Value!);
        Assert.Equal(JsonValueKind.Array, command.FlatTaxRates.Value!.Value.ValueKind);
        Assert.Equal(("ABC123", "1", false, "agreed", 50m, 10.25m), (command.DeclarantTaxCode.Value, command.DeclarantRoleCode.Value, command.CarryOverBelowMinimum.Value, command.MwstBasis.Value, command.LipeProrataPercent.Value, command.LipeAdvanceAmount.Value));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await VatTaxSettingPayload.Parse(Json("{}")).EnsureTypesAsync(new Pass(), CancellationToken.None);

        Assert.False(command.Periodicity.HasValue);
        Assert.False(command.FlatTaxRates.HasValue);
        Assert.False(command.OutputVatAccountIds.HasValue);
        Assert.False(command.CarryOverBelowMinimum.HasValue);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            VatTaxSettingPayload.Parse(Json(/*lang=json,strict*/ """{ "periodicity": 1, "sss_rate_1": "x", "flat_tax_rates": 5, "settlement_account_id": "no", "output_vat_account_ids": "no", "carry_over_below_minimum": "x", "lipe_advance_amount": "y" }""")).EnsureTypesAsync(new Pass(), CancellationToken.None));

        Assert.Contains("periodicity", error.Errors.Keys);
        Assert.Contains("sss_rate_1", error.Errors.Keys);
        Assert.Contains("settlement_account_id", error.Errors.Keys);
        Assert.Contains("carry_over_below_minimum", error.Errors.Keys);
        Assert.Contains("lipe_advance_amount", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<UpdateVatTaxSettingCommand>;
}
