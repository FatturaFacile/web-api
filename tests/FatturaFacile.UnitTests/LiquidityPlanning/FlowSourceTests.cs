// <copyright file="FlowSourceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.UnitTests.LiquidityPlanning;

/// <summary>The flow sources of the liquidity forecast that read settings, contracts and manual items.</summary>
public sealed class FlowSourceTests
{
    private static readonly DateOnly Start = new(2027, 1, 1);

    [Fact]
    public async Task ManualItems_AreExpandedIntoTheirOccurrences_WithTheirTierAndCategory()
    {
        List<ForecastManualItem> items =
        [
            new() { Label = "Rent", Tier = "certain", Category = "lease", Direction = "outflow", Amount = 1200.456m, Frequency = "monthly", FirstDate = new DateOnly(2027, 1, 5), EndDate = new DateOnly(2027, 3, 5) },
            new() { Label = "Grant", Tier = "probable", Category = "other", Direction = "inflow", Amount = 5000m, Frequency = "once", FirstDate = new DateOnly(2027, 2, 1) },
        ];

        var flows = await new ManualItemsSource(Repository(items)).FlowsAsync(Context(), CancellationToken.None);

        Assert.Equal(4, flows.Count);
        Assert.Equal((new DateOnly(2027, 1, 5), "outflow", "certain", "lease", "Rent", 1200.46m, null), (flows[0].Date, flows[0].Direction, flows[0].Tier, flows[0].Category, flows[0].Label, flows[0].Amount, flows[0].LabelKey));
        Assert.Equal((new DateOnly(2027, 2, 1), "inflow", "probable", 5000m), (flows[3].Date, flows[3].Direction, flows[3].Tier, flows[3].Amount));
    }

    [Fact]
    public async Task Contracts_InvoiceEveryCycle_OnTheBillingDatePlusThirtyDays()
    {
        var source = ContractsFor(Contract("monthly", new DateOnly(2027, 1, 20), end: null));

        var flows = await source.FlowsAsync(Context(), CancellationToken.None);

        Assert.Equal([new DateOnly(2027, 2, 19), new DateOnly(2027, 3, 22), new DateOnly(2027, 4, 19), new DateOnly(2027, 5, 20), new DateOnly(2027, 6, 19)], flows.Select(f => f.Date));
        Assert.All(flows, f => Assert.Equal((ForecastFlow.Inflow, ForecastFlow.Probable, "recurring_contract", "C-1", 194.40m, "lpApi.category.recurring_contract"), (f.Direction, f.Tier, f.Category, f.Label, f.Amount, f.LabelKey)));
    }

    [Theory]
    [InlineData("quarterly", null, 2)]
    [InlineData("semi_annual", null, 1)]
    [InlineData("annual", null, 1)]
    [InlineData("custom_days", 45, 3)]
    public async Task Contracts_FollowTheirBillingFrequency(string frequency, int? customDays, int expected)
    {
        var contract = Contract(frequency, new DateOnly(2027, 1, 20), end: null, customDays);
        var source = ContractsFor(contract);

        var flows = await source.FlowsAsync(Context(), CancellationToken.None);

        Assert.Equal(expected, flows.Count);
    }

    [Fact]
    public async Task Contracts_StopAtTheirEndDate_AndSkipTheOnesWithoutAmount()
    {
        var ended = Contract("monthly", new DateOnly(2027, 1, 20), end: new DateOnly(2027, 3, 25));
        var free = new RecurringContract(Guid.NewGuid(), "C-2", "Free", "service", Start, "CHF");
        free.SetBilling("monthly", customDays: null, "advance", new DateOnly(2027, 1, 20));
        var source = new ContractsSource(
            Repository<RecurringContract>([ended, free]),
            Repository<RecurringContractLine>([Configured(new RecurringContractLine(ended.Id, "Service", 2m, 100m))]),
            Repository<RecurringCashItem>([]));

        var flows = await source.FlowsAsync(Context(), CancellationToken.None);

        Assert.Equal(3, flows.Count);
    }

    [Fact]
    public async Task Contracts_ReadTheRecurringCashItemsOfTheTreasury()
    {
        List<RecurringCashItem> items =
        [
            new("Fee", category: null, "inflow", 50m, "CHF", RecurringFrequencies.Monthly, new DateOnly(2027, 1, 15), endDate: null),
            new("Rent", category: null, "outflow", 1000m, "CHF", RecurringFrequencies.Quarterly, new DateOnly(2027, 2, 1), endDate: null),
        ];
        var source = new ContractsSource(Repository<RecurringContract>([]), Repository<RecurringContractLine>([]), Repository(items));

        var flows = await source.FlowsAsync(Context(), CancellationToken.None);

        Assert.Equal(6, flows.Count(f => string.Equals(f.Category, "recurring_contract", StringComparison.Ordinal)));
        var rent = flows.Where(f => string.Equals(f.Category, "lease", StringComparison.Ordinal)).ToList();
        Assert.Equal([new DateOnly(2027, 2, 1), new DateOnly(2027, 5, 1)], rent.Select(f => f.Date));
        Assert.Equal(("outflow", "Rent", "lpApi.category.lease"), (rent[0].Direction, rent[0].Label, rent[0].LabelKey));
    }

