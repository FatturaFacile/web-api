// <copyright file="ReceivablesCoreExposureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Core;

public sealed class ReceivablesCoreExposureTests
{
    private static readonly DateOnly Day = SalesFixtures.Today;
    private readonly ReceivablesCoreScenario _scenario = new();

    private ReceivablesHarness Harness => _scenario.Harness;

    [Fact]
    public async Task Exposure_AddsInvoicesDeliveryNotesAndOrdersAndSubtractsFreePayments()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(-10));
        AddNote(issued: true, quantity: 2m, unitPrice: 50m);
        AddNote(issued: false, quantity: 1m, unitPrice: 1000m);
        _ = _scenario.AddOrder(SalesOrderStatus.Confirmed, 100m, "SO-1");
        _ = _scenario.AddOrder(SalesOrderStatus.Draft, 900m, "SO-2");
        _ = _scenario.AddFreePayment(22m);

        var figures = await Harness.Exposure.CalculateAsync(_scenario.Customer, Day, excludeOrderId: null, synchronize: true, CancellationToken.None);

        Assert.Equal((122m, 122m, 122m, 22m, 344m), (figures.OpenInvoices, figures.UnbilledDeliveryNotes, figures.ConfirmedOrders, figures.UnreconciledPayments, figures.TotalExposure));
        Assert.Equal((122m, 1, 10), (figures.OverdueAmount, figures.OverdueItems, figures.MaxDaysPastDue));
    }

    [Fact]
    public async Task Exposure_CanExcludeAnOrderAndSkipTheSynchronization()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m);
        var order = _scenario.AddOrder(SalesOrderStatus.Confirmed, 100m);

        var unsynchronized = await Harness.Exposure.CalculateAsync(_scenario.Customer, Day, order.Id, synchronize: false, CancellationToken.None);
        Assert.Equal((0m, 0m, 0m), (unsynchronized.OpenInvoices, unsynchronized.ConfirmedOrders, unsynchronized.TotalExposure));

        var synchronized = await Harness.Exposure.CalculateAsync(_scenario.Customer, Day, order.Id, synchronize: true, CancellationToken.None);
        Assert.Equal((122m, 0m), (synchronized.OpenInvoices, synchronized.ConfirmedOrders));
    }

    [Fact]
    public async Task Exposure_CountsOnlyTheUndeliveredPartOfAnOrderLine()
    {
        var order = _scenario.AddOrder(SalesOrderStatus.Confirmed, 100m);
        _ = _scenario.Sales.AddItem(order, "Half delivered", position: 1, quantity: 2m, unitPrice: 100m, delivered: 1m);
        _ = _scenario.Sales.AddItem(order, "Delivered", position: 2, quantity: 1m, unitPrice: 500m, delivered: 1m);

        var figures = await Harness.Exposure.CalculateAsync(_scenario.Customer, Day, excludeOrderId: null, synchronize: false, CancellationToken.None);

        Assert.Equal(244m, figures.ConfirmedOrders);
    }

    [Fact]
    public async Task Catalog_ReturnsTheLatestActiveLimitInForce()
    {
        _ = _scenario.AddLimit(100m, validFrom: Day.AddDays(-100));
        var current = _scenario.AddLimit(200m, validFrom: Day.AddDays(-10));
        _ = _scenario.AddLimit(300m, validFrom: Day.AddDays(10));
        _ = _scenario.AddLimit(400m, validFrom: Day.AddDays(-5), active: false);
        _ = _scenario.AddLimit(500m, validFrom: Day.AddDays(-50), validTo: Day.AddDays(-20));

        var byCalendar = await Harness.Catalog.EffectiveAsync(_scenario.Customer, date: null, CancellationToken.None);
        var future = await Harness.Catalog.EffectiveAsync(_scenario.Customer, Day.AddDays(20), CancellationToken.None);
        var none = await Harness.Catalog.EffectiveAsync(Guid.NewGuid(), Day, CancellationToken.None);

        Assert.Same(current, byCalendar);
        Assert.Equal(300m, future!.GrantedLimit);
        Assert.Null(none);
    }

    [Fact]
    public async Task Catalog_ListsTheHistoryNewestFirstAndTheActiveOverrides()
    {
        _ = _scenario.AddLimit(100m, validFrom: Day.AddDays(-100));
        _ = _scenario.AddLimit(200m, validFrom: Day.AddDays(-10));
        var open = _scenario.AddOverride("order");
        _ = _scenario.AddOverride("all", SalesFixtures.Now.AddHours(-1));
        _ = _scenario.AddOverride("all", SalesFixtures.Now.AddHours(1));
        _scenario.AddOverride("order").Revoke(SalesFixtures.Now, Guid.NewGuid(), "x");

        var history = await Harness.Catalog.HistoryAsync(_scenario.Customer, CancellationToken.None);
        var overrides = await Harness.Catalog.ActiveOverridesAsync(_scenario.Customer, SalesFixtures.Now, CancellationToken.None);

        Assert.Equal([200m, 100m], history.Select(l => l.GrantedLimit));
        Assert.Equal(2, overrides.Count);
        Assert.Contains(open, overrides);
    }

    [Fact]
    public async Task Profiles_FindCreateAndSave()
    {
        Assert.Null(await Harness.Profiles.FindAsync(_scenario.Customer, CancellationToken.None));

        var created = await Harness.Profiles.GetOrCreateAsync(_scenario.Customer, CancellationToken.None);
        var again = await Harness.Profiles.GetOrCreateAsync(_scenario.Customer, CancellationToken.None);
        var found = await Harness.Profiles.FindAsync(_scenario.Customer, CancellationToken.None);

        Assert.Same(created, again);
        Assert.Same(created, found);
        Assert.Single(Harness.ProfileRepository.Added);
        await Harness.Profiles.SaveAsync(created, CancellationToken.None);
        Harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Harness.Profiles.SaveAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Profiles_GetOrStageCreatesWithoutSavingAndReusesExisting()
    {
        var staged = await Harness.Profiles.GetOrStageAsync(_scenario.Customer, CancellationToken.None);
        var reused = await Harness.Profiles.GetOrStageAsync(_scenario.Customer, CancellationToken.None);

        Assert.Same(staged, reused);
        Assert.Single(Harness.ProfileRepository.Added);
        Harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Figures_SumTheUnsettledInvoicesOfTheCustomer()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m, paid: 22m);
        _ = _scenario.AddInvoice("INV-2", gross: 122m, posted: true);
        _ = _scenario.AddInvoice("INV-3", gross: 122m, paid: 122m);
        _ = _scenario.AddInvoice("CN-1", gross: 50m, type: InvoiceTypes.CreditNote, posted: true);
        _ = _scenario.AddInvoice("PF-1", gross: 70m, type: InvoiceTypes.Proforma);
        _ = _scenario.AddInvoice("OTHER", gross: 999m, contact: Guid.NewGuid());

        var open = await Harness.Figures.OpenReceivablesAsync(_scenario.Customer, CancellationToken.None);

        Assert.Equal(222m, open);
    }

    [Fact]
    public async Task Figures_SumTheNotYetInvoicedPartOfTheCommittedOrders()
    {
        var shipped = _scenario.AddOrder(SalesOrderStatus.Shipped, 100m, "SO-1");
        _ = _scenario.Sales.AddItem(shipped, "Part invoiced", position: 1, quantity: 2m, unitPrice: 100m, invoiced: 1m);
        _ = _scenario.AddOrder(SalesOrderStatus.Draft, 900m, "SO-2");
        var billed = _scenario.AddOrder(SalesOrderStatus.Confirmed, 700m, "SO-3");
        billed.RecordPlanBilling(fullyBilled: true);
        var excluded = _scenario.AddOrder(SalesOrderStatus.Confirmed, 100m, "SO-4");

        var all = await Harness.Figures.CommittedOrdersAsync(_scenario.Customer, excludeOrderId: null, CancellationToken.None);
        var without = await Harness.Figures.CommittedOrdersAsync(_scenario.Customer, excluded.Id, CancellationToken.None);
        var nothing = await Harness.Figures.CommittedOrdersAsync(Guid.NewGuid(), excludeOrderId: null, CancellationToken.None);

        Assert.Equal((122m + 122m + 122m, 244m, 0m), (all, without, nothing));
    }

    [Fact]
    public async Task Figures_FindTheOverdueInvoicesInTheLedger()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(-10));
        _ = _scenario.AddInvoice("INV-2", gross: 100m, due: Day.AddDays(-30), paid: 40m);
        _ = _scenario.AddInvoice("INV-3", gross: 50m, due: Day.AddDays(5));
        _ = _scenario.AddInvoice("INV-4", gross: 80m, due: Day.AddDays(-50), paid: 80m);

        var (amount, count, maxDays) = await Harness.Figures.OverdueAsync(_scenario.Customer, CancellationToken.None);

        Assert.Equal((182m, 2, 30), (amount, count, maxDays));
    }

    [Fact]
    public async Task Figures_OverdueWithPersistFalseComputesWithoutSaving()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(-10));

        var (amount, count, maxDays) = await Harness.Figures.OverdueAsync(_scenario.Customer, persistLedger: false, CancellationToken.None);

        Assert.Equal((122m, 1, 10), (amount, count, maxDays));
        Assert.Single(Harness.Ledger.Added);
        Harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private void AddNote(bool issued, decimal quantity, decimal unitPrice)
    {
        var note = new DeliveryNote(_scenario.Customer, "DDT-" + Harness.DeliveryNotes.Items.Count.ToString(CultureInfo.InvariantCulture), Day);
        note.AssignTenant(_scenario.Sales.TenantId);
        if (issued)
        {
            note.Issue(SalesFixtures.Now, SalesFixtures.Now);
        }

        Harness.DeliveryNotes.Items.Add(note);
        Harness.DeliveryNoteItems.Items.Add(new DeliveryNoteItem(note.Id, "Goods", quantity, unitPrice, 22m));
    }
}
