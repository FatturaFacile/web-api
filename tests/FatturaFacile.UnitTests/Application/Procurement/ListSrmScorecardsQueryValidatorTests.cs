// <copyright file="ListSrmScorecardsQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListSrmScorecardsQueryValidatorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Validate_AcceptsAnEmptyQueryAndAFullOne()
    {
        Assert.Empty(await _harness.ValidateAsync(Query()));
        Assert.Empty(await _harness.ValidateAsync(Query() with { Search = "acme", Tier = "A", Sort = "name", Direction = "asc", Page = "2", PerPage = "100" }));
    }

    [Fact]
    public async Task Validate_RefusesUnknownChoices()
    {
        var errors = await _harness.ValidateAsync(Query() with { Tier = "E", Sort = "price", Direction = "up" });

        Assert.Equal("The selected tier is invalid.", Assert.Single(errors["tier"]));
        Assert.Equal("The selected sort is invalid.", Assert.Single(errors["sort"]));
        Assert.Equal("The selected direction is invalid.", Assert.Single(errors["direction"]));
    }

    [Fact]
    public async Task Validate_LimitsTheSearch()
    {
        var errors = await _harness.ValidateAsync(Query() with { Search = new string('s', ListSrmScorecardsQueryValidator.SearchMaxLength + 1) });

        Assert.Equal("The search field must not be greater than 100 characters.", Assert.Single(errors["search"]));
    }

    [Fact]
    public async Task Validate_PageAndPerPageMustBeIntegersWithinTheLimits()
    {
        var notNumbers = await _harness.ValidateAsync(Query() with { Page = "x", PerPage = "y" });
        var tooSmall = await _harness.ValidateAsync(Query() with { Page = "0", PerPage = "0" });
        var tooLarge = await _harness.ValidateAsync(Query() with { PerPage = "101" });

        Assert.Equal("The page field must be an integer.", Assert.Single(notNumbers["page"]));
        Assert.Equal("The per page field must be an integer.", Assert.Single(notNumbers["per_page"]));
        Assert.Equal("The page field must be at least 1.", Assert.Single(tooSmall["page"]));
        Assert.Equal("The per page field must be at least 1.", Assert.Single(tooSmall["per_page"]));
        Assert.Equal("The per page field must not be greater than 100.", Assert.Single(tooLarge["per_page"]));
    }

    private static ListSrmScorecardsQuery Query() => new(new ProcurementPeriodInput(), null, null, null, null, null, null);
}
