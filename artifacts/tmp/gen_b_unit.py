import os

root = r"C:/Users/david/source/repos/forks/forkB/tests/FatturaFacile.UnitTests/Application/Sales/Receivables/Items"
os.makedirs(root, exist_ok=True)


def gen(name, body):
    header = '// <copyright file="{0}.cs" company="Fattura Facile">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n'.format(name)
    with open(os.path.join(root, name + ".cs"), "w", encoding="utf-8", newline="\n") as handle:
        handle.write(header + body.strip("\n") + "\n")


gen("ReceivablesFilterParserTests", """
using FatturaFacile.Application.Sales.Receivables.Items;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Items;

public sealed class ReceivablesFilterParserTests
{
    [Theory]
    [InlineData("2026-03-01", 2026, 3, 1)]
    [InlineData(" 2026-12-31 ", 2026, 12, 31)]
    public void Day_ParsesIsoDates(string text, int year, int month, int day) =>
        Assert.Equal(new DateOnly(year, month, day), ReceivablesFilterParser.Day(text));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not a date")]
    public void Day_ReturnsNullForBlankOrInvalidText(string? text) => Assert.Null(ReceivablesFilterParser.Day(text));

    [Theory]
    [InlineData("1", true)]
    [InlineData("TRUE", true)]
    [InlineData("0", false)]
    [InlineData(" false ", false)]
    public void Flag_ParsesBooleans(string text, bool expected) => Assert.Equal(expected, ReceivablesFilterParser.Flag(text));

    [Theory]
    [InlineData(null)]
    [InlineData("maybe")]
    public void Flag_ReturnsNullForUnknownText(string? text) => Assert.Null(ReceivablesFilterParser.Flag(text));

    [Fact]
    public void Text_TrimsAndTurnsBlanksIntoNull()
    {
        Assert.Equal("EUR", ReceivablesFilterParser.Text(" EUR "));
        Assert.Null(ReceivablesFilterParser.Text("  "));
        Assert.Null(ReceivablesFilterParser.Text(null));
    }
}
""")

gen("CustomerLedgerAgingTests", """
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
""")

gen("ReceivableItemFiltersTests", """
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
""")
print("unit gen")

