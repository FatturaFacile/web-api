// <copyright file="ProcurementInsightsHttpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Procurement;
using Microsoft.AspNetCore.Http;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementInsightsHttpTests
{
    [Fact]
    public void ReadEvaluations_ReadsTheSupplierFilter()
    {
        var supplier = Guid.NewGuid();

        var query = ProcurementInsightsHttp.ReadEvaluations(Query(("supplier_id", supplier.ToString())));

        Assert.Equal(supplier, query.SupplierId);
        Assert.Null(ProcurementInsightsHttp.ReadEvaluations(Query()).SupplierId);
    }

    [Fact]
    public void ReadOffers_ReadsTheSkuAndTheQuantityAndIgnoresBlanks()
    {
        var query = ProcurementInsightsHttp.ReadOffers(Query(("sku", "SKU-1"), ("quantity", "5")));
        var blank = ProcurementInsightsHttp.ReadOffers(Query(("sku", " ")));

        Assert.Equal(("SKU-1", "5"), (query.Sku, query.Quantity));
        Assert.Null(blank.Sku);
        Assert.Null(blank.Quantity);
    }

    [Fact]
    public void ReadSuggestions_ReadsTheStatus() =>
        Assert.Equal("open", ProcurementInsightsHttp.ReadSuggestions(Query(("status", "open"))).Status);

    [Fact]
    public void ReadExpiringDocuments_ReadsTheDays()
    {
        Assert.Equal("45", ProcurementInsightsHttp.ReadExpiringDocuments(Query(("days", "45"))).Days);
        Assert.Null(ProcurementInsightsHttp.ReadExpiringDocuments(Query()).Days);
    }

    [Fact]
    public void ReadScorecards_ReadsThePeriodTheFiltersAndThePaging()
    {
        var query = ProcurementInsightsHttp.ReadScorecards(Query(("from", "2026-01-01"), ("to", "2026-06-30"), ("search", "acme"), ("tier", "A"), ("sort", "name"), ("direction", "asc"), ("page", "2"), ("per_page", "10")));

        Assert.Equal(("acme", "A", "name", "asc", "2", "10"), (query.Search, query.Tier, query.Sort, query.Direction, query.Page, query.PerPage));
        Assert.Equal(("2026-01-01", "2026-06-30"), (query.Period.From.Value, query.Period.To.Value));
    }

    [Fact]
    public void TheReaders_RejectAMissingQuery()
    {
        Assert.Throws<ArgumentNullException>(() => ProcurementInsightsHttp.ReadEvaluations(null!));
        Assert.Throws<ArgumentNullException>(() => ProcurementInsightsHttp.ReadOffers(null!));
        Assert.Throws<ArgumentNullException>(() => ProcurementInsightsHttp.ReadSuggestions(null!));
        Assert.Throws<ArgumentNullException>(() => ProcurementInsightsHttp.ReadExpiringDocuments(null!));
        Assert.Throws<ArgumentNullException>(() => ProcurementInsightsHttp.ReadScorecards(null!));
    }

    private static QueryCollection Query(params (string Key, string Value)[] values) =>
        new(values.ToDictionary(v => v.Key, v => new Microsoft.Extensions.Primitives.StringValues(v.Value), StringComparer.Ordinal));
}
