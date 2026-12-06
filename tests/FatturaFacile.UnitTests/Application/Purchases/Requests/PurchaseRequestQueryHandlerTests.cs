// <copyright file="PurchaseRequestQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Purchases.Requests;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.Requests;

public sealed class PurchaseRequestQueryHandlerTests
{
    private readonly PurchasesHarness _purchases = new();

    [Fact]
    public async Task List_ReturnsTheNewestRequestsFirst()
    {
        Add("PR-1", new DateOnly(2026, 1, 1));
        Add("PR-2", new DateOnly(2026, 3, 1));

        var result = await CreateHandler().Handle(new ListPurchaseRequestsQuery(GridRequest.Default), CancellationToken.None);

        var rows = result.Page!.Items;
        Assert.Equal(["PR-2", "PR-1"], rows.Select(r => r.RequestNumber));
        Assert.All(rows, r => Assert.Equal("pending", r.Status));
    }

    [Fact]
    public async Task List_AppliesTheGridPaginationAndColumnValues()
    {
        for (var index = 0; index < 3; index++)
        {
            Add("PR-" + index.ToString(System.Globalization.CultureInfo.InvariantCulture), new DateOnly(2026, 1, 1));
        }

        var handler = CreateHandler();

        var page = await handler.Handle(new ListPurchaseRequestsQuery(new GridRequest(page: 2, perPage: 2) { SortBy = "request_number", SortDirection = GridSortDirection.Descending }), CancellationToken.None);
        var values = await handler.Handle(new ListPurchaseRequestsQuery(GridRequest.Parse([new("grid_values", ["status"])])), CancellationToken.None);

        Assert.Equal(["PR-0"], page.Page!.Items.Select(r => r.RequestNumber));
        Assert.True(values.IsValues);
    }

    [Fact]
    public async Task List_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public void Columns_ExposeTheStoredAttributes()
    {
        Assert.True(PurchaseRequestListing.Columns.TryGet("request_number", out _));
        Assert.True(PurchaseRequestListing.Columns.TryGet("total_estimated", out _));
        Assert.False(PurchaseRequestListing.Columns.TryGet("deleted_at", out _));
    }

    private void Add(string number, DateOnly date)
    {
        var request = new PurchaseRequest(Guid.NewGuid(), number, date);
        request.AssignTenant(_purchases.TenantId);
        request.StampCreated(SalesFixtures.Now, by: null);
        _purchases.Requests.Items.Add(request);
    }

    private ListPurchaseRequestsQueryHandler CreateHandler() =>
        new(_purchases.Requests, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());
}
