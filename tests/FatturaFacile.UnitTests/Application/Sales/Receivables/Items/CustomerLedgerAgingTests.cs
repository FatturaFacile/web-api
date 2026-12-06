// <copyright file="CustomerLedgerAgingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Items;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Items;

public sealed class CustomerLedgerAgingTests
{
    private static readonly DateOnly Today = SalesFixtures.Today;

    [Fact]
    public void Compute_PlacesEachInvoiceInItsBucket()
    {
        CustomerLedgerEntry[] entries =
        [
            Invoice(100m, due: null),
            Invoice(10m, Today),
            Invoice(20m, Today.AddDays(-1)),
            Invoice(30m, Today.AddDays(-30)),
            Invoice(40m, Today.AddDays(-31)),
            Invoice(50m, Today.AddDays(-60)),
            Invoice(60m, Today.AddDays(-61)),
            Invoice(70m, Today.AddDays(-90)),
            Invoice(80m, Today.AddDays(-91)),
            Invoice(5m, Today.AddDays(5)),
        ];

        var buckets = CustomerLedgerAging.Compute(entries, Today);

        Assert.Equal((115m, 50m, 90m, 130m, 80m), (buckets.Current, buckets.Days1To30, buckets.Days31To60, buckets.Days61To90, buckets.Days90Plus));
        Assert.Equal((350m, 465m), (buckets.TotalOverdue, buckets.TotalOutstanding));
    }

    [Fact]
    public void Compute_SubtractsTheClearedAmountAndSkipsSettledOrForeignEntries()
    {
        var partial = Invoice(100m, Today.AddDays(-10));
        partial.Clear(40m, at: null);
        var settled = Invoice(100m, Today.AddDays(-10));
        settled.Clear(100m, at: null);
        var payment = new CustomerLedgerEntry(Guid.NewGuid(), "PAY-1", Today, CustomerLedgerEntry.TypePayment);
        payment.Fill(new CustomerLedgerEntryDetails(null, Today.AddDays(-10), null, 0m, 70m, 0m, "EUR", 1m, null));

        var buckets = CustomerLedgerAging.Compute([partial, settled, payment], Today);

        Assert.Equal((60m, 60m, 60m), (buckets.Days1To30, buckets.TotalOverdue, buckets.TotalOutstanding));
        Assert.Equal(0m, buckets.Current);
    }

    [Fact]
    public void Compute_RoundsTheTotalsToTwoDecimals()
    {
        var buckets = CustomerLedgerAging.Compute([Invoice(10.005m, Today), Invoice(0.004m, Today)], Today);

        Assert.Equal(10.01m, buckets.Current);
    }

    private static CustomerLedgerEntry Invoice(decimal debit, DateOnly? due)
    {
        var entry = new CustomerLedgerEntry(Guid.NewGuid(), "INV-" + Guid.NewGuid().ToString("N")[..6], Today.AddDays(-120), CustomerLedgerEntry.TypeInvoice);
        entry.Fill(new CustomerLedgerEntryDetails(null, due, null, debit, 0m, debit, "EUR", 1m, null));
        return entry;
    }
}
