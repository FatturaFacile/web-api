// <copyright file="ReceivablesCoreReadersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Core;

public sealed class ReceivablesCoreReadersTests
{
    private static readonly DateOnly Day = SalesFixtures.Today;
    private readonly ReceivablesCoreScenario _scenario = new();

    private ReceivablesHarness Harness => _scenario.Harness;

    private ReceivableAgingReader Aging => new(Harness.Synchronizer, Harness.Items, Harness.Contacts, Harness.Settings);

    private DsoReader Dso => new(Harness.Synchronizer, Harness.Items, Harness.Invoices, Harness.Settings);

    private ReceivableLedgerReader LedgerReader => new(Harness.Items, Harness.Settlements);

    [Fact]
    public void Aging_UsesTheDefaultBuckets() =>
        Assert.Equal(["current", "1_30", "31_60", "61_90", "91_120", "121_plus"], ReceivableAgingReader.Engine().Buckets.Select(b => b.Key));

    [Fact]
    public async Task Aging_GroupsTheOpenItemsOfTheDefaultCurrencyIntoBuckets()
    {
        _ = _scenario.AddItem(100m, Day.AddDays(5), 1);
        _ = _scenario.AddItem(50m, Day.AddDays(-10), 2);
        _ = _scenario.AddItem(20m, Day.AddDays(-100), 3);
        _ = _scenario.AddItem(10m, Day.AddDays(-200), 4);
        _scenario.AddItem(70m, Day.AddDays(-5), 5).ApplyBalance(70m, ReceivableStatus.WrittenOff, null);
        _scenario.AddItem(60m, Day.AddDays(-5), 6).ApplyBalance(0m, ReceivableStatus.Paid, null);
        var other = Guid.NewGuid();
        AddItemOf(other, 500m, "EUR", Day.AddDays(-5));
        AddItemOf(_scenario.Customer, 30m, "CHF", Day.AddDays(-5));

        var report = await Aging.AgingAsync(Day, customerId: null, currency: null, CancellationToken.None);

        Assert.Equal((Day, "EUR", 680m, 580m, 30m), (report.AsOf, report.Currency, report.TotalOpen, report.TotalOverdue, report.Over90));
        Assert.Equal(["EUR", "CHF"], report.AvailableCurrencies);
        Assert.Equal(6, report.Buckets.Count);
        Assert.Equal(("100.00", "550.00", "0.00", "20.00", "10.00"), (report.Totals["current"], report.Totals["1_30"], report.Totals["31_60"], report.Totals["91_120"], report.Totals["121_plus"]));
        Assert.Equal([other, _scenario.Customer], report.Customers.Select(c => c.CustomerId));
        var ours = report.Customers[1];
        Assert.Equal((180m, 80m, 4, "Customer SA"), (ours.TotalOpen, ours.TotalOverdue, ours.Items, ours.CustomerName));
        Assert.Null(report.Customers[0].CustomerName);
    }

    [Fact]
    public async Task Aging_CanFilterByCustomerAndCurrency()
    {
        _ = _scenario.AddItem(100m, Day.AddDays(-5));
        AddItemOf(Guid.NewGuid(), 500m, "EUR", Day.AddDays(-5));
        AddItemOf(_scenario.Customer, 30m, "CHF", Day.AddDays(-5));

        var eur = await Aging.AgingAsync(Day, _scenario.Customer, "EUR", CancellationToken.None);
        var chf = await Aging.AgingAsync(Day, _scenario.Customer, "CHF", CancellationToken.None);

        Assert.Equal((100m, 100m), (eur.TotalOpen, eur.TotalOverdue));
        Assert.Equal((30m, "CHF"), (chf.TotalOpen, chf.Currency));
        Assert.Single(chf.Customers);
    }

    [Fact]
    public async Task Aging_WithoutItemsIsEmpty()
    {
        var report = await Aging.AgingAsync(Day, customerId: null, currency: null, CancellationToken.None);

        Assert.Equal((0m, 0m, 0m), (report.TotalOpen, report.TotalOverdue, report.Over90));
        Assert.Empty(report.Customers);
        Assert.Empty(report.AvailableCurrencies);
    }

