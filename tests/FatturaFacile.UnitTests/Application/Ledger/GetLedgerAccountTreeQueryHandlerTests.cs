// <copyright file="GetLedgerAccountTreeQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accounts;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetLedgerAccountTreeQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ReturnsAnEmptyTreeForAnEmptyChart()
    {
        var tree = await CreateHandler().Handle(new GetLedgerAccountTreeQuery(LocaleCode.Default), CancellationToken.None);

        Assert.Empty(tree.Roots);
        Assert.Equal(0, tree.Meta.TotalAccounts);
        Assert.Equal(0, tree.Meta.MaxDepth);
    }

    [Fact]
    public async Task Handle_BuildsTheTreeWithCountersAndMeta()
    {
        var root = _harness.AddAccount("1");
        root.SetTemplateCode("ch_kmu_pme");
        root.SetPostable(postable: false);
        var child = _harness.AddAccount("10", root);
        child.SetTemplateCode("ch_kmu_pme");
        _harness.AddAccount("20").SetActive(active: false);
        _ = _harness.AddMapping(child);
        _harness.Postings
            .Setup(p => p.AccountsWithPostingsAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HashSet<Guid> { child.Id });

        var tree = await CreateHandler().Handle(new GetLedgerAccountTreeQuery(LocaleCode.Default), CancellationToken.None);

        Assert.Equal(["1", "20"], tree.Roots.Select(r => r.AccountCode));
        var node = Assert.Single(tree.Roots[0].Children);
        Assert.Equal(1, node.OutgoingMappingsCount);
        Assert.True(node.HasPostings);
        Assert.Equal(3, tree.Meta.TotalAccounts);
        Assert.Equal(2, tree.Meta.PostableAccounts);
        Assert.Equal(2, tree.Meta.ActiveAccounts);
        Assert.Equal(2, tree.Meta.MaxDepth);
        Assert.Equal(["ch_kmu_pme"], tree.Meta.Standards);
        Assert.Equal("Chart of accounts", tree.Meta.UiCopy["title"]);
    }

    [Fact]
    public async Task Handle_CountsIncomingMappings()
    {
        var source = _harness.AddAccount("1");
        var target = _harness.AddAccount("2");
        var mapping = _harness.AddMapping(source);
        typeof(LedgerAccountMapping).GetProperty(nameof(LedgerAccountMapping.TargetAccountId))!.SetValue(mapping, target.Id);

        var tree = await CreateHandler().Handle(new GetLedgerAccountTreeQuery(LocaleCode.Default), CancellationToken.None);

        Assert.Equal(1, tree.Roots.Single(r => string.Equals(r.AccountCode, "2", StringComparison.Ordinal)).IncomingMappingsCount);
    }

    [Fact]
    public async Task Handle_AppliesTheFilters()
    {
        var asset = _harness.AddAccount("1");
        asset.SetTemplateCode("ch_kmu_pme");
        _ = _harness.AddAccount("2", type: LedgerAccountTypes.Liability);
        _harness.AddAccount("3").SetActive(active: false);

        var byTemplate = await CreateHandler().Handle(new GetLedgerAccountTreeQuery(LocaleCode.Default, TemplateCode: "ch_kmu_pme"), CancellationToken.None);
        var byType = await CreateHandler().Handle(new GetLedgerAccountTreeQuery(LocaleCode.Default, AccountType: LedgerAccountTypes.Liability), CancellationToken.None);
        var byActive = await CreateHandler().Handle(new GetLedgerAccountTreeQuery(LocaleCode.Default, IsActive: false), CancellationToken.None);
        var bySearch = await CreateHandler().Handle(new GetLedgerAccountTreeQuery(LocaleCode.Default, Search: "account 2"), CancellationToken.None);

        Assert.Equal(["1"], byTemplate.Roots.Select(r => r.AccountCode));
        Assert.Equal(["2"], byType.Roots.Select(r => r.AccountCode));
        Assert.Equal(["3"], byActive.Roots.Select(r => r.AccountCode));
        Assert.Equal(["2"], bySearch.Roots.Select(r => r.AccountCode));
    }

    private GetLedgerAccountTreeQueryHandler CreateHandler() =>
        new(_harness.Accounts, _harness.Mappings, _harness.Postings.Object, _harness.Presenter, _harness.UiCopy, _harness.Executor);
}
