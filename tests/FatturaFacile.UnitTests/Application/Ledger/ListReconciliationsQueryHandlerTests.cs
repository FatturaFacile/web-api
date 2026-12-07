// <copyright file="ListReconciliationsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Reconciliations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListReconciliationsQueryHandlerTests
{
    private readonly InMemoryRepository<ReconciliationRun> _runs = new();

    public ListReconciliationsQueryHandlerTests()
    {
        _runs.Items.Add(Run(ReconciliationTypes.SubledgerAr, new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc)));
        _runs.Items.Add(Run(ReconciliationTypes.SubledgerAp, new DateTime(2026, 4, 1, 0, 0, 0, DateTimeKind.Utc)));
        _runs.Items.Add(Run(ReconciliationTypes.GrIr, new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc)));
    }

    [Fact]
    public async Task Handle_ListsTheNewestRunsFirst()
    {
        var result = await Handler().Handle(new ListReconciliationsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal([ReconciliationTypes.SubledgerAp, ReconciliationTypes.SubledgerAr, ReconciliationTypes.GrIr], result.Page!.Items.Select(r => r.ReconciliationType));
        Assert.Equal(3, result.Page.Total);
    }

    [Fact]
    public async Task Handle_PagesWithTheGrid()
    {
        var result = await Handler().Handle(new ListReconciliationsQuery(new GridRequest(page: 2, perPage: 2)), CancellationToken.None);

        Assert.Equal([ReconciliationTypes.GrIr], result.Page!.Items.Select(r => r.ReconciliationType));
    }

    [Fact]
    public async Task Handle_ReturnsTheDistinctValuesOfAColumn()
    {
        var result = await Handler().Handle(new ListReconciliationsQuery(new GridRequest { ValuesColumn = "reconciliation_type" }), CancellationToken.None);

        Assert.True(result.IsValues);
        Assert.Equal(3, result.Values!.Values.Count);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static ReconciliationRun Run(string type, DateTime at) =>
        new(type, Guid.NewGuid(), Guid.NewGuid(), ReconciliationTypes.Balanced, 0m, 0m, 0m, at, null);

    private ListReconciliationsQueryHandler Handler() => new(_runs, new GridQuery(new FakeQueryExecutor()));
}
