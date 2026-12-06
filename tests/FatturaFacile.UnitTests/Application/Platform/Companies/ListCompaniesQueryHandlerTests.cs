// <copyright file="ListCompaniesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Companies;

public sealed class ListCompaniesQueryHandlerTests
{
    private readonly InMemoryRepository<Company> _companies = new(
        new Company("ZETA", "Zeta SA"),
        new Company("ACME", "Acme SA", "CH", "CHF"),
        new Company("BETA", "Beta Srl"));

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_DefaultRequest_ListsCompaniesOrderedByCode()
    {
        var result = await CreateHandler().Handle(new ListCompaniesQuery(GridRequest.Default), CancellationToken.None);

        Assert.NotNull(result.Page);
        Assert.Equal(3, result.Page.Total);
        Assert.Equal(["ACME", "BETA", "ZETA"], result.Page.Items.Select(c => c.Code));
        var acme = result.Page.Items[0];
        Assert.Equal("Acme SA", acme.LegalName);
        Assert.Equal("CH", acme.Country);
        Assert.Equal("CHF", acme.Currency);
        Assert.True(acme.IsActive);
    }

    [Fact]
    public async Task Handle_LikeFilter_UsesCompanyColumnMap()
    {
        var request = new GridRequest { Like = new Dictionary<string, string>(StringComparer.Ordinal) { ["legal_name"] = "SA" } };

        var result = await CreateHandler().Handle(new ListCompaniesQuery(request), CancellationToken.None);

        Assert.Equal(["ACME", "ZETA"], result.Page!.Items.Select(c => c.Code));
    }

    [Fact]
    public async Task Handle_ValuesRequest_ReturnsColumnValues()
    {
        var result = await CreateHandler().Handle(new ListCompaniesQuery(new GridRequest { ValuesColumn = "currency" }), CancellationToken.None);

        Assert.Equal(["CHF", "EUR"], result.Values!.Values.Select(v => v.Value));
        Assert.Equal(2, result.Values.Values[1].Count);
    }

    private ListCompaniesQueryHandler CreateHandler() => new(_companies, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());
}
