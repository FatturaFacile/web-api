// <copyright file="ListIntragroupDividendsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListIntragroupDividendsQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheDividendsOfTheGroupLatestDateFirst()
    {
        var group = _harness.AddGroup();
        var early = _harness.AddDividend(group, _harness.Parent, _harness.Subsidiary);
        var late = new IntragroupDividend(group.Id, _harness.Subsidiary.Id, _harness.Parent.Id, new DateOnly(2026, 6, 1), 5m, Guid.NewGuid(), Guid.NewGuid());
        _harness.Dividends.Items.Add(late);
        _ = _harness.AddDividend(_harness.AddGroup("Other"), _harness.Parent, _harness.Subsidiary);

        var rows = await Handler().Handle(new ListIntragroupDividendsQuery(group.Id), CancellationToken.None);

        Assert.Equal([late.Id, early.Id], rows.Select(r => r.Id));
    }

    [Fact]
    public async Task Handle_AGroupWithoutDividendsGivesAnEmptyList()
    {
        var group = _harness.AddGroup();

        Assert.Empty(await Handler().Handle(new ListIntragroupDividendsQuery(group.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_AnUnknownGroupIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ListIntragroupDividendsQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListIntragroupDividendsQueryHandler Handler() => new(_harness.Store, _harness.Dividends);
}
