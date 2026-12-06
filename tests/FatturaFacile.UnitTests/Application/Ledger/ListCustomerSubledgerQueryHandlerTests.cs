// <copyright file="ListCustomerSubledgerQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Subledgers;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListCustomerSubledgerQueryHandlerTests
{
    private static readonly Guid CustomerA = Guid.NewGuid();
    private static readonly Guid CustomerB = Guid.NewGuid();

    private readonly LedgerHarness _harness = new();

    public ListCustomerSubledgerQueryHandlerTests()
    {
        Add(CustomerA, new DateOnly(2026, 3, 1), 100m);
        Add(CustomerB, new DateOnly(2026, 1, 1), 50m);
        var settled = Add(CustomerA, new DateOnly(2026, 2, 1), 30m);
        settled.Settle(0m, SubledgerStatuses.Settled);
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ListsTheItemsByDueDateWithFormattedAmounts()
    {
        var result = await CreateHandler().Handle(new ListCustomerSubledgerQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["50.0000", "30.0000", "100.0000"], result.Page!.Items.Select(i => i.OriginalAmount));
        var first = result.Page.Items[0];
        Assert.Equal((CustomerB, "EUR", "open", 0), (first.CustomerId, first.Currency, first.Status, first.DunningLevel));
        Assert.Equal("50.0000", first.OpenAmount);
    }

    [Fact]
    public async Task Handle_FiltersByCustomerAndStatus()
    {
        var byCustomer = await CreateHandler().Handle(new ListCustomerSubledgerQuery(GridRequest.Default, CustomerId: CustomerA), CancellationToken.None);
        var byStatus = await CreateHandler().Handle(new ListCustomerSubledgerQuery(GridRequest.Default, Status: "settled"), CancellationToken.None);
        var both = await CreateHandler().Handle(new ListCustomerSubledgerQuery(GridRequest.Default, CustomerA, "open"), CancellationToken.None);
        var blank = await CreateHandler().Handle(new ListCustomerSubledgerQuery(GridRequest.Default, Status: string.Empty), CancellationToken.None);

        Assert.Equal(2, byCustomer.Page!.Total);
        Assert.Equal(1, byStatus.Page!.Total);
        Assert.Equal(1, both.Page!.Total);
        Assert.Equal(3, blank.Page!.Total);
    }

    [Fact]
    public async Task Handle_SortsByAColumnAndReturnsColumnValues()
    {
        var sorted = await CreateHandler().Handle(new ListCustomerSubledgerQuery(new GridRequest { SortBy = "original_amount", SortDirection = GridSortDirection.Descending }), CancellationToken.None);
        var values = await CreateHandler().Handle(new ListCustomerSubledgerQuery(new GridRequest { ValuesColumn = "status" }), CancellationToken.None);

        Assert.Equal(["100.0000", "50.0000", "30.0000"], sorted.Page!.Items.Select(i => i.OriginalAmount));
        Assert.True(values.IsValues);
        Assert.Equal(["open", "settled"], values.Values!.Values.Select(v => v.Value).Order(StringComparer.Ordinal));
    }

    private CustomerSubledgerItem Add(Guid customer, DateOnly due, decimal amount)
    {
        var item = new CustomerSubledgerItem(customer, Guid.NewGuid(), due.AddDays(-30), due, amount);
        _harness.CustomerItems.Items.Add(item);
        return item;
    }

    private ListCustomerSubledgerQueryHandler CreateHandler() => new(_harness.CustomerItems, new GridQuery(_harness.Executor));
}
