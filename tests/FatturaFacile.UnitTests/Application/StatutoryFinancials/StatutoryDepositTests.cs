// <copyright file="StatutoryDepositTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.StatutoryFinancials;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.StatutoryFinancials;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.Application.StatutoryFinancials;

public sealed class StatutoryDepositTests
{
    private static readonly FiscalYear Year = new("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

    [Fact]
    public void Xbrl_EscapesTheIdentifierAndWritesTheFacts()
    {
        var source = Source([Line("it.bs.assets", "itcc-ci:TotaleAttivo", "10.0000"), Line("it.bs.zero", "itcc-ci:Zero", "0.0000", isTotal: false)]) with
        {
            Identifier = "<IT>&\u0001\"1\"",
            PriorYear = new FiscalYear("FY2025", new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31)),
            Notes = new JsonObject { ["workforce"] = new JsonObject { ["total_headcount"] = "3.0000" } },
        };

        var document = XDocument.Parse(Encoding.UTF8.GetString(XbrlInstanceBuilder.Build(source)));

        Assert.Equal("<IT>&\"1\"", document.Descendants(XbrlInstanceBuilder.Xbrli + "identifier").First().Value);
        XNamespace ns = source.Taxonomy.Namespace;
        Assert.Equal("10.00", document.Root!.Element(ns + "TotaleAttivo")!.Value);
        Assert.Null(document.Root.Element(ns + "Zero"));
        Assert.Equal("3.00", document.Root.Element(ns + "NumberOfEmployeesAverage")!.Value);
        Assert.Equal(4, document.Root.Elements(XbrlInstanceBuilder.Xbrli + "context").Count());
    }

    [Theory]
    [InlineData(StatutoryVocabulary.ItOrdinary, "IT", "EUR")]
    [InlineData(StatutoryVocabulary.ChCo, "CH", "CHF")]
    public void Xbrl_UsesTheTaxonomyOfTheStandard(string standard, string jurisdiction, string unit)
    {
        var strategy = StatutoryStandards.For(standard);

        Assert.Equal(jurisdiction, strategy.Jurisdiction);
        Assert.Equal(unit, strategy.Taxonomy.Unit);
        Assert.Equal(strategy.TaxonomyVersion, strategy.Taxonomy.Version);
    }

    [Fact]
    public void Ratios_AreUndefinedWithoutADenominator()
    {
        var snapshot = new FinancialSnapshot(new Dictionary<string, decimal>(StringComparer.Ordinal) { ["net_profit"] = 10m, ["cash"] = 4m });

        Assert.Null(RatioEngine.Value("ROE", snapshot));
        Assert.Null(RatioEngine.Value("PFN_EBITDA", snapshot));
        Assert.Null(RatioEngine.Value("UNKNOWN", snapshot));
        Assert.Equal(-4m, RatioEngine.Value("PFN", snapshot));
    }

    [Fact]
    public void Simulation_ChangesOnlyWhatIsGiven()
    {
        var snapshot = new FinancialSnapshot(new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["ebit"] = 100m,
            ["depreciation"] = 20m,
            ["net_profit"] = 50m,
            ["revenue"] = 1000m,
            ["expected_cash_flow_6m"] = 60m,
            ["debt_service_6m"] = 40m,
            ["opening_liquidity"] = 5m,
        });

        var simulated = snapshot.Simulate(new WhatIf { EbitdaChangePercent = 10m, RevenueChangePercent = -50m, ExtraLiquidity = 5m, DebtServiceSixMonths = 80m });

        Assert.Equal(112m, simulated["ebit"]);
        Assert.Equal(62m, simulated["net_profit"]);
        Assert.Equal(66m, simulated["expected_cash_flow_6m"]);
        Assert.Equal(500m, simulated["revenue"]);
        Assert.Equal(80m, simulated["debt_service_6m"]);
        Assert.Equal(10m, simulated["opening_liquidity"]);
        Assert.Equal(100m, snapshot["ebit"]);
    }

    [Fact]
    public async Task Indicators_AreRatedAndAlerted()
    {
        var texts = await TextsAsync(new() { ["sfs.template.alert.critical.body"] = "{{label}} {{value}} {{threshold}}" });
        var snapshot = new FinancialSnapshot(new Dictionary<string, decimal>(StringComparer.Ordinal) { ["equity"] = -1m });

        var result = RatioEngine.Compute("IT", snapshot, new WhatIf(), texts);

        var negative = result.Indicators.Single(i => string.Equals(i.Code, "NEGATIVE_EQUITY", StringComparison.Ordinal));
        Assert.Equal("critical", negative.Status);
        Assert.Equal("critical", result.AlertLevel);
        Assert.Contains(result.Alerts, a => string.Equals(a.Code, "NEGATIVE_EQUITY", StringComparison.Ordinal));
        Assert.Contains(result.Indicators, i => string.Equals(i.Status, "n/a", StringComparison.Ordinal));
        Assert.Null(result.Dscr.Value);
    }

    [Theory]
    [InlineData("-101", "ebitda_change_percent")]
    [InlineData("1001", "ebitda_change_percent")]
    public void Simulation_RejectsAChangeOutOfRange(string value, string field)
    {
        var result = new WhatIfValidator().Validate(new WhatIf { EbitdaChangePercent = SfMoney.Parse(value), DebtServiceSixMonths = -1m });

        Assert.Equal(["what_if." + field, "what_if.debt_service_6m"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Documents_AreOrdinaryPdfFilesThatSayTheyAreNotPdfA()
    {
        var texts = await TextsAsync(new() { ["sfs.template.report.not_pdfa.title"] = "Not a PDF/A file" });
        var content = new DocumentContent
        {
            Texts = texts,
            Placeholders = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["company_name"] = "Acme",
                ["fiscal_year"] = "FY2026",
                ["currency"] = "EUR",
                ["legal_reference"] = "c.c.",
            },
            Scale = 2,
            BalanceSheet = [Line("it.bs.assets", null, "10.0000")],
            IncomeStatement = [Line("it.is.profit", null, "1.0000")],
            Indicators = new IndicatorsDto(),
            Italian = true,
        };

        foreach (var kind in StatutoryArtifactKinds.Documents)
        {
            var text = Encoding.Latin1.GetString(DepositDocumentComposer.Write(kind, content, new MeetingDetails()));

            Assert.StartsWith("%PDF-1.", text, StringComparison.Ordinal);
            Assert.Contains("Not a PDF/A file", text, StringComparison.Ordinal);
            Assert.DoesNotContain("pdfaid", text, StringComparison.Ordinal);
        }
    }

    private static Task<StatutoryTexts> TextsAsync(Dictionary<string, string> entries)
    {
        var translator = new Mock<ITranslator>();
        _ = translator
            .Setup(t => t.GetBundleAsync(It.IsAny<LocaleCode>(), "sfs", It.IsAny<CancellationToken>()))
            .ReturnsAsync(entries);
        return StatutoryTexts.LoadAsync(translator.Object, "en", CancellationToken.None);
    }

    private static StatutoryLineDto Line(string code, string? element, string amount, bool isTotal = true) =>
        new() { Code = code, XbrlElement = element, Amount = amount, ComparativeAmount = amount, IsTotal = isTotal };

    private static XbrlSource Source(IReadOnlyList<StatutoryLineDto> balance) => new()
    {
        Taxonomy = StatutoryStandards.For(StatutoryVocabulary.ItOrdinary).Taxonomy,
        Scale = 2,
        Identifier = "IT1",
        Year = Year,
        BalanceSheet = balance,
        IncomeStatement = [],
    };
}
