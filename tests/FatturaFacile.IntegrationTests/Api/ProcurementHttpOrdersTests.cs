// <copyright file="ProcurementHttpOrdersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Grid;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementHttpOrdersTests
{
    [Fact]
    public void ReadOrders_ReadsTheFiltersTheLegacySortAndTheGridProtocol()
    {
        var supplier = Guid.NewGuid().ToString();
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["status"] = "approved",
            ["supplier_id"] = supplier,
            ["search"] = "bolts",
            ["sort"] = "-total_amount",
            ["page"] = "2",
            ["per_page"] = "10",
            ["sort_by"] = "po_number",
            ["sort_dir"] = "desc",
            ["filter[order_type][]"] = new StringValues(["standard", "blanket_release"]),
        });

        var result = ProcurementHttp.ReadOrders(query);

        Assert.Equal(("approved", supplier, "bolts", "-total_amount"), (result.Status, result.SupplierId, result.Search, result.Sort));
        Assert.Equal((2, 10, "po_number", GridSortDirection.Descending), (result.Grid.Page, result.Grid.PerPage, result.Grid.SortBy, result.Grid.SortDirection));
        Assert.Equal(["standard", "blanket_release"], result.Grid.Filters["order_type"]);
    }

    [Fact]
    public void ReadOrders_TreatsMissingAndBlankValuesAsAbsent()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["status"] = string.Empty,
            ["supplier_id"] = "   ",
            ["search"] = StringValues.Empty,
        });

        var result = ProcurementHttp.ReadOrders(query);

        Assert.Null(result.Status);
        Assert.Null(result.SupplierId);
        Assert.Null(result.Search);
        Assert.Null(result.Sort);
        Assert.Equal((1, GridRequest.DefaultPerPage), (result.Grid.Page, result.Grid.PerPage));
    }

    [Fact]
    public void ReadOrders_ReadsTheColumnWhoseValuesAreRequested()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues>(StringComparer.Ordinal)
        {
            ["grid_values"] = "status",
            ["grid_scope"] = "filtered",
        });

        var result = ProcurementHttp.ReadOrders(query);

        Assert.Equal(("status", true), (result.Grid.ValuesColumn, result.Grid.ValuesFiltered));
    }

    [Fact]
    public void ReadOrders_RejectsANullQuery() => Assert.Throws<ArgumentNullException>(() => ProcurementHttp.ReadOrders(null!));
}
