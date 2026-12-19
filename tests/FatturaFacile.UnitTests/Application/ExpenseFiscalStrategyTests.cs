// <copyright file="ExpenseFiscalStrategyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The Italian and Swiss fiscal rules of expense management: line assessment, mileage rates and per-diem allowances.</summary>
public sealed class ExpenseFiscalStrategyTests
{
    private static readonly DateOnly Day = new(2028, 3, 10);

    /// <summary>A payment that cannot be traced is a taxable benefit for meals, lodging and transport; a corporate card is always traceable.</summary>
    [Fact]
    public void Italy_FlagsPaymentsThatCannotBeTraced()
    {
        var strategy = ItalianStrategy([]);

        var warning = strategy.AssessLine(Facts(traceable: false));
        var blocking = strategy.AssessLine(Facts(traceable: false, blockNonTraceable: true));
        var card = strategy.AssessLine(Facts(traceable: false, payment: ExpensePaymentMethods.CorporateCard));
        var supplies = strategy.AssessLine(Facts(traceable: false, meal: false));

        Assert.True(warning.IsTaxableBenefit);
        Assert.False(warning.IsTraceable);
        Assert.Equal(ExpenseSeverities.Warning, Assert.Single(warning.Violations).Severity);
        Assert.Equal("meals", warning.Violations[0].Params["category"]);
        Assert.Equal(ExpenseSeverities.Blocking, Assert.Single(blocking.Violations).Severity);
        Assert.True(card.IsTraceable);
        Assert.False(card.IsTaxableBenefit);
        Assert.Empty(card.Violations);
        Assert.False(supplies.IsTaxableBenefit);
        Assert.Empty(supplies.Violations);
    }

    /// <summary>The VAT is recovered only with a tax number, a traceable payment and a category that allows it.</summary>
    [Fact]
    public void Italy_RecoversTheVat_OnlyWhenAllowed()
    {
        var strategy = ItalianStrategy([]);

        var recovered = strategy.AssessLine(Facts(vat: 22m, taxId: "IT123"));
        var noTaxId = strategy.AssessLine(Facts(vat: 22m, taxId: null));
        var notRecoverable = strategy.AssessLine(Facts(vat: 22m, taxId: "IT123", vatRecoverable: false));
        var noVat = strategy.AssessLine(Facts(vat: 0m, taxId: null));

        Assert.Equal(22m, recovered.VatRecoverableAmount);
        Assert.Empty(recovered.Violations);
        Assert.Equal(0m, noTaxId.VatRecoverableAmount);
        Assert.Equal(["missing_merchant_tax_id", "vat_not_recoverable"], noTaxId.Violations.Select(v => v.Code));
        Assert.Equal(["vat_not_recoverable"], notRecoverable.Violations.Select(v => v.Code));
        Assert.Empty(noVat.Violations);
    }

    /// <summary>The Italian trasferta limits depend on the destination and the method.</summary>
    [Fact]
    public void Italy_AppliesTheTrasfertaLimits()
    {
        var strategy = ItalianStrategy([]);

        var domestic = strategy.CalculatePerDiem(PerDiem("IT", ExpenseDestinationTypes.Domestic, ExpenseAllowanceMethods.FlatRate, days: 2m, rate: 60m));
        var abroad = strategy.CalculatePerDiem(PerDiem("DE", ExpenseDestinationTypes.Domestic, ExpenseAllowanceMethods.FlatRate, days: 1m));
        var international = strategy.CalculatePerDiem(PerDiem("IT", ExpenseDestinationTypes.International, ExpenseAllowanceMethods.FlatRate, days: 1m));
        var analytic = strategy.CalculatePerDiem(PerDiem("IT", ExpenseDestinationTypes.Domestic, ExpenseAllowanceMethods.Analytic, days: 3m));
        var analyticAbroad = strategy.CalculatePerDiem(PerDiem("FR", ExpenseDestinationTypes.Domestic, ExpenseAllowanceMethods.Analytic, days: 1m, rate: 30m));
        var municipality = strategy.CalculatePerDiem(PerDiem("IT", ExpenseDestinationTypes.Municipality, ExpenseAllowanceMethods.FlatRate, days: 1m, rate: 10m));
        var mixed = strategy.CalculatePerDiem(PerDiem("IT", ExpenseDestinationTypes.Domestic, ExpenseAllowanceMethods.Mixed, days: 1m, meals: true, lodging: true));

        Assert.Equal(60m, domestic.RatePerDay);
        Assert.Equal(120m, domestic.GrossAmount);
        Assert.Equal(92.96m, domestic.TaxFreeAmount);
        Assert.Equal(27.04m, domestic.TaxableExcessAmount);
        var warning = Assert.Single(domestic.Warnings);
        Assert.Equal("taxable_per_diem_excess", warning.Code);
        Assert.Equal("27.04", warning.Params["excess"]);
        Assert.Equal("46.48", warning.Params["daily_limit"]);
        Assert.Equal(77.47m, abroad.GrossAmount);
        Assert.Equal(77.47m, international.DailyTaxFreeLimit);
        Assert.Empty(abroad.Warnings);
        Assert.Equal(0m, analytic.GrossAmount);
        Assert.Equal(15.49m, analytic.DailyTaxFreeLimit);
        Assert.Equal(25.82m, analyticAbroad.DailyTaxFreeLimit);
        Assert.Equal(4.18m, analyticAbroad.TaxableExcessAmount);
        Assert.Equal(0m, municipality.DailyTaxFreeLimit);
        Assert.Equal(10m, municipality.TaxableExcessAmount);
        Assert.Equal(15.50m, mixed.GrossAmount);
        Assert.Equal(30.98m, mixed.Reductions);
    }

