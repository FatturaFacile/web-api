// <copyright file="SupplierRatingCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierRatingCalculatorTests : IDisposable
{
    private static readonly ProcurementPeriod Year = new(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

    private readonly ProcurementHarness _harness = new();
    private readonly Mock<ISupplierNcrSource> _ncr = new();
    private readonly Mock<ISupplierInvoiceMatchSource> _invoices = new();

    public SupplierRatingCalculatorTests()
    {
        _ = _ncr.Setup(n => n.CountAsync(It.IsAny<Guid>(), It.IsAny<ProcurementPeriod>(), It.IsAny<CancellationToken>())).ReturnsAsync(NcrCounts.None);
        _ = _invoices.Setup(i => i.SummarizeAsync(It.IsAny<Guid>(), It.IsAny<ProcurementPeriod>(), It.IsAny<CancellationToken>())).ReturnsAsync(InvoiceMatchSummary.None);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Weights_AreThirtyFiveThirtyFifteenTenAndTen() =>
        Assert.Equal(new SrmWeightsDto(35, 30, 15, 10, 10), SupplierRatingCalculator.Weights);

    [Fact]
    public void Composite_HasNoScoreWithoutAnyComponent() =>
        Assert.Null(SupplierRatingCalculator.Composite(new SrmComponents(null, null, null, null, null)));

    [Fact]
    public void Composite_LeavesOutTheComponentsWithoutDataTogetherWithTheirWeight()
    {
        var score = SupplierRatingCalculator.Composite(new SrmComponents(100m, 50m, null, null, null));

        Assert.Equal(76.92m, score);
    }

    [Fact]
    public void Composite_UsesEveryWeightWhenAllComponentsHaveData()
    {
        var score = SupplierRatingCalculator.Composite(new SrmComponents(100m, 80m, 60m, 40m, 20m));

        Assert.Equal(74m, score);
    }

    [Fact]
    public void Composite_RejectsMissingComponents() =>
        Assert.Throws<ArgumentNullException>(() => SupplierRatingCalculator.Composite(null!));

    [Fact]
    public async Task RateAsync_HasNoScoreWithoutAnyData()
    {
        var supplier = _harness.AddSupplier();

        var rating = await Calculator().RateAsync(supplier, Year, CancellationToken.None);

        Assert.Equal(supplier.Id, rating.SupplierId);
        Assert.Equal(supplier.CompanyName, rating.SupplierName);
        Assert.Equal(supplier.QualificationStatus, rating.QualificationStatus);
        Assert.Equal(new SrmPeriodDto("2026-01-01", "2026-12-31"), rating.Period);
        Assert.Equal(new SrmComponentsDto(null, null, null, null, null), rating.Components);
        Assert.Same(SupplierRatingCalculator.Weights, rating.Weights);
        Assert.Null(rating.Score);
        Assert.Null(rating.Tier);
        Assert.Equal(new SrmSampleDto(0, 0, 0m, 0, 0, 0, 0, 0), rating.Sample);
    }

    [Fact]
    public async Task RateAsync_CombinesDeliveryQualityInvoiceAccuracyAndRfqResponsiveness()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-01-20", 10m);
        _ = _ncr.Setup(n => n.CountAsync(supplier.Id, Year, It.IsAny<CancellationToken>())).ReturnsAsync(new NcrCounts(1, 1, 0));
        _ = _invoices.Setup(i => i.SummarizeAsync(supplier.Id, Year, It.IsAny<CancellationToken>())).ReturnsAsync(new InvoiceMatchSummary(4, 1));
        AddInvitation(supplier.Id, "2026-03-01", submitted: true);
        AddInvitation(supplier.Id, "2026-03-02", declined: true);
        AddInvitation(supplier.Id, "2026-03-03", responded: true);
        AddInvitation(supplier.Id, "2026-03-04");
        AddInvitation(supplier.Id, "2025-12-31", submitted: true);
        AddInvitation(supplier.Id, "2027-01-01", submitted: true);
        AddInvitation(Guid.NewGuid(), "2026-03-05", submitted: true);

        var rating = await Calculator().RateAsync(supplier, Year, CancellationToken.None);

        Assert.Equal(new SrmComponentsDto("100.00", "93.00", null, "75.00", "50.00"), rating.Components);
        Assert.Equal("88.71", rating.Score);
        Assert.Equal("B", rating.Tier);
        Assert.Equal(new SrmSampleDto(1, 2, 7m, 0, 4, 1, 4, 2), rating.Sample);
    }

    [Fact]
    public async Task RateAsync_NeverLetsThePenaltyTakeTheQualityBelowZero()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-01-20", 10m);
        _ = _ncr.Setup(n => n.CountAsync(supplier.Id, Year, It.IsAny<CancellationToken>())).ReturnsAsync(new NcrCounts(0, 0, 10));

        var rating = await Calculator().RateAsync(supplier, Year, CancellationToken.None);

        Assert.Equal("0.00", rating.Components.QualityAcceptanceRate);
        Assert.Equal(150m, rating.Sample.NcrPenalty);
        Assert.Equal(10, rating.Sample.NcrCount);
    }

    [Fact]
    public async Task RateAsync_StartsFromAHundredWhenThereAreReportsButNoReceipts()
    {
        var supplier = _harness.AddSupplier();
        _ = _ncr.Setup(n => n.CountAsync(supplier.Id, Year, It.IsAny<CancellationToken>())).ReturnsAsync(new NcrCounts(1, 0, 0));

        var rating = await Calculator().RateAsync(supplier, Year, CancellationToken.None);

        Assert.Equal("98.00", rating.Components.QualityAcceptanceRate);
        Assert.Null(rating.Components.OnTimeDeliveryRate);
        Assert.Equal("98.00", rating.Score);
        Assert.Equal("A", rating.Tier);
    }

    [Fact]
    public async Task RateAsync_UsesThePenaltiesOfTheTenantSettings()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-01-20", 10m);
        _ = _ncr.Setup(n => n.CountAsync(supplier.Id, Year, It.IsAny<CancellationToken>())).ReturnsAsync(new NcrCounts(1, 0, 0));
        _ = await _harness.Send(new UpdateProcurementSettingsCommand(new ProcurementSettingsInput { NcrPenaltyMinor = new Optional<int?>(10) }));

        var rating = await Calculator().RateAsync(supplier, Year, CancellationToken.None);

        Assert.Equal("90.00", rating.Components.QualityAcceptanceRate);
        Assert.Equal(10m, rating.Sample.NcrPenalty);
    }

    [Fact]
    public async Task RateAsync_RatesAllInvoicesMatchedAsPerfect()
    {
        var supplier = _harness.AddSupplier();
        _ = _invoices.Setup(i => i.SummarizeAsync(supplier.Id, Year, It.IsAny<CancellationToken>())).ReturnsAsync(new InvoiceMatchSummary(3, 0));

        var rating = await Calculator().RateAsync(supplier, Year, CancellationToken.None);

        Assert.Equal("100.00", rating.Components.InvoiceAccuracyRate);
        Assert.Equal("A", rating.Tier);
    }

    [Fact]
    public async Task RateAsync_RejectsMissingArguments()
    {
        var supplier = _harness.AddSupplier();
        var calculator = Calculator();

        await Assert.ThrowsAsync<ArgumentNullException>(() => calculator.RateAsync(null!, Year, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => calculator.RateAsync(supplier, null!, CancellationToken.None));
    }

    private SupplierRatingCalculator Calculator() => new(
        _harness.Service<SupplierPerformanceCalculator>(),
        _ncr.Object,
        _invoices.Object,
        _harness.Repository<RfqInvitation>(),
        _harness.Service<ProcurementSettingsService>());

    private void AddInvitation(Guid supplierId, string invitedOn, bool submitted = false, bool declined = false, bool responded = false)
    {
        var at = DateTime.SpecifyKind(DateTime.ParseExact(invitedOn, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), DateTimeKind.Utc);
        var invitation = new RfqInvitation(Guid.NewGuid(), supplierId);
        invitation.Send("hash", at.AddDays(7), at);
        if (submitted)
        {
            invitation.MarkBidSubmitted(at);
        }

        if (declined)
        {
            invitation.Decline("no capacity", at);
        }

        if (responded)
        {
            invitation.MarkResponded(at);
        }

        _harness.Repository<RfqInvitation>().Items.Add(invitation);
    }
}
