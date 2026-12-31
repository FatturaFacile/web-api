// <copyright file="VendorRatingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierMaster;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SupplierMaster;

/// <summary>The vendor rating, its readers and its handlers.</summary>
public sealed class VendorRatingTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    /// <summary>A supplier without data is not rated; with a late, short and overpriced delivery it is.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Rating_WeighsTheComponentsWithData()
    {
        var supplier = _harness.AddSupplier(configure: s => s.SetIdentity(s.SupplierCode, s.CompanyName, "CHE-116.281.710", null));
        _harness.Repository<SupplierRatingSettings>().Items.Add(new SupplierRatingSettings { BlockOnCertifications = false, WeightCompliance = 0 });
        var unrated = await _harness.Send(new GetSupplierRatingQuery(supplier.Id));
        AddDelivery(supplier.Id);
        AddMatch(supplier.Id);

        var rated = await _harness.Send(new GetSupplierRatingQuery(supplier.Id));
        var forced = await _harness.Send(new RecalculateRatingCommand(supplier.Id));
        var history = await _harness.Send(new GetRatingHistoryQuery(supplier.Id));

        Assert.False(unrated.Rated);
        Assert.True(rated.Rated);
        Assert.Equal(0m, forced.Components.Otif);
        Assert.Equal(80m, forced.Components.Quality);
        Assert.Equal(50m, forced.Components.Price);
        Assert.Equal(1, forced.Sample.ReceiptLines);
        Assert.Equal(1, forced.Sample.InvoiceMatchLines);
        Assert.Equal(forced.Score, supplier.RatingScore);
        Assert.Equal(forced.Tier, supplier.Rating);
        Assert.Equal(2, history.Count);
    }

    /// <summary>Non-conformity reports cost quality points, and count as quality data on their own.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reports_CostQualityPoints()
    {
        var reports = new Mock<ISupplierNcrSource>();
        _ = reports.Setup(r => r.CountAsync(It.IsAny<Guid>(), It.IsAny<ProcurementPeriod>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new NcrCounts(1, 1, 0));
        var reader = new VendorNcrReader(reports.Object, _harness.Service<ProcurementSettingsService>());

        var (total, penalty) = await reader.ReadAsync(Guid.NewGuid(), _harness.Today.AddMonths(-1), _harness.Today, CancellationToken.None);

        Assert.Equal(2, total);
        Assert.True(penalty > 0m);
    }

    /// <summary>Recalculating every supplier needs a compliance role and counts the rated ones.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RecalculateAll_CountsTheRatedSuppliers()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.AddSupplier("SUP-2", "Other", s => s.SetIdentity(s.SupplierCode, s.CompanyName, "IT00743110157", null));
        AddDelivery(supplier.Id);
        _harness.Repository<TenantMembership>().Items.Add(new TenantMembership(_harness.Tenant, _harness.ActingUser, TenantRoles.Admin));

        var rated = await _harness.Send(new RecalculateAllRatingsCommand());

        Assert.Equal(2, rated);
    }

    /// <inheritdoc/>
    public void Dispose() => _harness.Dispose();

    private void AddDelivery(Guid supplierId)
    {
        var order = _harness.AddOrder(supplierId, "PO-1", "2026-10-01", "2026-10-10");
        var orderLine = _harness.AddOrderLine(order, quantity: 10m, configure: l => l.SetExpectedDelivery(new DateOnly(2026, 10, 10)));
        var receipt = new PurchaseReceipt(order.Id, "RCV-1", new DateOnly(2026, 11, 1), _harness.ActingUser);
        receipt.AssignTenant(_harness.Tenant);
        _harness.Repository<PurchaseReceipt>().Items.Add(receipt);
        var line = new PurchaseReceiptLine(receipt.Id, orderLine.Id, 5m, 4m, 1m);
        line.AssignTenant(_harness.Tenant);
        _harness.Repository<PurchaseReceiptLine>().Items.Add(line);
    }

    private void AddMatch(Guid supplierId)
    {
        var run = new InvoiceMatchingRun(Guid.NewGuid(), InvoiceMatchTypes.ThreeWay, InvoiceMatchStatuses.Matched, _harness.Now.AddDays(-1));
        run.Describe(null, supplierId, MatchTriggers.Manual, ("none", null), null);
        _harness.Repository<InvoiceMatchingRun>().Items.Add(run);
        var line = new InvoiceMatchLine(run.Id, 1, InvoiceMatchLineStatuses.PriceVariance);
        line.Record(new InvoiceMatchLineFigures(true, 10m, 10m, 0m, 10m, 10m, 11m, 0m, 1m, 10m, 10m, 0m, 0m, 0m), null, null);
        _harness.Repository<InvoiceMatchLine>().Items.Add(line);
    }
}
