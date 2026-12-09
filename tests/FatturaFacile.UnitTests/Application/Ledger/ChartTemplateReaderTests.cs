// <copyright file="ChartTemplateReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.Templates;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ChartTemplateReaderTests
{
    [Fact]
    public void Read_ParsesTheTextsTheNodesAndTheMappings()
    {
        var definition = ChartTemplateReader.Read(LedgerTemplateFixtures.Create());

        Assert.Equal("ch_kmu_pme", definition.Key);
        Assert.Equal("CH", definition.Country);
        Assert.Equal("CHF", definition.Currency);
        Assert.Equal("Piano", definition.Texts["it"].Name);
        Assert.Equal("Sotto", definition.Texts["it"].Subtitle);
        Assert.Equal("CO", definition.Texts["it"].StatutoryReference);
        Assert.Null(definition.Texts["en"].Subtitle);
        Assert.Equal(2, definition.Nodes.Count);
        Assert.Equal(3, definition.DefaultMappings.Count);
    }

    [Fact]
    public void Read_ParsesNodeDetails()
    {
        var definition = ChartTemplateReader.Read(LedgerTemplateFixtures.Create());

        var header = definition.Nodes[0];
        Assert.Equal("1", header.Code);
        Assert.Null(header.ParentCode);
        Assert.False(header.IsPostable);
        Assert.Equal(["CHF", "EUR"], header.AllowedCurrencies);
        Assert.Equal("A1", header.StatutoryCode);
        Assert.Equal("Descrizione", header.Descriptions["it"]);
        var cash = definition.Nodes[1];
        Assert.Equal("1", cash.ParentCode);
        Assert.True(cash.IsPostable);
        Assert.True(cash.OpenItemsEnabled);
        Assert.Equal("cash", cash.ReconciliationType);
        Assert.Null(cash.AllowedCurrencies);
    }

    [Fact]
    public void Read_AppliesTheDefaultsOfAMinimalNode()
    {
        var template = new ChartAccountTemplate("x");
        template.Refresh("x", "CH", "CHF", "{}", /*lang=json,strict*/ """[{"code":5}]""", /*lang=json,strict*/ """[{"source_code":"1","target_code":"2","target_standard":"s","allocation_percentage":12.5}]""", isActive: true);

        var definition = ChartTemplateReader.Read(template);

        var node = Assert.Single(definition.Nodes);
        Assert.Equal("5", node.Code);
        Assert.Equal(LedgerAccountTypes.Asset, node.Type);
        Assert.Equal(NormalBalances.Debit, node.NormalBalance);
        Assert.True(node.IsPostable);
        var mapping = Assert.Single(definition.DefaultMappings);
        Assert.Equal(MappingTypes.Direct, mapping.MappingType);
        Assert.True(mapping.IsBidirectional);
        Assert.Equal(12.5m, mapping.AllocationPercentage);
    }

    [Fact]
    public void Read_FallsBackToFullAllocationWhenTheValueIsNotANumber()
    {
        var template = new ChartAccountTemplate("x");
        template.Refresh("x", "CH", "CHF", "{}", "[]", /*lang=json,strict*/ """[{"source_code":"1","target_code":"2","target_standard":"s","allocation_percentage":"abc"}]""", isActive: true);

        var definition = ChartTemplateReader.Read(template);

        Assert.Equal(100m, Assert.Single(definition.DefaultMappings).AllocationPercentage);
    }

    [Fact]
    public void Read_ToleratesMissingMappingsAndNonObjectStructures()
    {
        var template = new ChartAccountTemplate("x");
        template.Refresh("x", "CH", "CHF", """["not an object"]""", /*lang=json,strict*/ """{"not":"an array"}""", defaultMappingsJson: null, isActive: true);

        var definition = ChartTemplateReader.Read(template);

        Assert.Empty(definition.Texts);
        Assert.Empty(definition.Nodes);
        Assert.Empty(definition.DefaultMappings);
    }

    [Fact]
    public void Read_IgnoresNonObjectTextEntries()
    {
        var template = new ChartAccountTemplate("x");
        template.Refresh("x", "CH", "CHF", /*lang=json,strict*/ """{"it":"flat","en":{"name":"Plan"}}""", "[]", "[]", isActive: true);

        var definition = ChartTemplateReader.Read(template);

        Assert.Equal(["en"], definition.Texts.Keys);
    }

    [Fact]
    public void Read_RejectsInvalidJson()
    {
        var template = new ChartAccountTemplate("x");
        template.Refresh("x", "CH", "CHF", "{", "[]", "[]", isActive: true);

        Assert.ThrowsAny<JsonException>(() => ChartTemplateReader.Read(template));
    }

    [Fact]
    public void Read_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ChartTemplateReader.Read(null!));

    [Theory]
    [InlineData("de", "de")]
    [InlineData("fr", "fr")]
    [InlineData("en", "en")]
    [InlineData("it", "it")]
    [InlineData("es", "it")]
    [InlineData(null, "it")]
    public void ResolveLanguage_FallsBackToItalian(string? requested, string expected) =>
        Assert.Equal(expected, ChartTemplateReader.ResolveLanguage(requested));

    [Fact]
    public void Localize_PicksTheLanguageThenItalianThenEnglishThenTheFallback()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal) { ["it"] = "Ciao", ["en"] = "Hello", ["de"] = "Hallo" };
        var englishOnly = new Dictionary<string, string>(StringComparer.Ordinal) { ["en"] = "Hello" };

        Assert.Equal("Hallo", ChartTemplateReader.Localize(values, "de", "x"));
        Assert.Equal("Ciao", ChartTemplateReader.Localize(values, "fr", "x"));
        Assert.Equal("Hello", ChartTemplateReader.Localize(englishOnly, "fr", "x"));
        Assert.Equal("x", ChartTemplateReader.Localize(new Dictionary<string, string>(StringComparer.Ordinal), "fr", "x"));
        Assert.Null(ChartTemplateReader.Localize(new Dictionary<string, string>(StringComparer.Ordinal), "fr", null));
    }

    [Fact]
    public void Localize_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => ChartTemplateReader.Localize(null!, "it", null));
}
