// <copyright file="FiscalEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalEngine;
using FatturaFacile.Application.FiscalEngine.Queries;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalEngine;

namespace FatturaFacile.UnitTests.Application.FiscalEngine;

public sealed class FiscalEngineTests
{
    private static readonly DateOnly On = new(2026, 6, 10);

    private readonly FiscalEngineHarness _harness = new();

    [Fact]
    public async Task Countries_AreSorted()
    {
        var countries = await new ListFiscalCountriesQueryHandler(_harness.Engines).Handle(new ListFiscalCountriesQuery(), CancellationToken.None);

        Assert.Equal(["CH", "IT"], countries);
    }

    [Theory]
    [InlineData("2026-06-10", "8.10", "2.60", "3.80")]
    [InlineData("2023-12-31", "7.70", "2.50", "3.70")]
    public async Task SwissRates_FallBackToTheStatutoryFigures(string on, string standard, string reduced, string accommodation)
    {
        var rates = await _harness.Engines.For("ch").VatRatesAsync(DateOnly.Parse(on, System.Globalization.CultureInfo.InvariantCulture), CancellationToken.None);

        Assert.Equal((standard, reduced, accommodation, "0.00"), (rates["standard"], rates["reduced"], rates["accommodation"], rates["zero"]));
    }

    [Fact]
    public async Task SwissRates_PreferTheCompanyRowAndKeepTheMissingCodes()
    {
        _ = _harness.Add("CH", FiscalRuleTypes.VatRate, "standard", 9m);
        _ = _harness.Add("CH", FiscalRuleTypes.VatRate, "standard", 9.5m, own: true);
        _ = _harness.Add("CH", FiscalRuleTypes.VatRate, "reduced", 1m, active: false);

        var rates = await _harness.Engines.For("CH").VatRatesAsync(On, CancellationToken.None);

        Assert.Equal(("9.50", "2.60"), (rates["standard"], rates["reduced"]));
    }

    [Fact]
    public async Task ItalianRates_ComeFromTheTableWhenItHasRows()
    {
        _ = _harness.Add("IT", FiscalRuleTypes.VatRate, "standard", 23m, (new DateOnly(2021, 1, 1), null));
        _ = _harness.Add("IT", FiscalRuleTypes.VatRate, "standard", 22m);
        _ = _harness.Add("IT", FiscalRuleTypes.VatRate, "reduced", 10m, (new DateOnly(2020, 1, 1), new DateOnly(2025, 12, 31)));

        var rates = await _harness.Engines.For("IT").VatRatesAsync(On, CancellationToken.None);

        var rate = Assert.Single(rates);
        Assert.Equal(("standard", "23.00"), (rate.Key, rate.Value));
    }

    [Fact]
    public async Task ItalianRates_FallBackToTheStatutoryFigures()
    {
        var rates = await _harness.Engines.For("IT").VatRatesAsync(On, CancellationToken.None);

        Assert.Equal(("22.00", "10.00", "5.00", "4.00"), (rates["standard"], rates["reduced"], rates["super_reduced"], rates["minimum"]));
    }

    [Theory]
    [InlineData("77.47", false, "0.00")]
    [InlineData("77.475", true, "2.00")]
    [InlineData("77.48", true, "2.00")]
    public async Task StampDuty_IsDueStrictlyAboveTheThreshold(string amount, bool due, string duty)
    {
        var result = await new GetFiscalStampDutyQueryHandler(_harness.Engines, _harness.Clock.Object)
            .Handle(new GetFiscalStampDutyQuery("it", null, amount, null), CancellationToken.None);

        Assert.Equal(new FiscalStampDutyDto(due, duty, "77.47", "IT", On), result);
    }

    [Fact]
    public async Task StampDuty_UsesBothRowsOfTheTableOrNone()
    {
        _ = _harness.Add("IT", FiscalRuleTypes.StampDuty, "invoice_amount", 3m);
        var engine = _harness.Engines.For("IT");

        var half = await engine.StampDutyAsync(100m, On, CancellationToken.None);
        _ = _harness.Add("IT", FiscalRuleTypes.StampDuty, "invoice_threshold", 200m);
        var configured = await engine.StampDutyAsync(100m, On, CancellationToken.None);

        Assert.Equal((true, 2m, "77.47"), half);
        Assert.Equal((false, 0m, "200.00"), configured);
    }

    [Fact]
    public async Task StampDuty_DoesNotExistInSwitzerland()
    {
        var result = await _harness.Engines.For("CH").StampDutyAsync(1_000m, On, CancellationToken.None);

        Assert.Equal((false, 0m, null), result);
    }

    [Theory]
    [InlineData("IT", "ritenuta_professionisti", "20", "1000.025", "200.01", "800.02")]
    [InlineData("ch", "verrechnungssteuer", "35", "1000", "350.00", "650.00")]
    public async Task Withholding_RoundsHalfUp_WithTheUsualCodeOfTheCountry(string country, string code, string rate, string amount, string withheld, string net)
    {
        _ = _harness.Add(country.ToUpperInvariant(), FiscalRuleTypes.WithholdingTax, code, decimal.Parse(rate, System.Globalization.CultureInfo.InvariantCulture));

        var result = await new GetFiscalWithholdingQueryHandler(_harness.Engines, _harness.Clock.Object)
            .Handle(new GetFiscalWithholdingQuery(country, "2026-01-02", amount, null), CancellationToken.None);

        Assert.Equal((code, withheld, net, new DateOnly(2026, 1, 2)), (result.Code, result.Withheld, result.Net, result.On));
    }

    [Fact]
    public async Task Withholding_RefusesACodeWithoutARule()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Engines.WithholdingAsync("IT", 1m, "none", On, CancellationToken.None));

        Assert.Equal(FiscalEngineErrors.RuleNotFound, error.Code);
    }

    [Fact]
    public async Task VatRatesQuery_RefusesAnUnsupportedCountry()
    {
        var handler = new GetFiscalVatRatesQueryHandler(_harness.Engines, _harness.Clock.Object);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new GetFiscalVatRatesQuery("DE", null, null, null), CancellationToken.None));

        Assert.Equal(FiscalEngineErrors.UnsupportedCountry, error.Code);
    }

    [Theory]
    [InlineData(null, null, null, true)]
    [InlineData("2026-01-01", "0", "a.b-c_1", true)]
    [InlineData("01.01.2026", null, null, false)]
    [InlineData(null, "-1", null, false)]
    [InlineData(null, "1000000000000", null, false)]
    [InlineData(null, "abc", null, false)]
    [InlineData(null, null, "a b", false)]
    public void QueryValidator_ChecksTheParameters(string? on, string? amount, string? code, bool valid)
    {
        var result = new GetFiscalVatRatesQueryValidator().Validate(new GetFiscalVatRatesQuery("IT", on, amount, code));

        Assert.Equal(valid, result.IsValid);
    }
}
