// <copyright file="ItemsValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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
        var longMail = await validator.ValidateAsync(Send("2026-01-01", "2026-01-01", new string('a', SendCustomerStatementCommandValidator.RecipientMaxLength) + "@x.io", null));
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
