// <copyright file="ProcurementInvoiceMatchingHttpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Grid;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementInvoiceMatchingHttpTests
{
    [Fact]
    public void ReadRuns_ReadsTheGridAndTheFilters()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["page"] = "2",
            ["per_page"] = "10",
            ["status"] = "matched",
            ["match_type"] = "3_way",
            ["supplier_id"] = "abc",
            ["search"] = "inv",
            ["queue"] = "blocked",
        });

        var result = InvoiceMatchingHttp.ReadRuns(query);

        Assert.Equal((2, 10), (result.Grid.Page, result.Grid.PerPage));
        Assert.Equal(("matched", "3_way", "abc", "inv", "blocked"), (result.Status, result.MatchType, result.SupplierId, result.Search, result.Queue));
    }

    [Fact]
    public void ReadRuns_TreatsMissingOrBlankFiltersAsAbsent()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["status"] = " " });

        var result = InvoiceMatchingHttp.ReadRuns(query);

        Assert.Null(result.Status);
        Assert.Null(result.Queue);
        Assert.Null(result.Grid.SortBy);
        Assert.Equal(GridSortDirection.Ascending, result.Grid.SortDirection);
    }

    [Fact]
    public void ReadThreeWay_ReadsTheGridAndTheStatus()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal) { ["match_status"] = "matched", ["page"] = "3" });

        var result = InvoiceMatchingHttp.ReadThreeWay(query);

        Assert.Equal(("matched", 3), (result.MatchStatus, result.Grid.Page));
    }

    [Fact]
    public void Readers_RejectANullQuery()
    {
        _ = Assert.Throws<ArgumentNullException>(() => InvoiceMatchingHttp.ReadRuns(null!));
        _ = Assert.Throws<ArgumentNullException>(() => InvoiceMatchingHttp.ReadThreeWay(null!));
    }
}
