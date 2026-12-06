// <copyright file="ReceivableItemFiltersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Receivables.Items;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Items;

public sealed class ReceivableItemFiltersTests
{
    private static readonly DateOnly Today = SalesFixtures.Today;
    private readonly Guid _customer = Guid.NewGuid();

    [Fact]
    public void Apply_WithoutFiltersKeepsEverything()
    {
        var items = Items();

        Assert.Equal(items.Count, Run(items, new ReceivablesFilter()).Count);
    }

    [Fact]
    public void Apply_FiltersByCustomerDocumentTypeAndCurrency()
    {
        var items = Items();
        items[0].Describe(Guid.NewGuid(), ReceivableOpenItem.DocumentDebitNote, "DN-1", "CHF", 10m, Today, Today);

        Assert.Single(Run(items, new ReceivablesFilter(CustomerId: items[0].CustomerId)));
        Assert.Single(Run(items, new ReceivablesFilter(DocumentType: "debit_note")));
        Assert.Single(Run(items, new ReceivablesFilter(Currency: "CHF")));
    }

    [Fact]
    public void Apply_OverdueMeansOpenOrPartiallyPaidAndPastDue()
    {
        var items = Items();

        var rows = Run(items, new ReceivablesFilter(Status: "overdue"));

        Assert.Equal("PART-PAST,PAST", string.Join(',', rows.Select(i => i.DocumentNumber).Order(StringComparer.Ordinal)));
    }

    [Theory]
    [InlineData("open", "FUTURE")]
    [InlineData("partially_paid", "PART-FUTURE")]
    [InlineData("paid", "PAID")]
    [InlineData("disputed", "DISPUTED")]
    [InlineData("written_off", "OFF")]
    public void Apply_OtherStatusesMatchExactlyAndKeepOnlyUpcomingDueDatesForOpenOnes(string status, string number) =>
        Assert.Equal(number, Assert.Single(Run(Items(), new ReceivablesFilter(Status: status))).DocumentNumber);

    [Fact]
    public void Apply_OpenOnlyDropsSettledAndWrittenOffItems()
    {
        var rows = Run(Items(), new ReceivablesFilter { OpenOnly = "1" });

        Assert.DoesNotContain(rows, i => string.Equals(i.DocumentNumber, "PAID", StringComparison.Ordinal) || string.Equals(i.DocumentNumber, "OFF", StringComparison.Ordinal));
        Assert.Equal(5, rows.Count);
    }

    [Fact]
    public void Apply_FiltersByTheDateRanges()
    {
        var items = Items();
        var filter = new ReceivablesFilter
        {
            DueFrom = Today.AddDays(-1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            DueTo = Today.AddDays(40).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            IssuedFrom = "2000-01-01",
            IssuedTo = "2099-01-01",
        };

        var rows = Run(items, filter);

        Assert.All(rows, i => Assert.InRange(i.DueDate, Today.AddDays(-1), Today.AddDays(40)));
        Assert.Contains(rows, i => string.Equals(i.DocumentNumber, "FUTURE", StringComparison.Ordinal));
        var valued = Item("VALUED", Today.AddDays(3), 10m, ReceivableStatus.Open);
        valued.ApplyBalance(10m, ReceivableStatus.Open, Today);
        items.Add(valued);
        var byValue = Run(items, new ReceivablesFilter { ValueFrom = "2000-01-01", ValueTo = "2099-01-01" });
        Assert.Equal("VALUED", Assert.Single(byValue).DocumentNumber);
        Assert.Empty(Run(items, new ReceivablesFilter { ValueTo = "2000-01-01" }));
    }

    [Theory]
    [InlineData("current", "DISPUTED,FUTURE,PART-FUTURE")]
    [InlineData("1_30", "PART-PAST,PAST")]
    [InlineData("nope", "")]
    public void Apply_FiltersByAgingBucket(string bucket, string expected)
    {
        var rows = Run(Items(), new ReceivablesFilter { Bucket = bucket });

        Assert.Equal(expected, string.Join(',', rows.Select(i => i.DocumentNumber).Order(StringComparer.Ordinal)));
    }

    [Fact]
    public void Apply_BucketsWithAnUpperBoundExcludeOlderItems()
    {
        var items = Items();
        var old = Item("OLD", Today.AddDays(-400), 50m, ReceivableStatus.Open);
        items.Add(old);

        Assert.Contains(Run(items, new ReceivablesFilter { Bucket = "1_30" }), i => string.Equals(i.DocumentNumber, "PAST", StringComparison.Ordinal));
        Assert.DoesNotContain(Run(items, new ReceivablesFilter { Bucket = "1_30" }), i => string.Equals(i.DocumentNumber, "OLD", StringComparison.Ordinal));
        Assert.Contains(Run(items, new ReceivablesFilter { Bucket = "121_plus" }), i => string.Equals(i.DocumentNumber, "OLD", StringComparison.Ordinal));
    }

    private static List<ReceivableOpenItem> Run(List<ReceivableOpenItem> items, ReceivablesFilter filter) =>
        [.. ReceivableItemFilters.Apply(items.AsQueryable(), filter, Today)];

    private static ReceivableOpenItem Item(string number, DateOnly due, decimal open, ReceivableStatus status, Guid? customer = null)
    {
        var owner = customer ?? Guid.NewGuid();
        var item = new ReceivableOpenItem(owner, null, 1);
        item.Describe(owner, ReceivableOpenItem.DocumentInvoice, number, "EUR", 100m, Today.AddDays(-100), due);
        item.ApplyBalance(open, status, null);
        return item;
    }

    private List<ReceivableOpenItem> Items() =>
    [
        Item("FUTURE", Today.AddDays(10), 100m, ReceivableStatus.Open, _customer),
        Item("PAST", Today.AddDays(-5), 100m, ReceivableStatus.Open, _customer),
        Item("PART-FUTURE", Today.AddDays(20), 50m, ReceivableStatus.PartiallyPaid, _customer),
        Item("PART-PAST", Today.AddDays(-15), 50m, ReceivableStatus.PartiallyPaid, _customer),
        Item("PAID", Today.AddDays(-50), 0m, ReceivableStatus.Paid, _customer),
        Item("DISPUTED", Today.AddDays(30), 70m, ReceivableStatus.Disputed, _customer),
        Item("OFF", Today.AddDays(-50), 90m, ReceivableStatus.WrittenOff, _customer),
    ];
}
