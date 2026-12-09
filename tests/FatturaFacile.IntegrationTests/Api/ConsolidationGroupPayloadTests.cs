// <copyright file="ConsolidationGroupPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ConsolidationGroupPayloadTests
{
    [Fact]
    public async Task Save_ReadsEveryField()
    {
        var id = Guid.NewGuid();
        const string Body = /*lang=json,strict*/ """{ "name": " Group ", "group_currency": "eur", "translation_reserve_code": "T", "consolidation_difference_code": "D", "equity_method_result_code": "R", "equity_method_reserve_code": "S", "elimination_difference_policy": "keep_difference", "goodwill_method": "straight_line", "goodwill_amortisation_years": 10, "require_account_mapping": true, "synthetic_accounts": { "goodwill": "GW", "deferred_tax": null }, "deferred_tax_on_unrealised_profit": false, "unrealised_profit_tax_rate": "24.5", "fair_value_first_year_rule": "full_year", "negative_goodwill_treatment": "immediate_income", "goodwill_translation": "closing", "is_active": false, "notes": "N" }""";

        var command = await ConsolidationGroupPayload.ReadSaveAsync(id, Json(Body), new Pass(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal(("Group", "eur", "T", "D", "R", "S"), (command.Name.Value, command.GroupCurrency.Value, command.TranslationReserveCode.Value, command.ConsolidationDifferenceCode.Value, command.EquityMethodResultCode.Value, command.EquityMethodReserveCode.Value));
        Assert.Equal(("keep_difference", "straight_line", 10, true, false, 24.5m), (command.EliminationDifferencePolicy.Value, command.GoodwillMethod.Value, command.GoodwillAmortisationYears.Value, command.RequireAccountMapping.Value, command.DeferredTaxOnUnrealisedProfit.Value, command.UnrealisedProfitTaxRate.Value));
        Assert.Equal(("full_year", "immediate_income", "closing", false, "N"), (command.FairValueFirstYearRule.Value, command.NegativeGoodwillTreatment.Value, command.GoodwillTranslation.Value, command.IsActive.Value, command.Notes.Value));
        Assert.Equal("GW", command.SyntheticAccounts.Value!["goodwill"]);
        Assert.Null(command.SyntheticAccounts.Value["deferred_tax"]);
        Assert.True(command.Notes.HasValue);
    }

    [Fact]
    public async Task Save_AnEmptyObjectLeavesEveryFieldAbsent()
    {
        var command = await ConsolidationGroupPayload.ReadSaveAsync(id: null, Json("{}"), new Pass(), CancellationToken.None);

        Assert.Equal(new SaveConsolidationGroupCommand(), command);
        Assert.False(command.Name.HasValue);
        Assert.False(command.SyntheticAccounts.HasValue);
    }

    [Fact]
    public async Task Save_AnExplicitNullIsAPresentNull()
    {
        var command = await ConsolidationGroupPayload.ReadSaveAsync(
            Guid.NewGuid(),
            Json(/*lang=json,strict*/ """{ "name": null, "goodwill_amortisation_years": null, "unrealised_profit_tax_rate": "", "synthetic_accounts": null, "notes": null }"""),
            new Pass(),
            CancellationToken.None);

        Assert.True(command.Name.HasValue);
        Assert.Null(command.Name.Value);
        Assert.True(command.GoodwillAmortisationYears.HasValue);
        Assert.Null(command.GoodwillAmortisationYears.Value);
        Assert.True(command.UnrealisedProfitTaxRate.HasValue);
        Assert.Null(command.UnrealisedProfitTaxRate.Value);
        Assert.True(command.SyntheticAccounts.HasValue);
        Assert.Null(command.SyntheticAccounts.Value);
        Assert.True(command.Notes.HasValue);
    }

    [Fact]
    public async Task Save_ReportsEveryTypeErrorAtOnce()
    {
        const string Body = /*lang=json,strict*/ """{ "name": 1, "group_currency": 2, "translation_reserve_code": [], "goodwill_method": 3, "goodwill_amortisation_years": "x", "require_account_mapping": "maybe", "deferred_tax_on_unrealised_profit": "maybe", "unrealised_profit_tax_rate": "abc", "is_active": "maybe", "notes": {} }""";

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ConsolidationGroupPayload.ReadSaveAsync(null, Json(Body), new Pass(), CancellationToken.None));

        Assert.Equal(
            [
                "deferred_tax_on_unrealised_profit",
                "goodwill_amortisation_years",
                "goodwill_method",
                "group_currency",
                "is_active",
                "name",
                "notes",
                "require_account_mapping",
                "translation_reserve_code",
                "unrealised_profit_tax_rate",
            ],
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Save_ReportsASyntheticAccountsThatIsNotAnObjectOrHasNonStringValues()
    {
        var notObject = await Assert.ThrowsAsync<RequestValidationException>(() => ConsolidationGroupPayload.ReadSaveAsync(null, Json(/*lang=json,strict*/ """{ "synthetic_accounts": [] }"""), new Pass(), CancellationToken.None));
        var badValue = await Assert.ThrowsAsync<RequestValidationException>(() => ConsolidationGroupPayload.ReadSaveAsync(null, Json(/*lang=json,strict*/ """{ "synthetic_accounts": { "goodwill": 5 } }"""), new Pass(), CancellationToken.None));

        Assert.Equal(["synthetic_accounts"], notObject.Errors.Keys);
        Assert.Equal(["synthetic_accounts.goodwill"], badValue.Errors.Keys);
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveConsolidationGroupCommand>;
}
