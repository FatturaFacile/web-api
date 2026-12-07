// <copyright file="VatSettlementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class VatSettlementTests
{
    [Fact]
    public void Constructor_NormalizesTheCodesAndBuildsTheLabel()
    {
        var fiscalPeriod = Guid.NewGuid();

        var settlement = new VatSettlement("monthly", 2026, 3, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), "it", "eur", fiscalPeriod);

        Assert.Equal(("IT", "EUR", "2026-03", VatSettlementStatuses.Calculated, fiscalPeriod), (settlement.Country, settlement.Currency, settlement.SettlementPeriod, settlement.Status, settlement.FiscalPeriodId));
        Assert.Equal((VatPeriodicities.RegimeEffective, "[]", "[]", "[]"), (settlement.Regime, settlement.RateBreakdownJson, settlement.WarningsJson, settlement.EstvBoxesJson));
    }

    [Theory]
    [InlineData("monthly", 3, "2026-03")]
    [InlineData("quarterly", 2, "2026-Q2")]
    [InlineData("semiannual", 1, "2026-H1")]
    public void Label_FollowsThePeriodType(string type, int period, string expected) =>
        Assert.Equal(expected, VatSettlement.Label(type, 2026, period));

    [Fact]
    public void Constructor_RefusesAnUnknownPeriodType() =>
        Assert.Throws<ArgumentException>(() => new VatSettlement("weekly", 2026, 1, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 7), "IT", "EUR", null));

    [Fact]
    public void Constructor_RefusesAPeriodThatEndsBeforeItStarts() =>
        Assert.Throws<ArgumentException>(() => new VatSettlement("monthly", 2026, 1, new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 31), "IT", "EUR", null));

    [Fact]
    public void ApplyCalculation_StoresEveryFigure()
    {
        var settlement = New();
        var previous = Guid.NewGuid();
        var by = Guid.NewGuid();

        settlement.ApplyCalculation(Figures(previous), by);

        Assert.Equal((220m, 110m, 10m, 100m, 5m), (settlement.OutputVatAmount, settlement.InputVatAmount, settlement.PriorCreditUsed, settlement.NetVatPayable, settlement.NetVatCredit));
        Assert.Equal((1000m, 900m, 1220m, 100m, 500m), (settlement.Turnover, settlement.TaxableTurnover, settlement.GrossTurnover, settlement.ExemptTurnover, settlement.PassiveOperations));
        Assert.Equal((7m, 1m, 108m, true), (settlement.PreviousDebit, settlement.InterestAmount, settlement.PayableAmount, settlement.BelowMinimumPayment));
        Assert.Equal((2m, 0.5m, 3m, 4m), (settlement.AcquisitionTaxBase, settlement.AcquisitionTaxAmount, settlement.GrossInputVatForfeited, settlement.FlatRateAdjustmentAmount));
        Assert.Equal(("net_tax_rate", "[1]", "[2]", "[3]", "note", previous, by), (settlement.Regime, settlement.RateBreakdownJson, settlement.WarningsJson, settlement.EstvBoxesJson, settlement.Details, settlement.PreviousSettlementId, settlement.CalculatedBy));
    }

    [Fact]
    public void ApplyCalculation_RefusesAPostedSettlement()
    {
        var settlement = New();
        settlement.MarkPosted(Guid.NewGuid(), DateTime.UtcNow, null);

        _ = Assert.Throws<InvalidOperationException>(() => settlement.ApplyCalculation(Figures(null), null));
    }

    [Fact]
    public void ApplyCalculation_RefusesMissingFigures() =>
        Assert.Throws<ArgumentNullException>(() => New().ApplyCalculation(null!, null));

    [Fact]
    public void MarkPosted_KeepsTheEntryAndTheMoment()
    {
        var settlement = New();
        var journal = Guid.NewGuid();
        var by = Guid.NewGuid();
        var at = new DateTime(2026, 4, 1, 8, 0, 0, DateTimeKind.Utc);

        settlement.MarkPosted(journal, at, by);

        Assert.Equal((VatSettlementStatuses.Posted, journal, at, by), (settlement.Status, settlement.SettlementJournalId, settlement.PostedAt, settlement.PostedBy));
    }

    [Fact]
    public void MarkPosted_RefusesASettlementThatIsPostedAlready()
    {
        var settlement = New();
        settlement.MarkPosted(Guid.NewGuid(), DateTime.UtcNow, null);

        _ = Assert.Throws<InvalidOperationException>(() => settlement.MarkPosted(Guid.NewGuid(), DateTime.UtcNow, null));
    }

    [Fact]
    public void MarkPaid_KeepsThePaymentAndItsEntry()
    {
        var settlement = New();
        settlement.MarkPosted(Guid.NewGuid(), DateTime.UtcNow, null);
        var journal = Guid.NewGuid();
        var by = Guid.NewGuid();
        var at = new DateTime(2026, 4, 16, 8, 0, 0, DateTimeKind.Utc);

        settlement.MarkPaid(new DateOnly(2026, 4, 16), at, by, journal);

        Assert.Equal((VatSettlementStatuses.Paid, new DateOnly(2026, 4, 16), at, by, journal), (settlement.Status, settlement.PaymentDate, settlement.PaidAt, settlement.PaidBy, settlement.PaymentJournalId));
    }

    [Fact]
    public void MarkPaid_RefusesASettlementThatIsNotPosted() =>
        Assert.Throws<InvalidOperationException>(() => New().MarkPaid(new DateOnly(2026, 4, 16), DateTime.UtcNow, null, null));

    [Fact]
    public void ApplyCalculation_KeepsTheLegacyDebitAndCreditTotalsRounded()
    {
        var settlement = New();

        settlement.ApplyCalculation(new VatSettlementFigures { OutputVat = 220.12345m, InputVat = 110.005m }, null);

        Assert.Equal((220.12m, 110.01m, false), (settlement.TotalDebitVat, settlement.TotalCreditVat, settlement.IsPaid));
    }

    [Fact]
    public void MarkPaid_SetsTheLegacyPaidFlag()
    {
        var settlement = New();
        settlement.MarkPosted(Guid.NewGuid(), DateTime.UtcNow, null);

        settlement.MarkPaid(new DateOnly(2026, 4, 16), DateTime.UtcNow, null, null);

        Assert.True(settlement.IsPaid);
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var settlement = New();
        var tenant = Guid.NewGuid();

        settlement.AssignTenant(tenant);

        Assert.Equal(tenant, settlement.TenantId);
    }

    private static VatSettlement New() => new("monthly", 2026, 3, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), "IT", "EUR", null);

    private static VatSettlementFigures Figures(Guid? previous) => new()
    {
        OutputVat = 220m,
        InputVat = 110m,
        PriorCreditUsed = 10m,
        NetVatPayable = 100m,
        NetVatCredit = 5m,
        Turnover = 1000m,
        TaxableTurnover = 900m,
        GrossTurnover = 1220m,
        ExemptTurnover = 100m,
        PassiveOperations = 500m,
        PreviousDebit = 7m,
        InterestAmount = 1m,
        PayableAmount = 108m,
        BelowMinimumPayment = true,
        AcquisitionTaxBase = 2m,
        AcquisitionTaxAmount = 0.5m,
        GrossInputVatForfeited = 3m,
        FlatRateAdjustmentAmount = 4m,
        Regime = "net_tax_rate",
        RateBreakdownJson = "[1]",
        WarningsJson = "[2]",
        EstvBoxesJson = "[3]",
        Details = "note",
        PreviousSettlementId = previous,
    };
}
