// <copyright file="SrmScorecardListingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.Srm;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SrmScorecardListingTests
{
    private static readonly IReadOnlyList<SrmSupplierRatingDto> Ratings =
    [
        Rating("Bravo", "80.00", "B", "70.00"),
        Rating("alpha", "90.00", "A", "95.00"),
        Rating("Charlie", null, null, null),
        Rating("Delta", "80.00", "B", null),
    ];

    [Fact]
    public void Page_DefaultsToTheBestScoreFirstAndTheUnratedLast()
    {
        var page = SrmScorecardListing.Page(Ratings, Query());

        Assert.Equal(["alpha", "Bravo", "Delta", "Charlie"], page.Items.Select(r => r.SupplierName));
        Assert.Equal((4, 1, SrmScorecardListing.DefaultPerPage), (page.Total, page.CurrentPage, page.PerPage));
    }

    [Fact]
    public void Page_AscendingKeepsTheUnratedLast()
    {
        var page = SrmScorecardListing.Page(Ratings, Query() with { Direction = "asc" });

        Assert.Equal(["Bravo", "Delta", "alpha", "Charlie"], page.Items.Select(r => r.SupplierName));
    }

    [Fact]
    public void Page_SortsByName()
    {
        var descending = SrmScorecardListing.Page(Ratings, Query() with { Sort = "name" });
        var ascending = SrmScorecardListing.Page(Ratings, Query() with { Sort = " name ", Direction = "asc" });

        Assert.Equal(["Delta", "Charlie", "Bravo", "alpha"], descending.Items.Select(r => r.SupplierName));
        Assert.Equal(["alpha", "Bravo", "Charlie", "Delta"], ascending.Items.Select(r => r.SupplierName));
    }

    [Theory]
    [InlineData("on_time_delivery_rate")]
    [InlineData("quality_acceptance_rate")]
    [InlineData("price_competitiveness_score")]
    [InlineData("invoice_accuracy_rate")]
    [InlineData("rfq_responsiveness_rate")]
    public void Page_SortsByEveryComponent(string sort)
    {
        var page = SrmScorecardListing.Page(Ratings, Query() with { Sort = sort });

        Assert.Equal("alpha", page.Items[0].SupplierName);
        Assert.Equal("Delta", page.Items[^1].SupplierName);
    }

    [Fact]
    public void Page_AnUnknownSortKeepsTheNameOrderOfTheRows()
    {
        var page = SrmScorecardListing.Page(Ratings, Query() with { Sort = "unknown" });

        Assert.Equal(["alpha", "Bravo", "Charlie", "Delta"], page.Items.Select(r => r.SupplierName));
    }

    [Fact]
    public void Page_FiltersBySearchAndTier()
    {
        var search = SrmScorecardListing.Page(Ratings, Query() with { Search = " AL " });
        var tier = SrmScorecardListing.Page(Ratings, Query() with { Tier = " B " });

        Assert.Equal("alpha", Assert.Single(search.Items).SupplierName);
        Assert.Equal(["Bravo", "Delta"], tier.Items.Select(r => r.SupplierName));
    }

    [Fact]
    public void Page_SlicesAndClampsThePage()
    {
        var second = SrmScorecardListing.Page(Ratings, Query() with { PerPage = "3", Page = "2" });
        var beyond = SrmScorecardListing.Page(Ratings, Query() with { PerPage = "3", Page = "9" });
        var below = SrmScorecardListing.Page(Ratings, Query() with { PerPage = "0", Page = "-4" });
        var garbage = SrmScorecardListing.Page(Ratings, Query() with { PerPage = "x", Page = "y" });

        Assert.Equal(["Charlie"], second.Items.Select(r => r.SupplierName));
        Assert.Equal(2, beyond.CurrentPage);
        Assert.Equal((1, 1, 1), (below.Items.Count, below.CurrentPage, below.PerPage));
        Assert.Equal((4, 1, SrmScorecardListing.DefaultPerPage), (garbage.Items.Count, garbage.CurrentPage, garbage.PerPage));
    }

    [Fact]
    public void Page_NoRowsIsOnePageOfNothing()
    {
        var page = SrmScorecardListing.Page([], Query());

        Assert.Empty(page.Items);
        Assert.Equal((0, 1), (page.Total, page.CurrentPage));
    }

    [Fact]
    public void Page_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => SrmScorecardListing.Page(null!, Query()));
        Assert.Throws<ArgumentNullException>(() => SrmScorecardListing.Page(Ratings, null!));
    }

    private static ListSrmScorecardsQuery Query() => new(new ProcurementPeriodInput(), null, null, null, null, null, null);

    private static SrmSupplierRatingDto Rating(string name, string? score, string? tier, string? component) =>
        new(
            Guid.NewGuid(),
            name,
            "approved",
            new SrmPeriodDto("2026-01-01", "2026-12-01"),
            new SrmComponentsDto(component, component, component, component, component),
            new SrmWeightsDto(30, 25, 20, 15, 10),
            score,
            tier,
            new SrmSampleDto(0, 0, 0m, 0, 0, 0, 0, 0));
}
