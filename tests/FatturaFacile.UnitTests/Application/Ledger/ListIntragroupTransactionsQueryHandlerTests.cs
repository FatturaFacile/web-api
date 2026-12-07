// <copyright file="ListIntragroupTransactionsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListIntragroupTransactionsQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheTransactionsOfTheGroupLatestDateFirst()
    {
        var group = _harness.AddGroup();
        var early = _harness.AddTransaction(group, _harness.Parent, _harness.Subsidiary);
        var late = new IntragroupTransaction(group.Id, _harness.Subsidiary.Id, _harness.Parent.Id, "fixed_asset", new DateOnly(2026, 6, 1), Guid.NewGuid(), Guid.NewGuid());
        _harness.Transactions.Items.Add(late);
        _ = _harness.AddTransaction(_harness.AddGroup("Other"), _harness.Parent, _harness.Subsidiary);

        var rows = await Handler().Handle(new ListIntragroupTransactionsQuery(group.Id), CancellationToken.None);

        Assert.Equal([late.Id, early.Id], rows.Select(r => r.Id));
    }

    [Fact]
    public async Task Handle_AGroupWithoutTransactionsGivesAnEmptyList()
    {
        var group = _harness.AddGroup();

        Assert.Empty(await Handler().Handle(new ListIntragroupTransactionsQuery(group.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_AnUnknownGroupIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ListIntragroupTransactionsQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListIntragroupTransactionsQueryHandler Handler() => new(_harness.Store, _harness.Transactions);
}
