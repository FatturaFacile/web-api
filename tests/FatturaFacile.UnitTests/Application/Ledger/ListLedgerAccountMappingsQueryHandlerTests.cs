// <copyright file="ListLedgerAccountMappingsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListLedgerAccountMappingsQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();
    private readonly LedgerAccount _cash;
    private readonly LedgerAccount _bank;

    public ListLedgerAccountMappingsQueryHandlerTests()
    {
        _cash = _harness.AddAccount("1000");
        _bank = _harness.AddAccount("1020");
        _ = _harness.AddMapping(_cash, "22.02", "ch_kmu_pme", "it_general_ledger");
        var bidirectional = _harness.AddMapping(_bank, "22.01", "ch_kmu_pme", "fr_pcg");
        bidirectional.Apply(new LedgerAccountMappingValues(_bank.Id, _cash.Id, "ch_kmu_pme", "fr_pcg", "22.01", "Banque", MappingTypes.Direct, IsBidirectional: true, 100m, null, IsActive: false));
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ListsEveryMappingGroupedBySourceStandard()
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountMappingsQuery(), CancellationToken.None);

        Assert.Equal(2, result.Mappings.Count);
        Assert.Empty(result.Incoming);
        var group = Assert.Single(result.Tree);
        Assert.Equal("ch_kmu_pme", group.Standard);
        Assert.Equal(["1000", "1020"], group.Accounts.Select(a => a.SourceAccountCode).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Handle_FiltersBySourceAccountAndReturnsTheIncomingMappings()
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountMappingsQuery(SourceAccountId: _cash.Id), CancellationToken.None);

        var outgoing = Assert.Single(result.Mappings);
        Assert.Equal("22.02", outgoing.TargetAccountCode);
        var incoming = Assert.Single(result.Incoming);
        Assert.Equal("1020", incoming.SourceAccountCode);
    }

    [Fact]
    public async Task Handle_FiltersByTheStandards()
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountMappingsQuery(SourceStandard: "ch_kmu_pme", TargetStandard: "fr_pcg"), CancellationToken.None);

        Assert.Equal(["22.01"], result.Mappings.Select(m => m.TargetAccountCode));
    }

    [Fact]
    public async Task Handle_FiltersByTheActiveFlag()
    {
        var active = await CreateHandler().Handle(new ListLedgerAccountMappingsQuery(IsActive: true), CancellationToken.None);
        var inactive = await CreateHandler().Handle(new ListLedgerAccountMappingsQuery(IsActive: false), CancellationToken.None);

        Assert.Equal(["22.02"], active.Mappings.Select(m => m.TargetAccountCode));
        Assert.Equal(["22.01"], inactive.Mappings.Select(m => m.TargetAccountCode));
    }

    [Fact]
    public async Task Handle_ToleratesAMappingWhoseSourceIsGone()
    {
        _harness.Accounts.Items.Remove(_bank);

        var result = await CreateHandler().Handle(new ListLedgerAccountMappingsQuery(), CancellationToken.None);

        var orphan = Assert.Single(result.Mappings, m => m.SourceAccountId == _bank.Id);
        Assert.Null(orphan.SourceAccountCode);
        Assert.Contains(result.Tree.SelectMany(g => g.Accounts), a => a.SourceAccountCode.Length == 0);
    }

    private ListLedgerAccountMappingsQueryHandler CreateHandler() => new(_harness.Mappings, _harness.Accounts, _harness.Executor);
}