    /// <summary>The Italian mileage rate comes from the ACI tables; an unknown vehicle is an error.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Italy_ResolvesTheAciRate_OrFails()
    {
        var row = Rate(ExpenseCalculationSources.ItAciTable, "PANDA", 15000, new DateOnly(2028, 1, 1), 0.3962m);
        var strategy = ItalianStrategy([row]);

        var resolved = await strategy.ResolveMileageRateAsync(new ExpenseMileageRateRequest("PANDA", Day, AnnualKmBracket: null, RequestedSource: null, PolicyRatePerKm: null), CancellationToken.None);
        var failure = await Assert.ThrowsAsync<FatturaFacile.Domain.Exceptions.FieldRuleViolationException>(() =>
            strategy.ResolveMileageRateAsync(new ExpenseMileageRateRequest("UNKNOWN", Day, AnnualKmBracket: null, RequestedSource: null, PolicyRatePerKm: null), CancellationToken.None));

        Assert.Equal(ExpenseCalculationSources.ItAciTable, resolved.Source);
        Assert.Equal(0.3962m, resolved.RatePerKm);
        Assert.Equal("EUR", resolved.Currency);
        Assert.Equal(new DateOnly(2028, 1, 1), resolved.EffectiveDate);
        Assert.Equal("expense_vehicle_rate_not_found", failure.Code);
    }

    /// <summary>The vehicle table prefers the company rows, the latest start and the bracket asked for.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task VehicleRates_PreferTheBracketAskedFor_ThenTheLowestOne()
    {
        var low = Rate(ExpenseCalculationSources.ItAciTable, "GOLF", 15000, new DateOnly(2028, 1, 1), 0.55m);
        var high = Rate(ExpenseCalculationSources.ItAciTable, "GOLF", 30000, new DateOnly(2028, 1, 1), 0.43m);
        var old = Rate(ExpenseCalculationSources.ItAciTable, "GOLF", 15000, new DateOnly(2024, 1, 1), 0.5m);
        var future = Rate(ExpenseCalculationSources.ItAciTable, "GOLF", 15000, new DateOnly(2029, 1, 1), 0.6m);
        var expired = Rate(ExpenseCalculationSources.ItAciTable, "GOLF", 15000, new DateOnly(2020, 1, 1), 0.2m, new DateOnly(2021, 1, 1));
        var other = Rate(ExpenseCalculationSources.ChTcs, "GOLF", 15000, new DateOnly(2028, 1, 1), 0.9m);
        var rates = VehicleRates([low, high, old, future, expired, other]);

        var exact = await rates.FindAsync(ExpenseCalculationSources.ItAciTable, "GOLF", Day, 30000, CancellationToken.None);
        var lowest = await rates.FindAsync(ExpenseCalculationSources.ItAciTable, "GOLF", Day, annualKmBracket: null, CancellationToken.None);
        var missing = await rates.FindAsync(ExpenseCalculationSources.ItAciTable, "GOLF", Day, 99000, CancellationToken.None);
        var none = await rates.FindAsync(ExpenseCalculationSources.ItAciTable, "NOPE", Day, annualKmBracket: null, CancellationToken.None);

        Assert.Same(high, exact);
        Assert.Same(low, lowest);
        Assert.Same(low, missing);
        Assert.Null(none);
    }

    /// <summary>A row of the company beats the shared row of the same day.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task VehicleRates_PreferTheRowOfTheCompany()
    {
        var shared = Rate(ExpenseCalculationSources.ItAciTable, "GOLF", 15000, new DateOnly(2028, 1, 1), 0.55m);
        var own = Rate(ExpenseCalculationSources.ItAciTable, "GOLF", 15000, new DateOnly(2027, 1, 1), 0.5m);
        own.AssignTenant(Guid.NewGuid());

        var found = await VehicleRates([shared, own]).FindAsync(ExpenseCalculationSources.ItAciTable, "GOLF", Day, 15000, CancellationToken.None);

        Assert.Same(own, found);
    }

