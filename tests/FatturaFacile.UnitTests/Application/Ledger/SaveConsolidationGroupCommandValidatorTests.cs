// <copyright file="SaveConsolidationGroupCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveConsolidationGroupCommandValidatorTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsACreationWithNameAndCurrencyOnly() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));

    [Fact]
    public async Task Validate_AcceptsAChangeWithNothingSent() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(new SaveConsolidationGroupCommand(Guid.NewGuid()))));

    [Fact]
    public async Task Validate_RequiresTheNameAndTheCurrencyOnACreation()
    {
        var result = await Validator().ValidateAsync(new SaveConsolidationGroupCommand());

        Assert.Equal(["group_currency", "name"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The name field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The group currency field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_RequiresTheNameAndTheCurrencyWhenSentBlankOnAChange()
    {
        var result = await Validator().ValidateAsync(new SaveConsolidationGroupCommand(Guid.NewGuid()) { Name = new Optional<string?>(value: null), GroupCurrency = new Optional<string?>(string.Empty) });

        Assert.Equal(["group_currency", "name"], Properties(result));
    }

    [Fact]
    public async Task Validate_KeepsTheNameWithinItsLimit()
    {
        var result = await Validator().ValidateAsync(Valid() with { Name = new Optional<string?>(new string('x', ConsolidationGroup.NameMaxLength + 1)) });

        Assert.Equal(["name"], Properties(result));
        Assert.Equal("The name field must not be greater than 190 characters.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_TheNameIsUniqueExceptForTheGroupItself()
    {
        var group = _harness.AddGroup("Taken");

        var duplicate = await Validator().ValidateAsync(Valid() with { Name = new Optional<string?>("Taken") });
        var self = await Validator().ValidateAsync(new SaveConsolidationGroupCommand(group.Id) { Name = new Optional<string?>("Taken") });
        var other = await Validator().ValidateAsync(new SaveConsolidationGroupCommand(Guid.NewGuid()) { Name = new Optional<string?>("Taken") });

        Assert.Equal(["name"], Properties(duplicate));
        Assert.Equal(ConsolidationErrors.NameTakenMessage, duplicate.Errors[0].ErrorMessage);
        Assert.Empty(Properties(self));
        Assert.Equal(["name"], Properties(other));
    }

    [Theory]
    [InlineData("EU", "The group currency field must be 3 characters.")]
    [InlineData("EURO", "The group currency field must be 3 characters.")]
    [InlineData("E1R", "The group currency field must only contain letters.")]
    public async Task Validate_ChecksTheCurrencyShape(string currency, string message)
    {
        var result = await Validator().ValidateAsync(Valid() with { GroupCurrency = new Optional<string?>(currency) });

        Assert.Equal(["group_currency"], Properties(result));
        Assert.Equal(message, result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_KeepsTheCodesAndTheNotesWithinTheirLimits()
    {
        var code = new Optional<string?>(new string('c', ConsolidationGroup.CodeMaxLength + 1));
        var result = await Validator().ValidateAsync(Valid() with
        {
            TranslationReserveCode = code,
            ConsolidationDifferenceCode = code,
            EquityMethodResultCode = code,
            EquityMethodReserveCode = code,
            Notes = new Optional<string?>(new string('n', ConsolidationGroup.NotesMaxLength + 1)),
        });

        Assert.Equal(["consolidation_difference_code", "equity_method_reserve_code", "equity_method_result_code", "notes", "translation_reserve_code"], Properties(result));
    }

    [Fact]
    public async Task Validate_AllowsNullCodesOnACreationButNotOnAChange()
    {
        var nullCode = new Optional<string?>(value: null);
        var creation = await Validator().ValidateAsync(Valid() with { TranslationReserveCode = nullCode });
        var change = await Validator().ValidateAsync(new SaveConsolidationGroupCommand(Guid.NewGuid()) { TranslationReserveCode = nullCode });

        Assert.Empty(Properties(creation));
        Assert.Equal(["translation_reserve_code"], Properties(change));
        Assert.Equal("The translation reserve code field must be a string.", change.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_ChecksEveryPolicyAgainstItsVocabulary()
    {
        var bad = new Optional<string?>("nope");
        var result = await Validator().ValidateAsync(Valid() with
        {
            EliminationDifferencePolicy = bad,
            GoodwillMethod = bad,
            FairValueFirstYearRule = bad,
            NegativeGoodwillTreatment = bad,
            GoodwillTranslation = bad,
        });

        Assert.Equal(["elimination_difference_policy", "fair_value_first_year_rule", "goodwill_method", "goodwill_translation", "negative_goodwill_treatment"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected goodwill method is invalid.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_AcceptsKnownPoliciesAndNullPoliciesOnACreationOnly()
    {
        var nullPolicy = new Optional<string?>(value: null);
        var known = await Validator().ValidateAsync(Valid() with { GoodwillMethod = new Optional<string?>("straight_line") });
        var creation = await Validator().ValidateAsync(Valid() with { GoodwillMethod = nullPolicy });
        var change = await Validator().ValidateAsync(new SaveConsolidationGroupCommand(Guid.NewGuid()) { GoodwillMethod = nullPolicy });

        Assert.Empty(Properties(known));
        Assert.Empty(Properties(creation));
        Assert.Equal(["goodwill_method"], Properties(change));
    }

    [Fact]
    public async Task Validate_AllowsNullFlagsOnACreationButNotOnAChange()
    {
        var nullFlag = new Optional<bool?>(value: null);
        var creation = await Validator().ValidateAsync(Valid() with { RequireAccountMapping = nullFlag, DeferredTaxOnUnrealisedProfit = nullFlag, IsActive = nullFlag });
        var change = await Validator().ValidateAsync(new SaveConsolidationGroupCommand(Guid.NewGuid()) { RequireAccountMapping = nullFlag, DeferredTaxOnUnrealisedProfit = nullFlag, IsActive = nullFlag });

        Assert.Empty(Properties(creation));
        Assert.Equal(["deferred_tax_on_unrealised_profit", "is_active", "require_account_mapping"], Properties(change));
        Assert.Contains(change.Errors, e => string.Equals(e.ErrorMessage, "The is active field must be true or false.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_KeepsTheGoodwillYearsBetweenOneAndOneHundred()
    {
        var zero = await Validator().ValidateAsync(Valid() with { GoodwillAmortisationYears = new Optional<int?>(0) });
        var many = await Validator().ValidateAsync(Valid() with { GoodwillAmortisationYears = new Optional<int?>(101) });
        var fine = await Validator().ValidateAsync(Valid() with { GoodwillAmortisationYears = new Optional<int?>(100) });
        var cleared = await Validator().ValidateAsync(Valid() with { GoodwillAmortisationYears = new Optional<int?>(value: null) });

        Assert.Equal(["goodwill_amortisation_years"], Properties(zero));
        Assert.Equal(["goodwill_amortisation_years"], Properties(many));
        Assert.Empty(Properties(fine));
        Assert.Empty(Properties(cleared));
    }

    [Fact]
    public async Task Validate_KeepsTheTaxRateBetweenZeroAndOneHundredWithFourDecimals()
    {
        var negative = await Validator().ValidateAsync(Valid() with { UnrealisedProfitTaxRate = new Optional<decimal?>(-1m) });
        var high = await Validator().ValidateAsync(Valid() with { UnrealisedProfitTaxRate = new Optional<decimal?>(100.5m) });
        var decimals = await Validator().ValidateAsync(Valid() with { UnrealisedProfitTaxRate = new Optional<decimal?>(1.12345m) });
        var fine = await Validator().ValidateAsync(Valid() with { UnrealisedProfitTaxRate = new Optional<decimal?>(1.1234m) });
        var cleared = await Validator().ValidateAsync(Valid() with { UnrealisedProfitTaxRate = new Optional<decimal?>(value: null) });

        Assert.Equal("The unrealised profit tax rate field must be between 0 and 100.", negative.Errors[0].ErrorMessage);
        Assert.Equal(["unrealised_profit_tax_rate"], Properties(high));
        Assert.Equal("The unrealised profit tax rate field must have 0-4 decimal places.", decimals.Errors[0].ErrorMessage);
        Assert.Empty(Properties(fine));
        Assert.Empty(Properties(cleared));
    }

    [Fact]
    public async Task Validate_ChecksTheSyntheticAccountCodes()
    {
        var map = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["goodwill"] = new string('g', ConsolidationGroup.CodeMaxLength + 1),
            ["deferred_tax"] = null,
            ["minority_interest"] = "OK",
        };

        var result = await Validator().ValidateAsync(Valid() with { SyntheticAccounts = new Optional<IReadOnlyDictionary<string, string?>?>(map) });

        Assert.Equal(["synthetic_accounts.deferred_tax", "synthetic_accounts.goodwill"], Properties(result));
    }

    [Fact]
    public async Task Validate_AllowsANullSyntheticMapOnACreationButNotOnAChange()
    {
        var nullMap = new Optional<IReadOnlyDictionary<string, string?>?>(value: null);
        var creation = await Validator().ValidateAsync(Valid() with { SyntheticAccounts = nullMap });
        var change = await Validator().ValidateAsync(new SaveConsolidationGroupCommand(Guid.NewGuid()) { SyntheticAccounts = nullMap });

        Assert.Empty(Properties(creation));
        Assert.Equal(["synthetic_accounts"], Properties(change));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static SaveConsolidationGroupCommand Valid() =>
        new() { Name = new Optional<string?>("Group"), GroupCurrency = new Optional<string?>("EUR") };

    private SaveConsolidationGroupCommandValidator Validator() => new(_harness.Groups);
}
