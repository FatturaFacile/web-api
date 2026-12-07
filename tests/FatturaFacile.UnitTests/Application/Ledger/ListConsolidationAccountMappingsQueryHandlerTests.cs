// <copyright file="ListConsolidationAccountMappingsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListConsolidationAccountMappingsQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ListsTheMappingsOfTheGroupByGroupAccountCode()
    {
        var group = _harness.AddGroup();
        var other = _harness.AddGroup("Other");
        _ = _harness.AddAccountMapping(group, _harness.Parent, "2000");
        _ = _harness.AddAccountMapping(group, _harness.Parent, "1000");
        _ = _harness.AddAccountMapping(other, _harness.Parent, "0500");

        var rows = await Handler().Handle(new ListConsolidationAccountMappingsQuery(group.Id), CancellationToken.None);

        Assert.Equal(["1000", "2000"], rows.Select(r => r.GroupAccountCode));
        Assert.All(rows, r => Assert.Equal(group.Id, r.GroupId));
    }

    [Fact]
    public async Task Handle_AGroupWithoutMappingsGivesAnEmptyList()
    {
        var group = _harness.AddGroup();

        var rows = await Handler().Handle(new ListConsolidationAccountMappingsQuery(group.Id), CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public async Task Handle_AnUnknownGroupIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ListConsolidationAccountMappingsQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListConsolidationAccountMappingsQueryHandler Handler() => new(_harness.Store, _harness.AccountMappings);
}
