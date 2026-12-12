// <copyright file="TreasuryForecastEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.UnitTests.Domain.Treasury;

public sealed class TreasuryForecastEntitiesTests
{
    private static readonly DateOnly Day = new(2026, 3, 10);

    [Fact]
    public void PagoPaNotice_StartsPending_LinksItsReceivable_AndIsCancelledOrPaid()
    {
        var invoice = Guid.NewGuid();
        var reference = Guid.NewGuid();
        var notice = new PagoPaPaymentNotice(" Mario Rossi ", 10.5m, "eur", Day, " Invoice 1 ", "0000000000101", "302000000000010100", "01234567890");
        var paid = new PagoPaPaymentNotice("Anna", 1m, "EUR", Day, "x", "0000000000202", "302000000000020200", "01234567890");
        var cancelled = new PagoPaPaymentNotice("Anna", 1m, "EUR", Day, "x", "0000000000303", "302000000000030300", "01234567890");

        notice.Link(invoice, "order", reference, "RSSMRA80A01H501U");
        paid.MarkPaid(new DateTime(2026, 3, 11, 8, 0, 0, DateTimeKind.Utc));
        cancelled.Cancel();

        Assert.Equal(("Mario Rossi", "EUR", "Invoice 1", true, PagoPaNoticeStatuses.Pending), (notice.DebtorName, notice.Currency, notice.Causale, notice.IsPending, notice.Status));
        Assert.Equal((invoice, "order", reference, "RSSMRA80A01H501U"), (notice.InvoiceId, notice.ReferenceType, notice.ReferenceId, notice.DebtorFiscalCode));
        Assert.Equal((PagoPaNoticeStatuses.Paid, false, new DateTime(2026, 3, 11, 8, 0, 0, DateTimeKind.Utc)), (paid.Status, paid.IsPending, paid.PaidAt));
        Assert.Equal((PagoPaNoticeStatuses.Cancelled, false), (cancelled.Status, cancelled.IsPending));
        Assert.Equal(["pending", "paid", "expired", "cancelled"], PagoPaNoticeStatuses.All);
        _ = Assert.Throws<ArgumentException>(() => new PagoPaPaymentNotice(" ", 1m, "EUR", Day, "x", "i", "n", "c"));
    }

    [Fact]
    public void PagoPaIuvCounter_TakesProgressiveNumbers()
    {
        var counter = new PagoPaIuvCounter();
        var tenant = Guid.NewGuid();

        counter.AssignTenant(tenant);

        Assert.Equal((1L, 2L, 3L), (counter.TakeNext(), counter.TakeNext(), counter.TakeNext()));
        Assert.Equal((tenant, 3L), (counter.TenantId, counter.LastSequence));
    }

    [Fact]
    public void ForecastScenario_StartsActiveWithoutAssumptions_AndTakesDescriptionAssumptionsAndBaseline()
    {
        var scenario = new ForecastScenario("STRESS", " Stress ");

        scenario.Describe("  Late customers ");
        scenario.SetAssumptions(10, -2, 0.9m);
        scenario.MarkBaseline();

        Assert.Equal(("STRESS", "Stress", "Late customers", true, true), (scenario.Code, scenario.Name, scenario.Description, scenario.IsActive, scenario.IsBaseline));
        Assert.Equal((10, -2, 0.9m), (scenario.CollectionDelayDays, scenario.DisbursementAccelerationDays, scenario.SalesGrowthFactor));
        Assert.Equal((0, 0, 1m, false), (new ForecastScenario("A", "B").CollectionDelayDays, new ForecastScenario("A", "B").DisbursementAccelerationDays, new ForecastScenario("A", "B").SalesGrowthFactor, new ForecastScenario("A", "B").IsBaseline));
        _ = Assert.Throws<ArgumentException>(() => new ForecastScenario(string.Empty, "Name"));
    }