    /// <summary>The Swiss VAT rule accepts a receipt without recipient up to 400.</summary>
    [Fact]
    public void Switzerland_RecoversTheVat_UpToTheCeilingWithoutRecipient()
    {
        var strategy = SwissStrategy([]);

        var withTaxId = strategy.AssessLine(Facts(vat: 8m, taxId: "CHE-1", amount: 900m));
        var small = strategy.AssessLine(Facts(vat: 8m, taxId: null, amount: 400m));
        var large = strategy.AssessLine(Facts(vat: 8m, taxId: null, amount: 400.01m));
        var notRecoverable = strategy.AssessLine(Facts(vat: 8m, taxId: "CHE-1", vatRecoverable: false));
        var none = strategy.AssessLine(Facts(traceable: false, vat: 0m, taxId: null));

        Assert.Equal(8m, withTaxId.VatRecoverableAmount);
        Assert.Equal(8m, small.VatRecoverableAmount);
        Assert.Equal(0m, large.VatRecoverableAmount);
        Assert.Equal(["vat_not_recoverable"], large.Violations.Select(v => v.Code));
        Assert.Equal(["vat_not_recoverable"], notRecoverable.Violations.Select(v => v.Code));
        Assert.False(none.IsTraceable);
        Assert.False(none.IsTaxableBenefit);
    }

    /// <summary>The Swiss daily limit comes from the policy or the defaults and is reduced for reimbursed meals and lodging.</summary>
    [Fact]
    public void Switzerland_AppliesTheDailyLimits()
    {
        var strategy = SwissStrategy([]);

        var domestic = strategy.CalculatePerDiem(PerDiem("CH", ExpenseDestinationTypes.Domestic, ExpenseAllowanceMethods.FlatRate, days: 2m));
        var international = strategy.CalculatePerDiem(PerDiem("DE", ExpenseDestinationTypes.International, ExpenseAllowanceMethods.FlatRate, days: 1m));
        var policy = strategy.CalculatePerDiem(PerDiem("CH", ExpenseDestinationTypes.Domestic, ExpenseAllowanceMethods.FlatRate, days: 1m, rate: 130m, limit: 100m));
        var municipality = strategy.CalculatePerDiem(PerDiem("CH", ExpenseDestinationTypes.Municipality, ExpenseAllowanceMethods.FlatRate, days: 1m));
        var mixed = strategy.CalculatePerDiem(PerDiem("CH", ExpenseDestinationTypes.Domestic, ExpenseAllowanceMethods.Mixed, days: 1m, meals: true, lodging: false));
        var analytic = strategy.CalculatePerDiem(PerDiem("CH", ExpenseDestinationTypes.Domestic, ExpenseAllowanceMethods.Analytic, days: 1m));

        Assert.Equal(240m, domestic.GrossAmount);
        Assert.Equal(120m, domestic.DailyTaxFreeLimit);
        Assert.Equal(180m, international.GrossAmount);
        Assert.Equal(130m, policy.GrossAmount);
        Assert.Equal(30m, policy.TaxableExcessAmount);
        Assert.Equal(0m, municipality.GrossAmount);
        Assert.Equal(80m, mixed.GrossAmount);
        Assert.Equal(40m, mixed.Reductions);
        Assert.Equal(0m, analytic.GrossAmount);
    }

    /// <summary>The Swiss mileage rate comes from the TCS table when asked for and found, otherwise from the regulation.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Switzerland_ResolvesTheMileageRate()
    {
        var tcs = Rate(ExpenseCalculationSources.ChTcs, "TCS-COMPACT", 15000, new DateOnly(2024, 1, 1), 0.68m, currency: "CHF");
        var strategy = SwissStrategy([tcs]);

        var fromTable = await strategy.ResolveMileageRateAsync(new ExpenseMileageRateRequest("TCS-COMPACT", Day, AnnualKmBracket: null, ExpenseCalculationSources.ChTcs, PolicyRatePerKm: null), CancellationToken.None);
        var unknownVehicle = await strategy.ResolveMileageRateAsync(new ExpenseMileageRateRequest("OTHER", Day, AnnualKmBracket: null, ExpenseCalculationSources.ChTcs, 0.75m), CancellationToken.None);
        var regulation = await strategy.ResolveMileageRateAsync(new ExpenseMileageRateRequest("TCS-COMPACT", Day, AnnualKmBracket: null, RequestedSource: null, 0.75m), CancellationToken.None);
        var fallback = await strategy.ResolveMileageRateAsync(new ExpenseMileageRateRequest("TCS-COMPACT", Day, AnnualKmBracket: null, RequestedSource: null, PolicyRatePerKm: null), CancellationToken.None);

        Assert.Equal(ExpenseCalculationSources.ChTcs, fromTable.Source);
        Assert.Equal(0.68m, fromTable.RatePerKm);
        Assert.Equal(ExpenseCalculationSources.ChSpesenreglement, unknownVehicle.Source);
        Assert.Equal(0.75m, unknownVehicle.RatePerKm);
        Assert.Equal("CHF", regulation.Currency);
        Assert.Null(regulation.EffectiveDate);
        Assert.Equal(0.7m, fallback.RatePerKm);
    }