gen("ItemsValidatorsTests", """
using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Receivables.Items;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Items;

public sealed class ItemsValidatorsTests
{
    private readonly InMemoryRepository<Contact> _contacts = new(CrmFixtures.Contact("Acme"));

    [Fact]
    public async Task ListFilters_AcceptValidValues()
    {
        var customer = _contacts.Items[0].Id;
        var filter = new ReceivablesFilter(customer, "invoice", "EUR", "open") { Bucket = "1_30", OpenOnly = "true", DueFrom = "2026-01-01", DueTo = "2026-02-01" };

        var result = await new ListReceivableItemsQueryValidator(_contacts).ValidateAsync(new ListReceivableItemsQuery(new GridRequest(), filter));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task ListFilters_ReportEveryInvalidValueOnItsSnakeCaseName()
    {
        var filter = new ReceivablesFilter(Guid.NewGuid(), "credit_note", "EU", "unknown")
        {
            Bucket = new string('x', 21),
            OpenOnly = "maybe",
            DueFrom = "bad",
            DueTo = "2026-01-01",
            IssuedFrom = "2026-03-01",
            IssuedTo = "2026-02-01",
            ValueFrom = "x",
            ValueTo = "y",
            From = "2026-03-01",
            To = "2026-01-01",
        };

        var result = await new ListReceivableItemsQueryValidator(_contacts).ValidateAsync(new ListReceivableItemsQuery(new GridRequest(), filter));

        var fields = result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(
            ["bucket", "currency", "customer_id", "document_type", "due_from", "issued_to", "open_only", "status", "to", "value_from", "value_to"],
            fields);
    }

    [Fact]
    public async Task Dispute_RequiresTheFlagAndAReasonWhenDisputing()
    {
        var validator = new DisputeReceivableItemCommandValidator();

        var empty = await validator.ValidateAsync(new DisputeReceivableItemCommand(Guid.NewGuid()));
        var noReason = await validator.ValidateAsync(new DisputeReceivableItemCommand(Guid.NewGuid()) { Disputed = new Optional<bool?>(true) });
        var longReason = await validator.ValidateAsync(new DisputeReceivableItemCommand(Guid.NewGuid()) { Disputed = new Optional<bool?>(false), Reason = new Optional<string?>(new string('x', 501)) });
        var closed = await validator.ValidateAsync(new DisputeReceivableItemCommand(Guid.NewGuid()) { Disputed = new Optional<bool?>(false) });
        var opened = await validator.ValidateAsync(new DisputeReceivableItemCommand(Guid.NewGuid()) { Disputed = new Optional<bool?>(true), Reason = new Optional<string?>("Wrong price") });

        Assert.Equal(["disputed"], Fields(empty));
        Assert.Equal(["reason"], Fields(noReason));
        Assert.Equal(["reason"], Fields(longReason));
        Assert.True(closed.IsValid);
        Assert.True(opened.IsValid);
    }

    [Fact]
    public async Task Allocate_ChecksTheListAndEveryLine()
    {
        var item = new ReceivableOpenItem(Guid.NewGuid(), null, 1);
        var validator = new AllocateReceivablesCommandValidator(new InMemoryRepository<ReceivableOpenItem>(item));
        var day = new DateOnly(2026, 3, 1);

        var missing = await validator.ValidateAsync(new AllocateReceivablesCommand());
        var empty = await validator.ValidateAsync(Command());
        var tooMany = await validator.ValidateAsync(Command([.. Enumerable.Repeat(Line(item.Id, "payment", 1m, day), 101)]));
        var bad = await validator.ValidateAsync(Command(
            new AllocationLineInput(null, null, null, null, null, null, null),
            new AllocationLineInput(Guid.NewGuid(), "gift", 0m, day, null, new string('r', 101), new string('n', 2001)),
            new AllocationLineInput(item.Id, "payment", 1.234m, day, null, null, null),
            new AllocationLineInput(item.Id, " payment ", -1m, day, null, null, null)));
        var good = await validator.ValidateAsync(Command(Line(item.Id, "write_off", 10.5m, day)));

        Assert.Equal(["allocations"], Fields(missing));
        Assert.Equal(["allocations"], Fields(empty));
        Assert.Equal(["allocations"], Fields(tooMany));
        Assert.Equal(
            [
                "allocations.0.amount", "allocations.0.receivable_item_id", "allocations.0.type", "allocations.0.value_date",
                "allocations.1.amount", "allocations.1.notes", "allocations.1.receivable_item_id", "allocations.1.reference", "allocations.1.type",
                "allocations.2.amount",
                "allocations.3.amount",
            ],
            Fields(bad));
        Assert.True(good.IsValid);
    }

    [Fact]
    public async Task Send_ChecksThePeriodTheRecipientAndTheLocale()
    {
        var validator = new SendCustomerStatementCommandValidator();

        var empty = await validator.ValidateAsync(new SendCustomerStatementCommand(Guid.NewGuid()));
        var backwards = await validator.ValidateAsync(Send("2026-03-01", "2026-02-01", "nobody", "xx"));
        var longMail = await validator.ValidateAsync(Send("2026-01-01", "2026-01-01", new string('a', 250) + "@x.io", null));
        var good = await validator.ValidateAsync(Send("2026-01-01", "2026-02-01", "ar@acme.test", "de"));
        var minimal = await validator.ValidateAsync(Send("2026-01-01", "2026-02-01", null, null));

        Assert.Equal(["from", "to"], Fields(empty));
        Assert.Equal(["locale", "recipient", "to"], Fields(backwards));
        Assert.Contains("recipient", Fields(longMail));
        Assert.True(good.IsValid);
        Assert.True(minimal.IsValid);
    }

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static AllocationLineInput Line(Guid item, string type, decimal amount, DateOnly day) => new(item, type, amount, day, null, null, null);

    private static AllocateReceivablesCommand Command(params AllocationLineInput[] lines) =>
        new() { Allocations = new Optional<IReadOnlyList<AllocationLineInput>?>(lines) };

    private static SendCustomerStatementCommand Send(string from, string to, string? recipient, string? locale) =>
        new(Guid.NewGuid())
        {
            From = new Optional<DateOnly?>(DateOnly.Parse(from, CultureInfo.InvariantCulture)),
            To = new Optional<DateOnly?>(DateOnly.Parse(to, CultureInfo.InvariantCulture)),
            Recipient = new Optional<string?>(recipient),
            Locale = new Optional<string?>(locale),
        };
}
""")
print("unit gen 2")
