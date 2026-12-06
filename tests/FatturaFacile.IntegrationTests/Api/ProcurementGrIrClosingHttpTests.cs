// <copyright file="ProcurementGrIrClosingHttpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Grid;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementGrIrClosingHttpTests
{
    [Fact]
    public void ReadList_ReadsTheGridProtocol()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["page"] = "2",
            ["per_page"] = "10",
            ["sort_by"] = "period_key",
            ["sort_dir"] = "asc",
        });

        var result = GrIrClosingHttp.ReadList(query);

        Assert.Equal((2, 10, "period_key", GridSortDirection.Ascending), (result.Grid.Page, result.Grid.PerPage, result.Grid.SortBy, result.Grid.SortDirection));
    }

    [Fact]
    public void ReadPreview_ReadsThePeriod()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["period"] = "2026-11" });

        Assert.Equal("2026-11", GrIrClosingHttp.ReadPreview(query).Period);
    }

    [Fact]
    public void ReadPreview_TreatsAMissingOrBlankPeriodAsAbsent()
    {
        var blank = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["period"] = "  " });

        Assert.Null(GrIrClosingHttp.ReadPreview(blank).Period);
        Assert.Null(GrIrClosingHttp.ReadPreview(new QueryCollection()).Period);
    }

    [Fact]
    public void Readers_RejectANullQuery()
    {
        Assert.Throws<ArgumentNullException>(() => GrIrClosingHttp.ReadList(null!));
        Assert.Throws<ArgumentNullException>(() => GrIrClosingHttp.ReadPreview(null!));
    }
}