    [Fact]
    public void RecurringItem_DefaultsItsCategory_AndListsItsOccurrencesWithinTheWindow()
    {
        var weekly = new RecurringCashItem("Salary", null, ForecastFlowTypes.Outflow, 100m, "chf", RecurringFrequencies.Weekly, Day, Day.AddDays(15));
        var monthly = new RecurringCashItem("Rent", "rent", ForecastFlowTypes.Outflow, 50m, "EUR", RecurringFrequencies.Monthly, new DateOnly(2026, 1, 31), null);
        var quarterly = new RecurringCashItem("Tax", "tax", ForecastFlowTypes.Outflow, 50m, "EUR", RecurringFrequencies.Quarterly, Day, null);
        var yearly = new RecurringCashItem("Licence", "it", ForecastFlowTypes.Inflow, 50m, "EUR", RecurringFrequencies.Yearly, Day, null);

        Assert.Equal(("other", "CHF", true), (weekly.Category, weekly.Currency, weekly.IsActive));
        Assert.Equal([Day, Day.AddDays(7), Day.AddDays(14)], weekly.OccurrencesBetween(Day, Day.AddDays(60)));
        Assert.Equal([Day.AddDays(7), Day.AddDays(14)], weekly.OccurrencesBetween(Day.AddDays(1), Day.AddDays(60)));
        Assert.Equal([new DateOnly(2026, 1, 31), new DateOnly(2026, 2, 28), new DateOnly(2026, 3, 28)], monthly.OccurrencesBetween(new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31)));
        Assert.Equal([Day, Day.AddMonths(3), Day.AddMonths(6)], quarterly.OccurrencesBetween(Day, Day.AddMonths(7)));
        Assert.Equal([Day, Day.AddYears(1)], yearly.OccurrencesBetween(Day, Day.AddYears(1)));
        Assert.Empty(yearly.OccurrencesBetween(Day.AddDays(1), Day.AddDays(30)));
        Assert.Equal(["weekly", "monthly", "quarterly", "yearly"], RecurringFrequencies.All);
        Assert.Equal(["inflow", "outflow"], ForecastFlowTypes.All);
    }

    [Fact]
    public void RecurringItem_StopsAtTheGuard_WhenTheWindowIsHuge()
    {
        var weekly = new RecurringCashItem("Many", null, ForecastFlowTypes.Inflow, 1m, "EUR", RecurringFrequencies.Weekly, Day, null);

        var dates = weekly.OccurrencesBetween(Day, Day.AddYears(100));

        Assert.Equal(1000, dates.Count);
    }

    [Fact]
    public void CashForecast_StartsWithItsOpeningCash_AndStoresTheEvaluation()
    {
        var scenario = Guid.NewGuid();
        var forecast = new CashForecast(scenario, " FCST-1 ", Day, 90, 1000m, CashForecast.DefaultMinLiquidityThreshold);

        Assert.Equal((scenario, "FCST-1", 90, 1000m, 1000m, 0m, 0m, false), (forecast.ForecastScenarioId, forecast.ForecastNumber, forecast.HorizonDays, forecast.OpeningCashBalance, forecast.ClosingCashBalance, forecast.ProjectedInflows, forecast.ProjectedOutflows, forecast.DeficitDetected));

        forecast.ApplyEvaluation(700m, 100m, 1600m, deficit: true, deficitDate: Day.AddDays(3));

        Assert.Equal((700m, 100m, 1600m, true, (DateOnly?)Day.AddDays(3)), (forecast.ProjectedInflows, forecast.ProjectedOutflows, forecast.ClosingCashBalance, forecast.DeficitDetected, forecast.DeficitDate));
        Assert.Equal([30, 60, 90, 180, 360], CashForecastHorizons.All);
        Assert.Equal(90, CashForecastHorizons.Default);
    }

    [Fact]
    public void CashForecastLine_WeightsItsAmount_AndKeepsItsSource()
    {
        var forecast = Guid.NewGuid();
        var source = Guid.NewGuid();
        var line = new CashForecastLine(forecast, Day, CashForecastLine.ReceivablesCategory, ForecastFlowTypes.Inflow, 0.7m, 100.555m, "eur", " AR-1 ", source);
        var plain = new CashForecastLine(forecast, Day, CashForecastLine.PayablesCategory, ForecastFlowTypes.Outflow, 1m, 50m, "EUR", null, null);

        Assert.Equal((forecast, Day, "ar_invoices", "inflow", 0.7m, 100.555m, 70.39m, "EUR", "AR-1", source), (line.CashForecastId, line.ProjectedDate, line.SourceCategory, line.FlowType, line.ConfidenceWeight, line.ExpectedAmount, line.WeightedAmount, line.Currency, line.SourceReference, line.SourceEntityId));
        Assert.Equal((50m, "ap_procurement", null, null), (plain.WeightedAmount, plain.SourceCategory, plain.SourceReference, plain.SourceEntityId));
        var tenant = Guid.NewGuid();
        line.AssignTenant(tenant);
        Assert.Equal(tenant, line.TenantId);
    }
}
