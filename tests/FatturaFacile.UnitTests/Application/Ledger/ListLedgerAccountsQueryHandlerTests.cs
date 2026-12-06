// <copyright file="ListLedgerAccountsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Ledger.Accounts;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListLedgerAccountsQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    public ListLedgerAccountsQueryHandlerTests()
    {
        var cash = _harness.AddAccount("1000");
        cash.SetTemplateCode("ch_kmu_pme");
        cash.SetStatutoryCode("OR 959a");
        var payable = _harness.AddAccount("2000", type: LedgerAccountTypes.Liability);
        payable.SetPostable(postable: false);
        var retired = _harness.AddAccount("3000", type: LedgerAccountTypes.Equity);
        retired.SetActive(active: false);
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ListsTheAccountsByCode()
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["1000", "2000", "3000"], result.Page!.Items.Select(a => a.AccountCode));
    }

    [Fact]
    public async Task Handle_FiltersByType()
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountsQuery(GridRequest.Default, AccountType: LedgerAccountTypes.Liability), CancellationToken.None);

        Assert.Equal(["2000"], result.Page!.Items.Select(a => a.AccountCode));
    }

    [Fact]
    public async Task Handle_FiltersByTheActiveFlag()
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountsQuery(GridRequest.Default, IsActive: false), CancellationToken.None);

        Assert.Equal(["3000"], result.Page!.Items.Select(a => a.AccountCode));
    }

    [Fact]
    public async Task Handle_FiltersByThePostableFlag()
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountsQuery(GridRequest.Default, IsPostable: false), CancellationToken.None);

        Assert.Equal(["2000"], result.Page!.Items.Select(a => a.AccountCode));
    }

    [Fact]
    public async Task Handle_FiltersByTemplate()
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountsQuery(GridRequest.Default, TemplateCode: "ch_kmu_pme"), CancellationToken.None);

        Assert.Equal(["1000"], result.Page!.Items.Select(a => a.AccountCode));
    }

    [Theory]
    [InlineData(" account 2000 ", "2000")]
    [InlineData("or 959", "1000")]
    public async Task Handle_SearchesTheCodeTheNameAndTheStatutoryCode(string search, string expected)
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountsQuery(GridRequest.Default, Search: search), CancellationToken.None);

        Assert.Equal([expected], result.Page!.Items.Select(a => a.AccountCode));
    }

    [Fact]
    public async Task Handle_IgnoresABlankSearch()
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountsQuery(GridRequest.Default, Search: "  "), CancellationToken.None);

        Assert.Equal(3, result.Page!.Total);
    }

    [Fact]
    public async Task Handle_ReturnsColumnValuesOnRequest()
    {
        var result = await CreateHandler().Handle(new ListLedgerAccountsQuery(new GridRequest { ValuesColumn = "account_type" }), CancellationToken.None);

        Assert.True(result.IsValues);
        Assert.Equal(["asset", "equity", "liability"], result.Values!.Values.Select(v => v.Value).Order(StringComparer.Ordinal));
    }

    private ListLedgerAccountsQueryHandler CreateHandler() => new(_harness.Accounts, new GridQuery(_harness.Executor), _harness.Presenter);
}
