// <copyright file="CorrectiveNotesHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.CreditNotes;

public sealed class CorrectiveNotesHandlersTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task CreditNote_IsIssuedOnTheOriginalWithItsCustomerCurrencyAndFlags()
    {
        var original = AddOriginal();
        original.SetFiscalFlags("CH", splitPayment: true, reverseCharge: true);
        original.SetExchangeRate(1.05m, "manual");

        var dto = await CreditHandler().Handle(Credit(original.Id, 1m, 50m), CancellationToken.None);

        var note = _invoices.Invoices.Added.Single();
        Assert.Equal(note.Id, dto.Id);
        Assert.True(note.IsCreditNote);
        Assert.Equal((original.ContactId, "CH", true, true, 1.05m, original.Id), (note.ContactId, note.Jurisdiction, note.SplitPayment, note.ReverseCharge, note.ExchangeRate, note.RelatedInvoiceId));
        Assert.Equal(("manual", SalesFixtures.Today, SalesFixtures.Today), (note.ExchangeRateSource, note.Date, note.DueDate));
        Assert.Equal(InvoiceStatuses.Posted, note.Status);
        _invoices.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, original.Id, "credit_note_issued", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreditNote_UsesTheDateAndNotesSent()
    {
        var original = AddOriginal();
        var date = new DateOnly(2026, 7, 1);

        _ = await CreditHandler().Handle(Credit(original.Id, 1m, 50m) with { Date = Set<DateOnly?>(date), Notes = Set<string?>("Damaged") }, CancellationToken.None);

        var note = _invoices.Invoices.Added.Single();
        Assert.Equal((date, "Damaged"), (note.Date, note.Notes));
    }

    [Fact]
    public async Task CreditNote_BeyondTheTotalOfTheInvoiceIsRefused()
    {
        var original = AddOriginal();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreditHandler().Handle(Credit(original.Id, 1m, 200m), CancellationToken.None));

        Assert.Contains("items", error.Errors.Keys);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("proforma")]
    [InlineData("credit_note")]
    public async Task CreditNote_OnAnInvoiceThatIsNotAPostedInvoice_IsRefused(string kind)
    {
        var original = kind switch
        {
            "draft" => _invoices.AddInvoice(),
            "proforma" => _invoices.AddInvoice(type: InvoiceTypes.Proforma),
            _ => _invoices.AddInvoice(type: InvoiceTypes.CreditNote, posted: true),
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CreditHandler().Handle(Credit(original.Id, 1m, 10m), CancellationToken.None));

        Assert.Contains(CorrectiveNoteIssuer.OriginalField, error.Errors.Keys);
    }

    [Fact]
    public async Task CreditNote_OnAnUnknownInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => CreditHandler().Handle(Credit(Guid.NewGuid(), 1m, 10m), CancellationToken.None));

    [Fact]
    public async Task CreditNote_GivesBackToTheDeclarationOfTheInvoiceWhatItCancels()
    {
        var original = AddOriginal();
        var declaration = _invoices.AddDeclaration(original.ContactId);
        declaration.Consume(100m);
        original.LinkDeclaration(declaration.Id);

        _ = await CreditHandler().Handle(Credit(original.Id, 1m, 40m), CancellationToken.None);

        Assert.Equal(60m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task CreditNote_OnAnInvoiceWithoutDeclaration_LeavesTheDeclarationsAlone()
    {
        var original = AddOriginal();
        var declaration = _invoices.AddDeclaration(original.ContactId);
        declaration.Consume(100m);

        _ = await CreditHandler().Handle(Credit(original.Id, 1m, 40m), CancellationToken.None);

        Assert.Equal(100m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task DebitNote_DoesNotReleaseTheDeclaration()
    {
        var original = AddOriginal();
        var declaration = _invoices.AddDeclaration(original.ContactId);
        declaration.Consume(100m);
        original.LinkDeclaration(declaration.Id);

        _ = await DebitHandler().Handle(Debit(original.Id, 1m, 40m), CancellationToken.None);

        Assert.Equal(100m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task CreditNote_KeepsTheFrozenRateAndItsDateOfTheInvoice()
    {
        var original = AddOriginal();
        original.FreezeExchangeRate(1.1m, InvoiceExchangeRateSources.Service, new DateOnly(2026, 6, 10));

        _ = await CreditHandler().Handle(Credit(original.Id, 1m, 50m), CancellationToken.None);

        var note = _invoices.Invoices.Added.Single();
        Assert.Equal((1.1m, InvoiceExchangeRateSources.Service, new DateOnly(2026, 6, 10)), (note.ExchangeRate, note.ExchangeRateSource, note.ExchangeRateDate));
    }

    [Fact]
    public async Task CreditNote_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreditHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task DebitNote_IsAStandardInvoiceDueThirtyDaysAfterItsDate()
    {
        var original = AddOriginal();
        original.SetPaymentDetails(null, "MP05", "TP02");

        var dto = await DebitHandler().Handle(Debit(original.Id, 1m, 40m), CancellationToken.None);

        var note = _invoices.Invoices.Added.Single();
        Assert.Equal(note.Id, dto.Id);
        Assert.Equal((InvoiceTypes.Standard, original.Id, SalesFixtures.Today.AddDays(30), "MP05", "TP02"), (note.InvoiceType, note.RelatedInvoiceId, note.DueDate, note.PaymentMethod, note.PaymentTerms));
        Assert.Equal(InvoiceStatuses.Posted, note.Status);
        _invoices.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, original.Id, "debit_note_issued", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DebitNote_UsesTheDueDateAndTheNotesSent()
    {
        var original = AddOriginal();
        var due = new DateOnly(2026, 12, 31);

        _ = await DebitHandler().Handle(Debit(original.Id, 1m, 40m) with { DueDate = Set<DateOnly?>(due), Notes = Set<string?>("Late fee") }, CancellationToken.None);

        var note = _invoices.Invoices.Added.Single();
        Assert.Equal((due, "Late fee"), (note.DueDate, note.Notes));
    }

    [Fact]
    public async Task DebitNote_OnAnInvoiceThatIsNotPosted_IsRefused()
    {
        var draft = _invoices.AddInvoice();

        await Assert.ThrowsAsync<RequestValidationException>(() => DebitHandler().Handle(Debit(draft.Id, 1m, 40m), CancellationToken.None));
    }

    [Fact]
    public async Task DebitNote_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => DebitHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Issuer_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Issuer().IssueAsync(null!, CancellationToken.None));

    private static Optional<T> Set<T>(T value) => new(value);

    private static IssueCreditNoteCommand Credit(Guid original, decimal quantity, decimal price) => new()
    {
        OriginalInvoiceId = Set<Guid?>(original),
        Items = Set<IReadOnlyList<InvoiceLineInput>?>([InvoiceHarness.Line(quantity, price, 22m)]),
    };

    private static IssueDebitNoteCommand Debit(Guid original, decimal quantity, decimal price) => new()
    {
        OriginalInvoiceId = Set<Guid?>(original),
        Items = Set<IReadOnlyList<InvoiceLineInput>?>([InvoiceHarness.Line(quantity, price, 22m)]),
    };

    private Invoice AddOriginal() => _invoices.AddInvoice(posted: true, gross: 122m, tax: 22m);

    private CorrectiveNoteIssuer Issuer() => new(_invoices.Invoices, _invoices.Issuer, _invoices.Sales.Events.Object, _invoices.Declarations);

    private IssueCreditNoteCommandHandler CreditHandler() => new(Issuer(), _invoices.Assembler, _invoices.Sales.UnitOfWork.Object);

    private IssueDebitNoteCommandHandler DebitHandler() => new(Issuer(), _invoices.Assembler, _invoices.Sales.UnitOfWork.Object);
}
