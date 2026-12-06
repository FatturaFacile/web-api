// <copyright file="CorrectiveNotesValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Sales.CreditNotes;

public sealed class CorrectiveNotesValidatorsTests
{
    private readonly InMemoryRepository<Invoice> _invoices = new();
    private readonly Mock<IProductLookup> _products = new();
    private readonly Invoice _invoice = new(Guid.NewGuid(), "INV-2026-0001", InvoiceTypes.Standard, new DateOnly(2026, 1, 1), "EUR");

    public CorrectiveNotesValidatorsTests()
    {
        _invoices.Items.Add(_invoice);
        _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    [Fact]
    public async Task Credit_WithTheRequiredFields_IsValid() =>
        Assert.True((await CreditValidator().ValidateAsync(Credit())).IsValid);

    [Fact]
    public async Task Credit_WithoutFields_ReportsTheRequiredOnes() =>
        Assert.Equal(["items", "original_invoice_id"], Fields(await CreditValidator().ValidateAsync(new IssueCreditNoteCommand())));

    [Fact]
    public async Task Credit_RefusesAnUnknownInvoiceAndEmptyOrBadLines()
    {
        var validator = CreditValidator();

        Assert.Contains("original_invoice_id", Fields(await validator.ValidateAsync(Credit() with { OriginalInvoiceId = Set<Guid?>(Guid.NewGuid()) })));
        Assert.Contains("items", Fields(await validator.ValidateAsync(Credit() with { Items = Set<IReadOnlyList<InvoiceLineInput>?>([]) })));
        Assert.Contains("items.0.quantity", Fields(await validator.ValidateAsync(Credit() with { Items = Set<IReadOnlyList<InvoiceLineInput>?>([InvoiceHarness.Line(quantity: 0m)]) })));
    }

    [Fact]
    public async Task Debit_WithTheRequiredFields_IsValid() =>
        Assert.True((await DebitValidator().ValidateAsync(Debit())).IsValid);

    [Fact]
    public async Task Debit_WithoutFields_ReportsTheRequiredOnes() =>
        Assert.Equal(["items", "original_invoice_id"], Fields(await DebitValidator().ValidateAsync(new IssueDebitNoteCommand())));

    [Fact]
    public async Task Debit_ChecksTheInvoiceTheDatesAndTheNotes()
    {
        var validator = DebitValidator();
        var date = new DateOnly(2026, 5, 1);

        Assert.Contains("original_invoice_id", Fields(await validator.ValidateAsync(Debit() with { OriginalInvoiceId = Set<Guid?>(Guid.NewGuid()) })));
        Assert.Contains("due_date", Fields(await validator.ValidateAsync(Debit() with { Date = Set<DateOnly?>(date), DueDate = Set<DateOnly?>(date.AddDays(-1)) })));
        Assert.DoesNotContain("due_date", Fields(await validator.ValidateAsync(Debit() with { Date = Set<DateOnly?>(date), DueDate = Set<DateOnly?>(date) })));
        Assert.DoesNotContain("due_date", Fields(await validator.ValidateAsync(Debit() with { DueDate = Set<DateOnly?>(date) })));
        Assert.Contains("notes", Fields(await validator.ValidateAsync(Debit() with { Notes = Set<string?>(new string('n', 2001)) })));
        Assert.Contains("items", Fields(await validator.ValidateAsync(Debit() with { Items = Set<IReadOnlyList<InvoiceLineInput>?>([]) })));
    }

    [Fact]
    public async Task Debit_NeedsAPriceAboveZeroAndADiscountBelowOneHundred()
    {
        var validator = DebitValidator();
        var free = InvoiceHarness.Line(unitPrice: 0m);
        var fullyDiscounted = InvoiceHarness.Line(discount: 100m);

        var result = await validator.ValidateAsync(Debit() with { Items = Set<IReadOnlyList<InvoiceLineInput>?>([free, fullyDiscounted]) });

        Assert.Equal(["items.0.unit_price", "items.1.discount_percentage"], Fields(result));
        Assert.True((await validator.ValidateAsync(Debit() with { Items = Set<IReadOnlyList<InvoiceLineInput>?>([InvoiceHarness.Line(discount: 99.5m)]) })).IsValid);
    }

    [Fact]
    public async Task Apply_WithTheRequiredFields_IsValid() =>
        Assert.True((await ApplyValidator().ValidateAsync(Apply(10m))).IsValid);

    [Fact]
    public async Task Apply_WithoutFields_ReportsTheRequiredOnes() =>
        Assert.Equal(["amount", "target_invoice_id"], Fields(await ApplyValidator().ValidateAsync(new ApplyCreditNoteCommand(Guid.NewGuid()))));

    [Fact]
    public async Task Apply_ChecksTheTargetAndTheAmount()
    {
        var validator = ApplyValidator();

        Assert.Contains("target_invoice_id", Fields(await validator.ValidateAsync(Apply(10m) with { TargetInvoiceId = Set<Guid?>(Guid.NewGuid()) })));
        Assert.Contains("amount", Fields(await validator.ValidateAsync(Apply(0m))));
        Assert.Contains("amount", Fields(await validator.ValidateAsync(Apply(-1m))));
        Assert.Contains("amount", Fields(await validator.ValidateAsync(Apply(1.005m))));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static List<string> Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private IssueCreditNoteCommand Credit() => new()
    {
        OriginalInvoiceId = Set<Guid?>(_invoice.Id),
        Items = Set<IReadOnlyList<InvoiceLineInput>?>([InvoiceHarness.Line()]),
    };

    private IssueDebitNoteCommand Debit() => new()
    {
        OriginalInvoiceId = Set<Guid?>(_invoice.Id),
        Items = Set<IReadOnlyList<InvoiceLineInput>?>([InvoiceHarness.Line()]),
    };

    private ApplyCreditNoteCommand Apply(decimal amount) => new(Guid.NewGuid())
    {
        TargetInvoiceId = Set<Guid?>(_invoice.Id),
        Amount = Set<decimal?>(amount),
    };

    private IssueCreditNoteCommandValidator CreditValidator() => new(_invoices, _products.Object);

    private IssueDebitNoteCommandValidator DebitValidator() => new(_invoices, _products.Object);

    private ApplyCreditNoteCommandValidator ApplyValidator() => new(_invoices);
}
