// <copyright file="ListFreeTradeAgreementsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.TradeAgreements;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.TradeAgreements;

public sealed class ListFreeTradeAgreementsQueryHandlerTests
{
    private readonly InMemoryRepository<FreeTradeAgreement> _agreements;

    public ListFreeTradeAgreementsQueryHandlerTests()
    {
        var zeta = new FreeTradeAgreement("ZETA");
        zeta.SetActive(false);
        var alpha = new FreeTradeAgreement("ALPHA");
        alpha.Rename(new Dictionary<string, string?> { ["en"] = "Alpha" });
        alpha.SetPartnerCountries(["IT", "CH"]);
        alpha.SetProofTypes(["EUR.1"]);
        alpha.SetThresholds(6000m, null);
        _agreements = new InMemoryRepository<FreeTradeAgreement>(zeta, alpha);
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_NoFilter_ListsEveryAgreementOrderedByCode()
    {
        var result = await CreateHandler().Handle(new ListFreeTradeAgreementsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["ALPHA", "ZETA"], result.Page!.Items.Select(a => a.Code));
        var alpha = result.Page.Items[0];
        Assert.Equal("Alpha", alpha.Name["en"]);
        Assert.Equal(["IT", "CH"], alpha.PartnerCountries);
        Assert.Equal(["EUR.1"], alpha.ProofTypes);
        Assert.Equal(6000m, alpha.ValueThresholdEur);
    }

    [Theory]
    [InlineData(true, "ALPHA")]
    [InlineData(false, "ZETA")]
    public async Task Handle_ActiveFilter_KeepsTheMatchingState(bool isActive, string expected)
    {
        var result = await CreateHandler().Handle(new ListFreeTradeAgreementsQuery(GridRequest.Default, isActive), CancellationToken.None);

        Assert.Equal([expected], result.Page!.Items.Select(a => a.Code));
    }

    [Fact]
    public async Task Handle_ValuesRequest_ReturnsColumnValues()
    {
        var result = await CreateHandler().Handle(new ListFreeTradeAgreementsQuery(new GridRequest { ValuesColumn = "code" }), CancellationToken.None);

        Assert.Equal(["ALPHA", "ZETA"], result.Values!.Values.Select(v => v.Value));
    }

    [Fact]
    public void Columns_MapTheFilterableColumns()
    {
        Assert.Equal(8, ListFreeTradeAgreementsQueryHandler.Columns.Columns.Count);
        Assert.True(ListFreeTradeAgreementsQueryHandler.Columns.TryGet("supports_rex", out _));
        Assert.False(ListFreeTradeAgreementsQueryHandler.Columns.TryGet("name", out _));
    }

    private ListFreeTradeAgreementsQueryHandler CreateHandler() =>
        new(_agreements, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());
}
