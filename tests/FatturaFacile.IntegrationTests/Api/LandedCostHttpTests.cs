// <copyright file="LandedCostHttpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Grid;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class LandedCostHttpTests
{
    [Fact]
    public void ReadList_ReadsTheStatusAndTheGridProtocol()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["status"] = "posted",
            ["page"] = "2",
            ["per_page"] = "10",
            ["sort_by"] = "amount",
            ["sort_dir"] = "desc",
            ["filter[cost_type][]"] = new StringValues(["freight", "duty"]),
        });

        var result = LandedCostHttp.ReadList(query);

        Assert.Equal("posted", result.Status);
        Assert.Equal((2, 10, "amount", GridSortDirection.Descending), (result.Grid.Page, result.Grid.PerPage, result.Grid.SortBy, result.Grid.SortDirection));
        Assert.Equal(["freight", "duty"], result.Grid.Filters["cost_type"]);
    }

    [Fact]
    public void ReadList_TreatsAMissingOrBlankStatusAsAbsent()
    {
        var blank = LandedCostHttp.ReadList(new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["status"] = "  " }));
        var missing = LandedCostHttp.ReadList(new QueryCollection());

        Assert.Null(blank.Status);
        Assert.Null(missing.Status);
        Assert.Equal((1, GridRequest.DefaultPerPage), (missing.Grid.Page, missing.Grid.PerPage));
    }

    [Fact]
    public void ReadList_RejectsANullQuery() => Assert.Throws<ArgumentNullException>(() => LandedCostHttp.ReadList(null!));
}
