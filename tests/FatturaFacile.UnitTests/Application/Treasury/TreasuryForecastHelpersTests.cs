// <copyright file="TreasuryForecastHelpersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.CashForecasts;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.Forecasts;
using FatturaFacile.Application.Treasury.Kpis;
using FatturaFacile.Application.Treasury.PagoPa;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Treasury;

public sealed class TreasuryForecastHelpersTests
{
    private static readonly DateOnly Start = new(2026, 3, 10);

    [Fact]
    public void PagoPaCodes_BuildTheIuvTheNoticeCodeAndTheQrPayload()
    {
        var notice = new PagoPaPaymentNotice("Mario", 122.5m, "EUR", Start, "Invoice", PagoPaCodes.BuildIuv(1), PagoPaCodes.BuildNoticeCode(PagoPaCodes.BuildIuv(1)), "01234567890");

        Assert.Equal("0000000000101", PagoPaCodes.BuildIuv(1));
        Assert.Equal("0000000009292", PagoPaCodes.BuildIuv(92));
        Assert.Equal("0000000009300", PagoPaCodes.BuildIuv(93));
        Assert.Equal("9999999999918", PagoPaCodes.BuildIuv(PagoPaIuvCounter.MaxSequence));
        Assert.Equal("302000000000010191", PagoPaCodes.BuildNoticeCode("0000000000101"));
        Assert.Equal(18, notice.NoticeCode.Length);
        Assert.Equal(12250L, PagoPaCodes.AmountInCents(122.5m));
        Assert.Equal(1L, PagoPaCodes.AmountInCents(0.005m));
        Assert.Equal($"PAGOPA|002|{notice.NoticeCode}|01234567890|12250", PagoPaCodes.QrPayload(notice));
        _ = Assert.Throws<ArgumentNullException>(() => PagoPaCodes.QrPayload(null!));
        _ = Assert.Throws<ArgumentException>(() => PagoPaCodes.BuildNoticeCode(" "));
    }

    [Fact]
    public void Patterns_RecogniseTheFormsOfTheForecastModule()
    {
        Assert.True(PagoPaPatterns.IsElevenDigits("01234567890"));
        Assert.False(PagoPaPatterns.IsElevenDigits("0123456789"));
        Assert.False(PagoPaPatterns.IsElevenDigits("0123456789A"));
        Assert.False(PagoPaPatterns.IsElevenDigits("01234567890\n"));
        Assert.False(PagoPaPatterns.IsElevenDigits(null!));
        Assert.True(PagoPaPatterns.IsAlphanumeric("RSSMRA80A01H501U"));
        Assert.False(PagoPaPatterns.IsAlphanumeric("RSS-MRA"));
        Assert.True(PagoPaPatterns.IsAlphanumeric(null!));
        Assert.True(ForecastPatterns.IsScenarioCode("STRESS_1"));
        Assert.False(ForecastPatterns.IsScenarioCode("stress"));
        Assert.False(ForecastPatterns.IsScenarioCode("A B"));
        Assert.False(ForecastPatterns.IsScenarioCode(null!));
    }

    [Fact]
    public void LiquidityScenario_ComesFromTheBaselineOrAStoredScenario()
    {
        var stored = new ForecastScenario("STRESS", "Stress");
        stored.SetAssumptions(10, 5, 2m);

        Assert.Equal(new LiquidityScenario("BASELINE", "Baseline", 0, 0, 1m), LiquidityScenario.Baseline());
        Assert.Equal(new LiquidityScenario("OTHER", "Baseline", 0, 0, 1m), LiquidityScenario.Baseline("OTHER"));
        Assert.Equal(new LiquidityScenario("STRESS", "Stress", 10, 5, 2m), LiquidityScenario.Of(stored));
        _ = Assert.Throws<ArgumentNullException>(() => LiquidityScenario.Of(null!));
    }

