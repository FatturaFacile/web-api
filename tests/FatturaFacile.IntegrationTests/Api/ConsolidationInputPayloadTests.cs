// <copyright file="ConsolidationInputPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ConsolidationInputPayloadTests
{
    [Fact]
    public async Task AccountMapping_ReadsEveryField()
    {
        var group = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var account = Guid.NewGuid();
        var body = $$"""{ "member_tenant_id": "{{tenant}}", "account_id": "{{account}}", "group_account_code": " 1000 ", "group_account_name": "Cash" }""";

        var command = await ConsolidationInputPayload.ReadAccountMappingAsync(group, Json(body), new PassMapping(), CancellationToken.None);

        Assert.Equal(group, command.GroupId);
        Assert.Equal((tenant, account, "1000", "Cash"), (command.MemberTenantId, command.AccountId, command.GroupAccountCode, command.GroupAccountName));
    }

    [Fact]
    public async Task AccountMapping_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var group = Guid.NewGuid();

        var command = await ConsolidationInputPayload.ReadAccountMappingAsync(group, Json("{}"), new PassMapping(), CancellationToken.None);

        Assert.Equal(new CreateConsolidationAccountMappingCommand(group), command);
    }

    [Fact]
    public async Task AccountMapping_ReportsEveryTypeErrorAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            ConsolidationInputPayload.ReadAccountMappingAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "member_tenant_id": 1, "account_id": "x", "group_account_code": 2, "group_account_name": [] }"""), new PassMapping(), CancellationToken.None));

        Assert.Equal(["account_id", "group_account_code", "group_account_name", "member_tenant_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Acquisition_ReadsEveryFieldAndEveryAdjustment()
    {
        var group = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var body = $$"""{ "member_tenant_id": "{{tenant}}", "acquisition_date": "2026-03-31", "cost": "900", "net_assets_at_acquisition": 1000, "acquired_percentage": 80.5, "expected_future_charges": 40, "provision_release_years": 4, "input_currency": "CHF", "recognise_deferred_tax": true, "deferred_tax_rate": 24, "fair_value_adjustments": [ { "account_code": "2000", "account_name": "Land", "account_type": "asset", "amount": "120.5", "useful_life_years": 10 }, { "account_code": "3000", "account_type": "liability", "amount": -20 } ] }""";

        var command = await ConsolidationInputPayload.ReadAcquisitionAsync(group, Json(body), new PassAcquisition(), CancellationToken.None);

        Assert.Equal(group, command.GroupId);
        Assert.Equal((tenant, new DateOnly(2026, 3, 31), 900m, 1000m, 80.5m), (command.MemberTenantId, command.AcquisitionDate, command.Cost, command.NetAssetsAtAcquisition, command.AcquiredPercentage));
        Assert.Equal((40m, 4, "CHF", true, 24m), (command.ExpectedFutureCharges, command.ProvisionReleaseYears, command.InputCurrency, command.RecogniseDeferredTax, command.DeferredTaxRate));
        Assert.Equal(new ConsolidationFairValueInput("2000", "Land", "asset", 120.5m, 10), command.FairValueAdjustments![0]);
        Assert.Equal(new ConsolidationFairValueInput("3000", null, "liability", -20m, null), command.FairValueAdjustments[1]);
    }

    [Fact]
    public async Task Acquisition_WithoutAdjustmentsReadsNull()
    {
        var group = Guid.NewGuid();

        var empty = await ConsolidationInputPayload.ReadAcquisitionAsync(group, Json("{}"), new PassAcquisition(), CancellationToken.None);
        var nothing = await ConsolidationInputPayload.ReadAcquisitionAsync(group, Json(/*lang=json,strict*/ """{ "fair_value_adjustments": null }"""), new PassAcquisition(), CancellationToken.None);

        Assert.Equal(new CreateConsolidationAcquisitionCommand(group), empty);
        Assert.Null(nothing.FairValueAdjustments);
    }

    [Fact]
    public async Task Acquisition_ReportsEveryTypeErrorAtOnce()
    {
        const string Body = /*lang=json,strict*/ """{ "member_tenant_id": 1, "acquisition_date": "nope", "cost": "a", "net_assets_at_acquisition": "b", "acquired_percentage": "c", "expected_future_charges": "d", "provision_release_years": "e", "input_currency": 5, "recognise_deferred_tax": "maybe", "deferred_tax_rate": "f" }""";

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ConsolidationInputPayload.ReadAcquisitionAsync(Guid.NewGuid(), Json(Body), new PassAcquisition(), CancellationToken.None));

        Assert.Equal(
            [
                "acquired_percentage",
                "acquisition_date",
                "cost",
                "deferred_tax_rate",
                "expected_future_charges",
                "input_currency",
                "member_tenant_id",
                "net_assets_at_acquisition",
                "provision_release_years",
                "recognise_deferred_tax",
            ],
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Acquisition_ReportsAdjustmentTypeErrorsUnderTheIndexOfTheRow()
    {
        const string Body = /*lang=json,strict*/ """{ "fair_value_adjustments": [ { "account_code": "ok", "account_type": "asset", "amount": 1 }, { "account_code": 1, "account_name": 2, "account_type": 3, "amount": "x", "useful_life_years": "y" } ] }""";

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ConsolidationInputPayload.ReadAcquisitionAsync(Guid.NewGuid(), Json(Body), new PassAcquisition(), CancellationToken.None));

        Assert.Equal(
            [
                "fair_value_adjustments.1.account_code",
                "fair_value_adjustments.1.account_name",
                "fair_value_adjustments.1.account_type",
                "fair_value_adjustments.1.amount",
                "fair_value_adjustments.1.useful_life_years",
            ],
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Acquisition_ReportsAdjustmentsThatAreNotAnArray()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            ConsolidationInputPayload.ReadAcquisitionAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "fair_value_adjustments": "x" }"""), new PassAcquisition(), CancellationToken.None));

        Assert.Equal(["fair_value_adjustments"], error.Errors.Keys);
    }

    [Fact]
    public async Task Impairment_ReadsEveryField()
    {
        var acquisition = Guid.NewGuid();

        var command = await ConsolidationInputPayload.ReadImpairmentAsync(acquisition, Json(/*lang=json,strict*/ """{ "fiscal_year": "2026", "amount": "12.5" }"""), new PassImpairment(), CancellationToken.None);

        Assert.Equal(acquisition, command.AcquisitionId);
        Assert.Equal((2026, 12.5m), (command.FiscalYear, command.Amount));
    }

    [Fact]
    public async Task Impairment_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var acquisition = Guid.NewGuid();

        var command = await ConsolidationInputPayload.ReadImpairmentAsync(acquisition, Json("{}"), new PassImpairment(), CancellationToken.None);

        Assert.Equal(new AddGoodwillImpairmentCommand(acquisition), command);
    }

    [Fact]
    public async Task Impairment_ReportsEveryTypeErrorAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            ConsolidationInputPayload.ReadImpairmentAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "fiscal_year": "x", "amount": "y" }"""), new PassImpairment(), CancellationToken.None));

        Assert.Equal(["amount", "fiscal_year"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Dividend_ReadsEveryField()
    {
        var group = Guid.NewGuid();
        var (payer, receiver, income, equity) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var body = $$"""{ "payer_tenant_id": "{{payer}}", "receiver_tenant_id": "{{receiver}}", "dividend_date": "2026-03-31", "amount": 12.5, "income_account_id": "{{income}}", "equity_account_id": "{{equity}}" }""";

        var command = await ConsolidationInputPayload.ReadDividendAsync(group, Json(body), new PassDividend(), CancellationToken.None);

        Assert.Equal(group, command.GroupId);
        Assert.Equal((payer, receiver, new DateOnly(2026, 3, 31), 12.5m, income, equity), (command.PayerTenantId, command.ReceiverTenantId, command.DividendDate, command.Amount, command.IncomeAccountId, command.EquityAccountId));
    }

    [Fact]
    public async Task Dividend_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var group = Guid.NewGuid();

        var command = await ConsolidationInputPayload.ReadDividendAsync(group, Json("{}"), new PassDividend(), CancellationToken.None);

        Assert.Equal(new CreateIntragroupDividendCommand(group), command);
    }

    [Fact]
    public async Task Dividend_ReportsEveryTypeErrorAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            ConsolidationInputPayload.ReadDividendAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "payer_tenant_id": 1, "receiver_tenant_id": "x", "dividend_date": "nope", "amount": "y", "income_account_id": 2, "equity_account_id": [] }"""), new PassDividend(), CancellationToken.None));

        Assert.Equal(["amount", "dividend_date", "equity_account_id", "income_account_id", "payer_tenant_id", "receiver_tenant_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Transaction_ReadsEveryFieldAndCapitalisesTheCurrency()
    {
        var group = Guid.NewGuid();
        var (relation, seller, buyer, asset, profit, depreciation) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var body = $$"""{ "relation_id": "{{relation}}", "seller_tenant_id": "{{seller}}", "buyer_tenant_id": "{{buyer}}", "asset_type": "fixed_asset", "description": "Machine", "transaction_date": "2026-02-01", "currency": " chf ", "sale_price": 150, "seller_cost": 100, "margin_amount": 50, "remaining_percentage": 80, "opening_remaining_percentage": 90, "useful_life_years": 5, "asset_account_id": "{{asset}}", "profit_account_id": "{{profit}}", "depreciation_account_id": "{{depreciation}}" }""";

        var command = await ConsolidationInputPayload.ReadTransactionAsync(group, Json(body), new PassTransaction(), CancellationToken.None);

        Assert.Equal(group, command.GroupId);
        Assert.Equal((relation, seller, buyer, "fixed_asset", "Machine", new DateOnly(2026, 2, 1), "CHF"), (command.RelationId, command.SellerTenantId, command.BuyerTenantId, command.AssetType, command.Description, command.TransactionDate, command.Currency));
        Assert.Equal((150m, 100m, 50m, 80m, 90m, 5), (command.SalePrice, command.SellerCost, command.MarginAmount, command.RemainingPercentage, command.OpeningRemainingPercentage, command.UsefulLifeYears));
        Assert.Equal((asset, profit, depreciation), (command.AssetAccountId, command.ProfitAccountId, command.DepreciationAccountId));
    }

    [Fact]
    public async Task Transaction_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var group = Guid.NewGuid();

        var command = await ConsolidationInputPayload.ReadTransactionAsync(group, Json("{}"), new PassTransaction(), CancellationToken.None);

        Assert.Equal(new CreateIntragroupTransactionCommand(group), command);
    }

    [Fact]
    public async Task Transaction_ReportsEveryTypeErrorAtOnce()
    {
        const string body = /*lang=json,strict*/ """{ "relation_id": 1, "seller_tenant_id": "x", "buyer_tenant_id": 2, "asset_type": 3, "description": [], "transaction_date": "nope", "currency": 4, "sale_price": "a", "seller_cost": "b", "margin_amount": "c", "remaining_percentage": "d", "opening_remaining_percentage": "e", "useful_life_years": "f", "asset_account_id": 5, "profit_account_id": 6, "depreciation_account_id": 7 }""";

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            ConsolidationInputPayload.ReadTransactionAsync(Guid.NewGuid(), Json(body), new PassTransaction(), CancellationToken.None));

        Assert.Equal(16, error.Errors.Count);
        Assert.Contains("currency", error.Errors.Keys);
        Assert.Contains("useful_life_years", error.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassMapping : AbstractValidator<CreateConsolidationAccountMappingCommand>;

    private sealed class PassAcquisition : AbstractValidator<CreateConsolidationAcquisitionCommand>;

    private sealed class PassImpairment : AbstractValidator<AddGoodwillImpairmentCommand>;

    private sealed class PassDividend : AbstractValidator<CreateIntragroupDividendCommand>;

    private sealed class PassTransaction : AbstractValidator<CreateIntragroupTransactionCommand>;
}