    [Fact]
    public async Task Aging_SynchronizesTheInvoicesBeforeReading()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m, due: Day.AddDays(-45));

        var report = await Aging.AgingAsync(Day, _scenario.Customer, currency: null, CancellationToken.None);

        Assert.Equal("122.00", report.Totals["31_60"]);
    }

    [Fact]
    public async Task Dso_RelatesTheOpenReceivablesToTheCreditSales()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m);
        _ = _scenario.AddInvoice("CN-1", gross: 22m, type: InvoiceTypes.CreditNote, posted: true);
        _ = _scenario.AddInvoice("PF-1", gross: 900m, type: InvoiceTypes.Proforma);

        var dso = await Dso.CalculateAsync(Day, _scenario.Customer, 90, currency: null, CancellationToken.None);

        Assert.Equal((Day, 90, "EUR", 122m, 100m, "109.80"), (dso.AsOf, dso.PeriodDays, dso.Currency, dso.Receivables, dso.CreditSales, dso.Dso));
    }

    [Fact]
    public async Task Dso_HasNoValueWhenThereAreReceivablesButNoSalesInThePeriod()
    {
        _ = _scenario.AddInvoice("INV-1", gross: 122m);

        var dso = await Dso.CalculateAsync(Day, customerId: null, 30, "EUR", CancellationToken.None);

        Assert.Equal((122m, 0m, null), (dso.Receivables, dso.CreditSales, dso.Dso));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(100000, 3660)]
    public async Task Dso_ClampsThePeriod(int requested, int expected)
    {
        var dso = await Dso.CalculateAsync(Day, customerId: null, requested, "CHF", CancellationToken.None);

        Assert.Equal((expected, "0.00"), (dso.PeriodDays, dso.Dso));
    }

    [Fact]
    public async Task Ledger_ListsTheDocumentsAndTheirSettlementsWithARunningBalance()
    {
        var item = _scenario.AddItem(100m);
        _ = _scenario.AddSettlement(item, "payment", ReceivableSettlement.OriginManual, 40m);
        _ = _scenario.AddSettlement(item, "debit_adjustment", ReceivableSettlement.OriginManual, -10m);
        _scenario.AddSettlement(item, "payment", ReceivableSettlement.OriginManual, 5m).Reverse(SalesFixtures.Now, by: null);

        var ledger = await LedgerReader.LoadAsync(_scenario.Customer, new ReceivableLedgerFilter(), CancellationToken.None);

        Assert.Equal(["document", "payment", "debit_adjustment"], ledger.Movements.Select(m => m.Kind));
        Assert.Equal([100m, 60m, 70m], ledger.Movements.Select(m => m.Balance));
        Assert.Equal((100m, 0m, 0m, 40m, 10m, 0m), (ledger.Movements[0].Debit, ledger.Movements[0].Credit, ledger.Movements[1].Debit, ledger.Movements[1].Credit, ledger.Movements[2].Debit, ledger.Movements[2].Credit));
        Assert.Equal(70m, ledger.ClosingBalance);
        Assert.Equal((item.Id, "INV-1"), (ledger.Movements[0].ReceivableItemId, ledger.Movements[0].Reference));
        Assert.Null(ledger.Movements[0].AllocationId);
        Assert.NotNull(ledger.Movements[1].AllocationId);
    }

    [Fact]
    public async Task Ledger_AppliesTheFiltersButKeepsTheRunningBalanceOfTheEarlierMovements()
    {
        var item = _scenario.AddItem(100m);
        _ = _scenario.AddSettlement(item, "payment", ReceivableSettlement.OriginManual, 40m);
        var other = AddItemOf(_scenario.Customer, 30m, "CHF", Day);
        other.ApplyBalance(30m, ReceivableStatus.Disputed, null);

        var from = await LedgerReader.LoadAsync(_scenario.Customer, new ReceivableLedgerFilter(From: Day.AddDays(-10)), CancellationToken.None);
        var to = await LedgerReader.LoadAsync(_scenario.Customer, new ReceivableLedgerFilter(To: Day.AddDays(-20)), CancellationToken.None);
        var currency = await LedgerReader.LoadAsync(_scenario.Customer, new ReceivableLedgerFilter(Currency: "CHF"), CancellationToken.None);
        var status = await LedgerReader.LoadAsync(_scenario.Customer, new ReceivableLedgerFilter(DocumentType: "invoice", Status: "open"), CancellationToken.None);
        var empty = await LedgerReader.LoadAsync(Guid.NewGuid(), new ReceivableLedgerFilter(), CancellationToken.None);

        Assert.Equal(["payment"], from.Movements.Select(m => m.Kind));
        Assert.Equal(90m, from.ClosingBalance);
        Assert.Equal(90m, from.Movements[0].Balance);
        Assert.Equal(["document", "document"], to.Movements.Select(m => m.Kind));
        Assert.Equal(90m, to.ClosingBalance);
        Assert.Equal((1, 30m), (currency.Movements.Count, currency.ClosingBalance));
        Assert.Equal((2, 60m), (status.Movements.Count, status.ClosingBalance));
        Assert.Equal((0, 0m), (empty.Movements.Count, empty.ClosingBalance));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => LedgerReader.LoadAsync(_scenario.Customer, null!, CancellationToken.None));
    }

    private ReceivableOpenItem AddItemOf(Guid customer, decimal amount, string currency, DateOnly due)
    {
        var item = new ReceivableOpenItem(customer, null, 1);
        item.AssignTenant(_scenario.Sales.TenantId);
        item.Describe(customer, ReceivableOpenItem.DocumentInvoice, "INV-X", currency, amount, Day.AddDays(-30), due);
        Harness.Items.Items.Add(item);
        return item;
    }
}