    [Fact]
    public void LiquidityProjector_AppliesTheScenario_AndTracksTheLowestBalanceAndTheMinimum()
    {
        var end = Start.AddDays(30);
        LiquidityFlow[] flows =
        [
            new(Start, ForecastFlowTypes.Inflow, "receivable", "A", 100m),
            new(Start.AddDays(2), ForecastFlowTypes.Outflow, "payable", "P", 300m),
            new(Start.AddDays(25), ForecastFlowTypes.Inflow, "receivable", "B", 50m),
            new(Start.AddDays(10), ForecastFlowTypes.Outflow, "recurring", "R", 20m),
        ];

        var baseline = LiquidityProjector.Project(LiquidityScenario.Baseline(), flows, 200m, Start, end, 150m);
        var stress = LiquidityProjector.Project(new LiquidityScenario("S", "Stress", 10, 5, 1.5m), flows, 200m, Start, end, null);
        var low = LiquidityProjector.Project(LiquidityScenario.Baseline(), flows, 100m, Start, end, 500m);
        var beyond = LiquidityProjector.Project(new LiquidityScenario("L", "Late", 10, 0, 1m), flows, 0m, Start, end, null);

        Assert.Equal((150m, 320m, 30m), (baseline.TotalInflows, baseline.TotalOutflows, baseline.ClosingBalance));
        Assert.Equal((Start.AddDays(10), -20m), (baseline.LowestBalance.Date, baseline.LowestBalance.Balance));
        Assert.Equal(new DateOnly?(Start.AddDays(2)), baseline.FirstDayBelowMinimum);
        Assert.Equal([Start, Start.AddDays(2), Start.AddDays(10), Start.AddDays(25)], [.. baseline.Days.Select(d => d.Date)]);
        Assert.Equal([300m, 0m, -20m, 30m], [.. baseline.Days.Select(d => d.Balance)]);
        Assert.Equal([100m, 0m, 0m, 50m], [.. baseline.Days.Select(d => d.Inflows)]);
        Assert.Equal([0m, 300m, 20m, 0m], [.. baseline.Days.Select(d => d.Outflows)]);
        Assert.Equal((150m, -300m, -20m), (baseline.NetBySource["receivable"], baseline.NetBySource["payable"], baseline.NetBySource["recurring"]));

        Assert.Equal((150m, 320m, 30m), (stress.TotalInflows, stress.TotalOutflows, stress.ClosingBalance));
        Assert.Equal((Start.AddDays(5), -120m), (stress.LowestBalance.Date, stress.LowestBalance.Balance));
        Assert.Null(stress.FirstDayBelowMinimum);
        Assert.Equal([Start, Start.AddDays(5), Start.AddDays(10)], [.. stress.Days.Select(d => d.Date)]);
        Assert.Equal(new DateOnly?(Start), low.FirstDayBelowMinimum);
        Assert.Equal(100m, beyond.TotalInflows);
        _ = Assert.Throws<ArgumentNullException>(() => LiquidityProjector.Project(null!, flows, 0m, Start, end, null));
        _ = Assert.Throws<ArgumentNullException>(() => LiquidityProjector.Project(LiquidityScenario.Baseline(), null!, 0m, Start, end, null));
    }

    [Fact]
    public void CashForecastEvaluator_FindsTheDeficitAndItsDate()
    {
        var forecast = new CashForecast(Guid.NewGuid(), "F-1", Start, 90, 1000m, 500m);
        CashForecastLine[] lines =
        [
            Line(forecast, 3, ForecastFlowTypes.Outflow, 400m, 1m),
            Line(forecast, 3, ForecastFlowTypes.Inflow, 100m, 0.5m),
            Line(forecast, 9, ForecastFlowTypes.Outflow, 300m, 1m),
            Line(forecast, 12, ForecastFlowTypes.Inflow, 1000m, 1m),
        ];

        CashForecastEvaluator.Evaluate(forecast, lines);

        Assert.Equal((1050m, 700m, 1350m, false, null), (forecast.ProjectedInflows, forecast.ProjectedOutflows, forecast.ClosingCashBalance, forecast.DeficitDetected, forecast.DeficitDate));

        var deficit = new CashForecast(Guid.NewGuid(), "F-2", Start, 90, 1000m, 1400m);
        CashForecastEvaluator.Evaluate(deficit, lines);

        Assert.Equal((true, new DateOnly?(Start.AddDays(3)), 1350m), (deficit.DeficitDetected, deficit.DeficitDate, deficit.ClosingCashBalance));

        var empty = new CashForecast(Guid.NewGuid(), "F-3", Start, 90, 100m, 500m);
        CashForecastEvaluator.Evaluate(empty, []);

        Assert.Equal((true, null, 100m), (empty.DeficitDetected, empty.DeficitDate, empty.ClosingCashBalance));

        var finalDeficit = new CashForecast(Guid.NewGuid(), "F-4", Start, 90, 1000m, 1200m);
        CashForecastEvaluator.Evaluate(finalDeficit, [Line(finalDeficit, 1, ForecastFlowTypes.Inflow, 500m, 1m)]);

        Assert.Equal((false, null), (finalDeficit.DeficitDetected, finalDeficit.DeficitDate));
        _ = Assert.Throws<ArgumentNullException>(() => CashForecastEvaluator.Evaluate(null!, lines));
        _ = Assert.Throws<ArgumentNullException>(() => CashForecastEvaluator.Evaluate(forecast, null!));
    }

