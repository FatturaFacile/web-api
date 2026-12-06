// <copyright file="ListChartTemplatesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Templates;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListChartTemplatesQueryHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ListsTheActiveTemplatesInTheCatalogOrder()
    {
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create(ChartTemplateKeys.FrenchPcg));
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create(ChartTemplateKeys.SwissSme));
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create(ChartTemplateKeys.GermanSkr03, isActive: false));
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create("zz_custom"));
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create("aa_custom"));

        var result = await CreateHandler().Handle(new ListChartTemplatesQuery(LocaleCode.Default), CancellationToken.None);

        Assert.Equal(["ch_kmu_pme", "fr_pcg", "aa_custom", "zz_custom"], result.Templates.Select(t => t.Key));
    }

    [Fact]
    public async Task Handle_SummarizesATemplateInTheLanguageOfTheLocale()
    {
        _harness.Templates.Items.Add(LedgerTemplateFixtures.Create());

        var italian = await CreateHandler().Handle(new ListChartTemplatesQuery(LocaleCode.Default), CancellationToken.None);
        var english = await CreateHandler().Handle(new ListChartTemplatesQuery(LocaleCode.ResolveBestMatch("en")!), CancellationToken.None);

        var summary = Assert.Single(italian.Templates);
        Assert.Equal(("Piano", "Sotto", "CO"), (summary.Name, summary.Subtitle, summary.StatutoryReference));
        Assert.Equal(2, summary.AccountCount);
        Assert.Equal(2, summary.Accounts);
        Assert.Equal(3, summary.DefaultMappingsCount);
        Assert.Equal("CHF", summary.Currency);
        Assert.Equal("Plan", Assert.Single(english.Templates).Name);
        Assert.Equal(string.Empty, Assert.Single(english.Templates).Subtitle);
    }

    [Fact]
    public async Task Handle_FallsBackToTheKeyWhenTheTemplateHasNoTexts()
    {
        var template = new ChartAccountTemplate("bare");
        _harness.Templates.Items.Add(template);

        var result = await CreateHandler().Handle(new ListChartTemplatesQuery(LocaleCode.Default), CancellationToken.None);

        var summary = Assert.Single(result.Templates);
        Assert.Equal("bare", summary.Name);
        Assert.Equal(string.Empty, summary.StatutoryReference);
    }

    [Fact]
    public async Task Handle_ReturnsTheUiCopy()
    {
        var result = await CreateHandler().Handle(new ListChartTemplatesQuery(LocaleCode.Default), CancellationToken.None);

        Assert.Equal("Chart of accounts", result.UiCopy["title"]);
    }

    private ListChartTemplatesQueryHandler CreateHandler() => new(_harness.Templates, _harness.UiCopy);
}