    /// <summary>Every strategy is found by its jurisdiction and an unknown jurisdiction falls back to Italy.</summary>
    [Fact]
    public void Registry_FindsTheJurisdiction_AndFallsBackToItaly()
    {
        var registry = new ExpenseStrategyRegistry([ItalianStrategy([]), SwissStrategy([])]);

        Assert.Equal("CH", registry.For("ch").Jurisdiction);
        Assert.Equal("IT", registry.For("IT").Jurisdiction);
        Assert.Equal("IT", registry.For("FR").Jurisdiction);
        Assert.Equal("IT", registry.For(null).Jurisdiction);
        Assert.Equal(["it_art51_tuir", "it_traceable_payment", "it_aci_tables", "it_per_diem_limits"], registry.For("IT").NoticeCodes);
        Assert.Equal(["ch_spesenreglement", "ch_tcs_mileage"], registry.For("CH").NoticeCodes);
    }

    /// <summary>A third of the limit is taken away for each reimbursed meal and lodging, and the limit never goes below zero.</summary>
    [Fact]
    public void Reductions_TakeAThirdAway()
    {
        Assert.Equal(46.48m, ExpensePerDiemReductions.Apply(46.48m, meals: false, lodging: false));
        Assert.Equal(30.99m, ExpensePerDiemReductions.Apply(46.48m, meals: true, lodging: false));
        Assert.Equal(15.50m, ExpensePerDiemReductions.Apply(46.48m, meals: true, lodging: true));
        Assert.Equal(0m, ExpensePerDiemReductions.Apply(0m, meals: true, lodging: true));
        Assert.True(ExpensePerDiemReductions.IsAnalytic(ExpenseAllowanceMethods.Analytic));
        Assert.False(ExpensePerDiemReductions.IsAnalytic(ExpenseAllowanceMethods.Mixed));
        Assert.True(ExpensePerDiemReductions.IsMixed(ExpenseAllowanceMethods.Mixed));
        Assert.False(ExpensePerDiemReductions.IsMixed(ExpenseAllowanceMethods.FlatRate));
    }

    private static ExpenseAciVehicleRate Rate(string source, string code, int bracket, DateOnly from, decimal perKm, DateOnly? to = null, string currency = "EUR") => new()
    {
        Source = source,
        VehicleCode = code,
        AnnualKmBracket = bracket,
        ValidFrom = from,
        ValidTo = to,
        RatePerKm = perKm,
        Currency = currency,
        RatePeriod = "period",
    };

    private static ExpenseVehicleRates VehicleRates(IReadOnlyList<ExpenseAciVehicleRate> rows)
    {
        var repository = new Mock<IRepository<ExpenseAciVehicleRate>>();
        _ = repository.Setup(r => r.Query()).Returns(rows.AsQueryable());
        var queries = new Mock<IQueryExecutor>();
        _ = queries
            .Setup(q => q.ToListAsync(It.IsAny<IQueryable<ExpenseAciVehicleRate>>(), It.IsAny<CancellationToken>()))
            .Returns((IQueryable<ExpenseAciVehicleRate> query, CancellationToken _) => Task.FromResult<IReadOnlyList<ExpenseAciVehicleRate>>([.. query]));
        return new ExpenseVehicleRates(repository.Object, queries.Object);
    }

    private static ItalianExpenseStrategy ItalianStrategy(IReadOnlyList<ExpenseAciVehicleRate> rows) => new(VehicleRates(rows));

    private static SwissExpenseStrategy SwissStrategy(IReadOnlyList<ExpenseAciVehicleRate> rows) => new(VehicleRates(rows));

#pragma warning disable S107
    private static ExpenseLineFacts Facts(
        bool traceable = true,
        bool meal = true,
        string payment = ExpensePaymentMethods.EmployeeOutOfPocket,
        bool blockNonTraceable = false,
        decimal vat = 0m,
        string? taxId = null,
        bool vatRecoverable = true,
        decimal amount = 50m) =>
        new("meals", meal, IsLodging: false, IsTransport: false, vatRecoverable, payment, traceable, amount, vat, taxId, blockNonTraceable);

    private static ExpensePerDiemFacts PerDiem(string country, string destination, string method, decimal days, decimal? rate = null, bool meals = false, bool lodging = false, decimal? limit = null) =>
        new(country, destination, method, days, rate, lodging, meals, limit);
#pragma warning restore S107
}
