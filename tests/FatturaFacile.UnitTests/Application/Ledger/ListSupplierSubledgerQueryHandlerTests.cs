// <copyright file="ListSupplierSubledgerQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Subledgers;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListSupplierSubledgerQueryHandlerTests
{
    private static readonly Guid SupplierA = Guid.NewGuid();
    private static readonly Guid SupplierB = Guid.NewGuid();

    private readonly LedgerHarness _harness = new();

    public ListSupplierSubledgerQueryHandlerTests()
    {
        Add(SupplierA, new DateOnly(2026, 3, 1), 100m);
        Add(SupplierB, new DateOnly(2026, 1, 1), 50m);
        var settled = Add(SupplierA, new DateOnly(2026, 2, 1), 30m);
        settled.Settle(0m, SubledgerStatuses.Settled);
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ListsTheItemsByDueDateWithFormattedAmounts()
    {
        var result = await CreateHandler().Handle(new ListSupplierSubledgerQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["50.0000", "30.0000", "100.0000"], result.Page!.Items.Select(i => i.OriginalAmount));
        var first = result.Page.Items[0];
        Assert.Equal((SupplierB, "EUR", "open"), (first.SupplierId, first.Currency, first.Status));
    }

    [Fact]
    public async Task Handle_FiltersBySupplierAndStatus()
    {
        var bySupplier = await CreateHandler().Handle(new ListSupplierSubledgerQuery(GridRequest.Default, SupplierId: SupplierA), CancellationToken.None);
        var byStatus = await CreateHandler().Handle(new ListSupplierSubledgerQuery(GridRequest.Default, Status: "settled"), CancellationToken.None);
        var blank = await CreateHandler().Handle(new ListSupplierSubledgerQuery(GridRequest.Default, Status: string.Empty), CancellationToken.None);

        Assert.Equal(2, bySupplier.Page!.Total);
        Assert.Equal(1, byStatus.Page!.Total);
        Assert.Equal(3, blank.Page!.Total);
    }

    [Fact]
    public async Task Handle_ReturnsColumnValues()
    {
        var values = await CreateHandler().Handle(new ListSupplierSubledgerQuery(new GridRequest { ValuesColumn = "currency" }), CancellationToken.None);

        Assert.True(values.IsValues);
        Assert.Equal(["EUR"], values.Values!.Values.Select(v => v.Value));
    }

    private SupplierSubledgerItem Add(Guid supplier, DateOnly due, decimal amount)
    {
        var item = new SupplierSubledgerItem(supplier, Guid.NewGuid(), due.AddDays(-30), due, amount);
        _harness.SupplierItems.Items.Add(item);
        return item;
    }

    private ListSupplierSubledgerQueryHandler CreateHandler() => new(_harness.SupplierItems, new GridQuery(_harness.Executor));
}
