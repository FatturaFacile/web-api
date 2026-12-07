// <copyright file="CreateConsolidationAcquisitionCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateConsolidationAcquisitionCommandValidatorTests
{
    private readonly ConsolidationHarness _harness = new();
    private readonly ConsolidationGroup _group;

    public CreateConsolidationAcquisitionCommandValidatorTests()
    {
        _group = _harness.AddGroup();
        _ = _harness.AddMember(_group, _harness.Parent);
    }

    [Fact]
    public async Task Validate_LeavesAnUnknownGroupToTheHandler() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { MemberTenantId = _harness.Outsider.Id, GroupId = Guid.NewGuid() })));

    [Fact]
    public async Task Validate_AcceptsACompleteCommand() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));

    [Fact]
    public async Task Validate_AcceptsTheLimits()
    {
        var result = await Validator().ValidateAsync(Valid() with
        {
            AcquiredPercentage = 100m,
            ProvisionReleaseYears = 100,
            DeferredTaxRate = 0m,
            InputCurrency = "Eur",
            FairValueAdjustments = [new ConsolidationFairValueInput("1", null, "asset", 1.2345m, 100)],
        });

        Assert.Empty(Properties(result));
    }

    [Fact]
    public async Task Validate_RequiresTheMemberTheDateAndTheNetAssets()
    {
        var result = await Validator().ValidateAsync(new CreateConsolidationAcquisitionCommand(_group.Id));

        Assert.Equal(["acquisition_date", "member_tenant_id", "net_assets_at_acquisition"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The member tenant id field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The acquisition date field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The net assets at acquisition field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_TheMemberMustBelongToTheGroup()
    {
        var result = await Validator().ValidateAsync(Valid() with { MemberTenantId = _harness.Outsider.Id });

        Assert.Equal(["member_tenant_id"], Properties(result));
        Assert.Equal(ConsolidationErrors.NotAMemberMessage, result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_TheAmountsHaveAtMostFourDecimals()
    {
        var result = await Validator().ValidateAsync(Valid() with
        {
            NetAssetsAtAcquisition = 1.00001m,
            Cost = 1.00001m,
            AcquiredPercentage = 50.00001m,
            ExpectedFutureCharges = 1.00001m,
            DeferredTaxRate = 10.00001m,
            ProvisionReleaseYears = 2,
        });

        Assert.Equal(["acquired_percentage", "cost", "deferred_tax_rate", "expected_future_charges", "net_assets_at_acquisition"], Properties(result));
        Assert.All(result.Errors, e => Assert.Contains("0-4 decimal places", e.ErrorMessage, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_ThePercentageIsAboveZeroAndUpToOneHundred()
    {
        var zero = await Validator().ValidateAsync(Valid() with { AcquiredPercentage = 0m });
        var over = await Validator().ValidateAsync(Valid() with { AcquiredPercentage = 100.5m });

        Assert.Equal("The acquired percentage field must be greater than 0.", zero.Errors[0].ErrorMessage);
        Assert.Equal("The acquired percentage field must be less than or equal to 100.", over.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_TheFutureChargesAreAboveZero()
    {
        var result = await Validator().ValidateAsync(Valid() with { ExpectedFutureCharges = 0m, ProvisionReleaseYears = 2 });

        Assert.Equal(["expected_future_charges"], Properties(result));
        Assert.Equal("The expected future charges field must be greater than 0.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_TheReleaseYearsAreRequiredWithTheChargesAndBetweenOneAndOneHundred()
    {
        var missing = await Validator().ValidateAsync(Valid() with { ExpectedFutureCharges = 5m, ProvisionReleaseYears = null });
        var zero = await Validator().ValidateAsync(Valid() with { ProvisionReleaseYears = 0 });
        var over = await Validator().ValidateAsync(Valid() with { ProvisionReleaseYears = 101 });
        var alone = await Validator().ValidateAsync(Valid() with { ProvisionReleaseYears = 3 });

        Assert.Equal("The provision release years field is required when expected future charges is present.", missing.Errors[0].ErrorMessage);
        Assert.Equal(["provision_release_years"], Properties(zero));
        Assert.Equal(["provision_release_years"], Properties(over));
        Assert.Empty(Properties(alone));
    }

    [Fact]
    public async Task Validate_TheCurrencyIsThreeLetters()
    {
        var short2 = await Validator().ValidateAsync(Valid() with { InputCurrency = "EU" });
        var digits = await Validator().ValidateAsync(Valid() with { InputCurrency = "E1R" });

        Assert.Equal(["input_currency"], Properties(short2));
        Assert.Equal(["input_currency"], Properties(digits));
    }

    [Fact]
    public async Task Validate_TheDeferredTaxRateIsBetweenZeroAndOneHundred()
    {
        var negative = await Validator().ValidateAsync(Valid() with { DeferredTaxRate = -1m });
        var over = await Validator().ValidateAsync(Valid() with { DeferredTaxRate = 100.1m });

        Assert.Equal(["deferred_tax_rate"], Properties(negative));
        Assert.Equal(["deferred_tax_rate"], Properties(over));
    }

    [Fact]
    public async Task Validate_TheAdjustmentsAreLimitedToTwoHundredAndNotChecked()
    {
        var rows = Enumerable.Repeat(new ConsolidationFairValueInput(null, null, null, null, null), CreateConsolidationAcquisitionCommandValidator.MaxAdjustments + 1).ToList();

        var result = await Validator().ValidateAsync(Valid() with { FairValueAdjustments = rows });

        Assert.Equal(["fair_value_adjustments"], Properties(result));
        Assert.Equal("The fair value adjustments field must not have more than 200 items.", result.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_AnEmptyAdjustmentListIsAccepted() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { FairValueAdjustments = [] })));

    [Fact]
    public async Task Validate_EachAdjustmentNeedsCodeTypeAndAmount()
    {
        var result = await Validator().ValidateAsync(Valid() with { FairValueAdjustments = [new ConsolidationFairValueInput(" ", null, null, null, null)] });

        Assert.Equal(["fair_value_adjustments.0.account_code", "fair_value_adjustments.0.account_type", "fair_value_adjustments.0.amount"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The account type field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The amount field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_AdjustmentFieldsAreKeptWithinTheirRules()
    {
        var result = await Validator().ValidateAsync(Valid() with
        {
            FairValueAdjustments =
            [
                new ConsolidationFairValueInput("ok", null, "asset", 1m, null),
                new ConsolidationFairValueInput(
                    new string('c', ConsolidationGroup.CodeMaxLength + 1),
                    new string('n', ConsolidationFairValueAdjustment.NameMaxLength + 1),
                    "equity",
                    1.00001m,
                    0),
                new ConsolidationFairValueInput("ok", null, "liability", 1m, 101),
            ],
        });

        Assert.Equal(
            [
                "fair_value_adjustments.1.account_code",
                "fair_value_adjustments.1.account_name",
                "fair_value_adjustments.1.account_type",
                "fair_value_adjustments.1.amount",
                "fair_value_adjustments.1.useful_life_years",
                "fair_value_adjustments.2.useful_life_years",
            ],
            Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The selected account type is invalid.", StringComparison.Ordinal));
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private CreateConsolidationAcquisitionCommandValidator Validator() => new(_harness.MemberCheck);

    private CreateConsolidationAcquisitionCommand Valid() => new(_group.Id)
    {
        MemberTenantId = _harness.Parent.Id,
        AcquisitionDate = new DateOnly(2026, 1, 1),
        NetAssetsAtAcquisition = 1000m,
    };
}