    [Fact]
    public void OpenItemFilters_TellIssuedCollectableAndCreditNoteDocuments()
    {
        var standard = Invoice(InvoiceTypes.Standard, issue: true);
        var draft = Invoice(InvoiceTypes.Standard, issue: false);
        var proforma = Invoice(InvoiceTypes.Proforma, issue: false);
        var creditNote = Invoice(InvoiceTypes.CreditNote, issue: true);
        var supplierCredit = new PassiveInvoice(Guid.NewGuid(), "P-1", Start);
        supplierCredit.SetKind(PassiveInvoiceStatuses.CreditNoteDocumentType, "EUR");

        Assert.Equal([true, false, false, true], [OpenItemFilters.IsIssued(standard), OpenItemFilters.IsIssued(draft), OpenItemFilters.IsIssued(proforma), OpenItemFilters.IsIssued(creditNote)]);
        Assert.Equal([true, false, false, false], [OpenItemFilters.IsCollectable(standard), OpenItemFilters.IsCollectable(draft), OpenItemFilters.IsCollectable(proforma), OpenItemFilters.IsCollectable(creditNote)]);
        Assert.True(OpenItemFilters.IsCreditNote(supplierCredit));
        Assert.False(OpenItemFilters.IsCreditNote(new PassiveInvoice(Guid.NewGuid(), "P-2", Start)));
        _ = Assert.Throws<ArgumentNullException>(() => OpenItemFilters.IsIssued(null!));
        _ = Assert.Throws<ArgumentNullException>(() => OpenItemFilters.IsCollectable(null!));
        _ = Assert.Throws<ArgumentNullException>(() => OpenItemFilters.IsCreditNote(null!));
    }

    [Fact]
    public void TreasuryRules_CheckDecimalsAndIntegerRanges()
    {
        var failures = new List<ValidationFailure>();

        TreasuryRules.MaxDecimals(failures, "factor", new Optional<decimal?>(1.2345m), 4);
        TreasuryRules.MaxDecimals(failures, "factor", new Optional<decimal?>(1.23456m), 4);
        TreasuryRules.MaxDecimals(failures, "factor", default, 4);
        TreasuryRules.IntegerBetween(failures, "days", new Optional<int?>(5), FatturaFacile.Application.RecurringContracts.Common.Presence.Optional, -10, 10);
        TreasuryRules.IntegerBetween(failures, "days", new Optional<int?>(11), FatturaFacile.Application.RecurringContracts.Common.Presence.Optional, -10, 10);
        TreasuryRules.IntegerBetween(failures, "days", new Optional<int?>(-11), FatturaFacile.Application.RecurringContracts.Common.Presence.Optional, -10, 10);
        TreasuryRules.IntegerBetween(failures, "days", default, FatturaFacile.Application.RecurringContracts.Common.Presence.Required, -10, 10);

        Assert.Equal(["factor", "days", "days", "days"], [.. failures.Select(f => f.PropertyName)]);
        _ = Assert.Throws<ArgumentNullException>(() => TreasuryRules.MaxDecimals(null!, "x", default, 2));
        _ = Assert.Throws<ArgumentNullException>(() => TreasuryRules.IntegerBetween(null!, "x", default, FatturaFacile.Application.RecurringContracts.Common.Presence.Optional, 0, 1));
    }

    [Fact]
    public void TreasuryErrors_OfTheForecastModuleCarryTheirCodes()
    {
        Assert.Equal(TreasuryErrors.PagoPaNoticeNotFoundCode, TreasuryErrors.PagoPaNoticeNotFound().Code);
        Assert.Equal(TreasuryErrors.RecurringItemNotFoundCode, TreasuryErrors.RecurringItemNotFound().Code);
        Assert.Equal(TreasuryErrors.CashForecastNotFoundCode, TreasuryErrors.CashForecastNotFound().Code);
        Assert.Equal((TreasuryErrors.PagoPaNoticeNotCancellableCode, "status"), (TreasuryErrors.PagoPaNoticeNotCancellable().Code, TreasuryErrors.PagoPaNoticeNotCancellable().Field));
        Assert.Equal((TreasuryErrors.PagoPaNoticeNotPayableCode, "status"), (TreasuryErrors.PagoPaNoticeNotPayable().Code, TreasuryErrors.PagoPaNoticeNotPayable().Field));
        Assert.Equal(TreasuryErrors.PagoPaIuvConflictCode, TreasuryErrors.PagoPaIuvConflict().Code);
    }

