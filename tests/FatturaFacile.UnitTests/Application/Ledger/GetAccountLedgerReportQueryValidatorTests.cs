// <copyright file="GetAccountLedgerReportQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetAccountLedgerReportQueryValidatorTests
{
    private readonly LedgerHarness _ledger = new();

    [Fact]
    public async Task Validate_AcceptsACompleteQuery() =>
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid())));

    [Fact]
    public async Task Validate_RequiresTheAccountAndTheRange()
    {
        var result = await Validator().ValidateAsync(new GetAccountLedgerReportQuery());

        Assert.Equal(["account_id", "from", "to"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The account id field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_TheEndMustNotPrecedeTheStart()
    {
        var result = await Validator().ValidateAsync(Valid() with { To = new DateOnly(2025, 1, 1) });

        Assert.Equal("The to field must be a date after or equal to from.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public async Task Validate_ThePageStartsAtOne(int page, bool valid) =>
        Assert.Equal(valid, (await Validator().ValidateAsync(Valid() with { Page = page })).IsValid);

    [Theory]
    [InlineData(0, "The per page field must be at least 1.")]
    [InlineData(501, "The per page field must not be greater than 500.")]
    public async Task Validate_ThePageSizeIsBetween1And500(int perPage, string message)
    {
        var result = await Validator().ValidateAsync(Valid() with { PerPage = perPage });

        Assert.Equal(message, Assert.Single(result.Errors).ErrorMessage);
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { PerPage = 500 })));
    }

    [Fact]
    public async Task Validate_TheDimensionsMustExist()
    {
        var unknown = await Validator().ValidateAsync(Valid() with { CostCenterId = Guid.NewGuid(), ProfitCenterId = Guid.NewGuid() });
        var (cost, profit) = (new CostCenter("CC", "Cost"), new ProfitCenter("PC", "Profit"));
        _ledger.CostCenters.Items.Add(cost);
        _ledger.ProfitCenters.Items.Add(profit);

        Assert.Equal(["cost_center_id", "profit_center_id"], Properties(unknown));
        Assert.Empty(Properties(await Validator().ValidateAsync(Valid() with { CostCenterId = cost.Id, ProfitCenterId = profit.Id })));
    }

    [Theory]
    [InlineData("tax", true)]
    [InlineData("management", false)]
    public async Task Validate_TheBookMustBeAccepted(string ledger, bool valid) =>
        Assert.Equal(valid, (await Validator().ValidateAsync(Valid() with { Ledger = ledger })).IsValid);

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static GetAccountLedgerReportQuery Valid() => new() { AccountId = Guid.NewGuid(), From = new DateOnly(2026, 1, 1), To = new DateOnly(2026, 12, 31) };

    private GetAccountLedgerReportQueryValidator Validator() => new(_ledger.CostCenters, _ledger.ProfitCenters);
}