    [Fact]
    public async Task Personnel_AndTaxEstimate_AreMonthlyEstimatedOutflows()
    {
        var settings = new LiquiditySettings { PayrollMonthlyOverride = 5000m, PayrollPayDay = 31, TaxMonthlyEstimate = 300m };

        var flows = await EmptyPersonnelSource().FlowsAsync(Context(settings), CancellationToken.None);

        var payroll = flows.Where(f => string.Equals(f.Category, "payroll", StringComparison.Ordinal)).ToList();
        var tax = flows.Where(f => string.Equals(f.Category, "tax", StringComparison.Ordinal)).ToList();
        Assert.Equal(6, payroll.Count);
        Assert.Equal(new DateOnly(2027, 1, 28), payroll[0].Date);
        Assert.Equal(("Payroll", 5000m, ForecastFlow.Estimated, "lpApi.category.payroll"), (payroll[0].Label, payroll[0].Amount, payroll[0].Tier, payroll[0].LabelKey));
        Assert.Equal(6, tax.Count);
        Assert.Equal((new DateOnly(2027, 1, 16), "Tax estimate"), (tax[0].Date, tax[0].Label));
    }

    [Fact]
    public async Task Personnel_AndTaxEstimate_FollowTheWindow_AndNeedAPositiveAmount()
    {
        var settings = new LiquiditySettings { PayrollMonthlyOverride = 5000m, PayrollPayDay = 27, TaxMonthlyEstimate = 0m };
        var late = new FlowContext("CHF", new DateOnly(2027, 1, 28), new DateOnly(2027, 7, 27), settings);

        var flows = await EmptyPersonnelSource().FlowsAsync(late, CancellationToken.None);
        var none = await EmptyPersonnelSource().FlowsAsync(Context(), CancellationToken.None);

        Assert.Equal(6, flows.Count);
        Assert.Equal(new DateOnly(2027, 2, 27), flows[0].Date);
        Assert.Empty(none);
    }

    [Fact]
    public async Task Taxes_ReadTheOpenVatSettlements_OnTheSixteenthOfTheFollowingMonth()
    {
        var open = new VatSettlement("monthly", 2026, 12, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31), "IT", "CHF", fiscalPeriodId: null);
        open.ApplyCalculation(new VatSettlementFigures { PayableAmount = 1500.456m }, by: null);
        var late = new VatSettlement("monthly", 2027, 6, new DateOnly(2027, 6, 1), new DateOnly(2027, 6, 30), "IT", "CHF", fiscalPeriodId: null);
        late.ApplyCalculation(new VatSettlementFigures { PayableAmount = 10m }, by: null);
        var source = new PersonnelTaxSource(Repository<VatSettlement>([open, late]), Repository<SwissVatReturn>([]), Repository<F24Delegation>([]));

        var flows = await source.FlowsAsync(Context(), CancellationToken.None);

        var vat = Assert.Single(flows);
        Assert.Equal((new DateOnly(2027, 1, 16), "VAT", 1500.46m, ForecastFlow.Estimated, "tax"), (vat.Date, vat.Label, vat.Amount, vat.Tier, vat.Category));
    }

    [Fact]
    public async Task Capex_NeedsAnApprovedBudgetWithInvestmentAccounts()
    {
        var source = new CapexDebtSource(Repository<LedgerBudget>([]), Repository<LedgerBudgetLine>([]), Repository<FiscalYear>([]), Repository<LedgerAccount>([]));

        Assert.Empty(await source.FlowsAsync(Context(), CancellationToken.None));
    }

    private static FlowContext Context(LiquiditySettings? settings = null) => new("CHF", Start, Start.AddDays(180), settings ?? new LiquiditySettings());

    private static PersonnelTaxSource EmptyPersonnelSource() =>
        new(Repository<VatSettlement>([]), Repository<SwissVatReturn>([]), Repository<F24Delegation>([]));

    private static RecurringContractLine Configured(RecurringContractLine line)
    {
        line.Configure(productId: null, sortOrder: 1, discountPercent: 10m, vatRateId: null, taxRate: 8m, prorationMode: "none");
        return line;
    }

    private static RecurringContract Contract(string frequency, DateOnly next, DateOnly? end, int? customDays = null)
    {
        var contract = new RecurringContract(Guid.NewGuid(), "C-1", "Service", "service", Start, "CHF");
        contract.SetStatus("active");
        contract.SetBilling(frequency, customDays, "advance", next);
        contract.SetTerm(Start, end);
        return contract;
    }

    private static ContractsSource ContractsFor(RecurringContract contract) => new(
        Repository<RecurringContract>([contract]),
        Repository<RecurringContractLine>([Configured(new RecurringContractLine(contract.Id, "Service", 2m, 100m))]),
        Repository<RecurringCashItem>([]));

    private static IRepository<T> Repository<T>(IReadOnlyList<T> items)
        where T : class, IEntity
    {
        var repository = new Mock<IRepository<T>>();
        _ = repository.Setup(r => r.ListAsync(It.IsAny<Expression<Func<T, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync(items);
        return repository.Object;
    }
}