    [Fact]
    public void Presenters_ShowTheEntities_AndRejectNull()
    {
        var notice = new PagoPaPaymentNotice("Mario", 10m, "EUR", Start, "Invoice", "0000000000101", "302000000000010191", "01234567890");
        var scenario = new ForecastScenario("S", "Scenario");
        var item = new RecurringCashItem("Rent", null, ForecastFlowTypes.Outflow, 5m, "EUR", RecurringFrequencies.Monthly, Start, null);
        var forecast = new CashForecast(scenario.Id, "F-1", Start, 30, 10m, 5m);
        var line = new CashForecastLine(forecast.Id, Start, CashForecastLine.ReceivablesCategory, ForecastFlowTypes.Inflow, 1m, 5m, "EUR", null, null);

        Assert.Equal(("0000000000101", 10m), (PagoPaNoticePresenter.Present(notice).Iuv, PagoPaNoticePresenter.Present(notice).Amount));
        Assert.Equal(("S", 1m), (ForecastPresenter.Present(scenario).Code, ForecastPresenter.Present(scenario).SalesGrowthFactor));
        Assert.Equal(("Rent", "other"), (ForecastPresenter.Present(item).Name, ForecastPresenter.Present(item).Category));
        Assert.Equal(("F-1", 10m), (CashForecastPresenter.Present(forecast).ForecastNumber, CashForecastPresenter.Present(forecast).ClosingCashBalance));
        Assert.Single(CashForecastPresenter.Present(forecast, [line]).Lines);
        Assert.Equal(forecast.Id, CashForecastPresenter.PresentDeficit(forecast).ForecastId);
        _ = Assert.Throws<ArgumentNullException>(() => PagoPaNoticePresenter.Present(null!));
        _ = Assert.Throws<ArgumentNullException>(() => ForecastPresenter.Present((ForecastScenario)null!));
        _ = Assert.Throws<ArgumentNullException>(() => ForecastPresenter.Present((RecurringCashItem)null!));
        _ = Assert.Throws<ArgumentNullException>(() => CashForecastPresenter.Present((CashForecast)null!));
        _ = Assert.Throws<ArgumentNullException>(() => CashForecastPresenter.Present(null!, []));
        _ = Assert.Throws<ArgumentNullException>(() => CashForecastPresenter.Present(forecast, null!));
        _ = Assert.Throws<ArgumentNullException>(() => CashForecastPresenter.Present((CashForecastLine)null!));
        _ = Assert.Throws<ArgumentNullException>(() => CashForecastPresenter.PresentDeficit(null!));
    }

    [Fact]
    public async Task Readers_RefuseBlankCurrencies_AndNullForecasts()
    {
        var reader = new LiquidityFlowReader(null!, null!, null!, null!, null!);
        var builder = new CashForecastLineBuilder(null!, null!, null!, null!);
        var forecast = new CashForecast(Guid.NewGuid(), "F-1", Start, 30, 0m, 5m);

        _ = await Assert.ThrowsAsync<ArgumentException>(() => reader.OpeningCashAsync(" ", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentException>(() => reader.FlowsAsync(string.Empty, Start, Start, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => builder.BuildAsync(null!, "EUR", Start, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentException>(() => builder.BuildAsync(forecast, " ", Start, CancellationToken.None));
    }

    [Fact]
    public async Task Handlers_RejectANullRequest()
    {
        Func<Task>[] calls =
        [
            async () => _ = await new ListPagoPaNoticesQueryHandler(null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new GetPagoPaNoticeQueryHandler(null!).Handle(null!, CancellationToken.None),
            async () => _ = await new GetPagoPaQrPayloadQueryHandler(null!).Handle(null!, CancellationToken.None),
            async () => _ = await new CreatePagoPaNoticeCommandHandler(null!, null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new CancelPagoPaNoticeCommandHandler(null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new MarkPagoPaNoticePaidCommandHandler(null!, null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new ListForecastScenariosQueryHandler(null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new CreateForecastScenarioCommandHandler(null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new ListRecurringCashItemsQueryHandler(null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new CreateRecurringCashItemCommandHandler(null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new DeleteRecurringCashItemCommandHandler(null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new GetLiquidityForecastQueryHandler(null!, null!, null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new GetTreasuryKpisQueryHandler(null!, null!, null!, null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new ListCashForecastsQueryHandler(null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new GetCashForecastQueryHandler(null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new EvaluateCashForecastDeficitsCommandHandler(null!, null!, null!).Handle(null!, CancellationToken.None),
            async () => _ = await new GenerateCashForecastCommandHandler(null!, null!, null!, null!, null!, null!, null!, null!).Handle(null!, CancellationToken.None),
        ];

        foreach (var call in calls)
        {
            _ = await Assert.ThrowsAsync<ArgumentNullException>(call);
        }

    }

    private static CashForecastLine Line(CashForecast forecast, int dayOffset, string flow, decimal amount, decimal weight) =>
        new(forecast.Id, Start.AddDays(dayOffset), CashForecastLine.ReceivablesCategory, flow, weight, amount, "EUR", null, null);

    private static Invoice Invoice(string type, bool issue)
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-" + Guid.NewGuid().ToString("N")[..6], type, Start, "EUR");
        invoice.SetTotals(100m, 0m, 100m, 0m, 100m);
        if (issue)
        {
            invoice.Issue(DateTime.UtcNow, by: null);
        }

        return invoice;
    }
}
