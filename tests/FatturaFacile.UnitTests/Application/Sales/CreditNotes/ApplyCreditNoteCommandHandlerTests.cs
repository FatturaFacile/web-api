// <copyright file="ApplyCreditNoteCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.CreditNotes;

public sealed class ApplyCreditNoteCommandHandlerTests
{
    private readonly InvoiceHarness _invoices = new();
    private readonly InMemoryRepository<InvoiceCreditApplication> _applications = new();
    private readonly Guid _customer = Guid.NewGuid();

    [Fact]
    public async Task Apply_RecordsTheApplicationAndCountsItAsCollected()
    {
        var note = AddCreditNote(gross: 100m);
        var target = AddTarget(gross: 122m);

        var dto = await Handler().Handle(Apply(note.Id, target.Id, 50m), CancellationToken.None);

        var application = Assert.Single(_applications.Added);
        Assert.Equal((note.Id, target.Id, 50m, SalesFixtures.Today, _invoices.UserId), (application.CreditNoteId, application.TargetInvoiceId, application.AppliedAmount, application.ApplicationDate, application.AppliedBy));
        Assert.Equal(target.TenantId, application.TenantId);
        Assert.Equal((application.Id, 50m, InvoiceStatuses.PartiallyPaid), (dto.ApplicationId, dto.AppliedAmount, dto.TargetInvoiceStatus));
        Assert.Equal((50m, InvoiceStatuses.PartiallyPaid), (target.TotalPaid, target.PaymentStatus));
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _invoices.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, target.Id, "credit_note_applied", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _invoices.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.CreditNote, note.Id, "applied", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Apply_SettlesTheInvoiceWhenTheCreditCoversIt()
    {
        var note = AddCreditNote(gross: 200m);
        var target = AddTarget(gross: 122m);

        var dto = await Handler().Handle(Apply(note.Id, target.Id, 122m), CancellationToken.None);

        Assert.Equal(InvoiceStatuses.Paid, dto.TargetInvoiceStatus);
    }

    [Fact]
    public async Task Apply_RefusesMoreThanTheUnappliedPartOfTheCreditNote()
    {
        var note = AddCreditNote(gross: 100m);
        var target = AddTarget(gross: 500m);
        _applications.Items.Add(new InvoiceCreditApplication(note.Id, target.Id, 80m, SalesFixtures.Today));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Apply(note.Id, target.Id, 30m), CancellationToken.None));

        Assert.Contains(ApplyCreditNoteCommandHandler.AmountField, error.Errors.Keys);
    }

    [Fact]
    public async Task Apply_RefusesMoreThanTheOutstandingBalanceOfTheInvoice()
    {
        var note = AddCreditNote(gross: 500m);
        var target = AddTarget(gross: 122m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Apply(note.Id, target.Id, 123m), CancellationToken.None));

        Assert.Contains(ApplyCreditNoteCommandHandler.AmountField, error.Errors.Keys);
        Assert.Empty(_applications.Added);
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("proforma")]
    [InlineData("credit_note")]
    [InlineData("other_customer")]
    public async Task Apply_RefusesATargetThatCannotTakeTheCredit(string kind)
    {
        var note = AddCreditNote(gross: 100m);
        var target = kind switch
        {
            "draft" => _invoices.AddInvoice(contact: _customer),
            "proforma" => _invoices.AddInvoice(type: InvoiceTypes.Proforma, contact: _customer),
            "credit_note" => _invoices.AddInvoice(type: InvoiceTypes.CreditNote, posted: true, contact: _customer),
            _ => _invoices.AddInvoice(posted: true, contact: Guid.NewGuid()),
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Apply(note.Id, target.Id, 10m), CancellationToken.None));

        Assert.Contains(ApplyCreditNoteCommandHandler.TargetField, error.Errors.Keys);
    }

    [Fact]
    public async Task Apply_RefusesATargetInAnotherCurrency()
    {
        var note = AddCreditNote(gross: 100m);
        var target = new Invoice(_customer, "INV-2026-0099", InvoiceTypes.Standard, SalesFixtures.Today, "CHF");
        target.AssignTenant(_invoices.Sales.TenantId);
        target.SetTotals(100m, 0m, 100m, 0m, 100m);
        target.Issue(SalesFixtures.Now, by: null);
        _invoices.Invoices.Items.Add(target);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Apply(note.Id, target.Id, 10m), CancellationToken.None));

        Assert.Contains(ApplyCreditNoteCommandHandler.TargetField, error.Errors.Keys);
    }

    [Theory]
    [InlineData("standard")]
    [InlineData("draft_credit")]
    public async Task Apply_RefusesADocumentThatIsNotAPostedCreditNote(string kind)
    {
        var target = AddTarget(gross: 122m);
        var document = string.Equals(kind, "standard", StringComparison.Ordinal)
            ? AddTarget(gross: 100m)
            : _invoices.AddInvoice(type: InvoiceTypes.CreditNote, contact: _customer);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Apply(document.Id, target.Id, 10m), CancellationToken.None));

        Assert.Contains(ApplyCreditNoteCommandHandler.CreditNoteField, error.Errors.Keys);
    }

    [Fact]
    public async Task Apply_UnknownCreditNoteOrTarget_IsNotFound()
    {
        var note = AddCreditNote(gross: 100m);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(Apply(Guid.NewGuid(), Guid.NewGuid(), 1m), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(Apply(note.Id, Guid.NewGuid(), 1m), CancellationToken.None));
    }

    [Fact]
    public async Task Apply_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static ApplyCreditNoteCommand Apply(Guid note, Guid target, decimal amount) => new(note)
    {
        TargetInvoiceId = new Optional<Guid?>(target),
        Amount = new Optional<decimal?>(amount),
    };

    private Invoice AddCreditNote(decimal gross) =>
        _invoices.AddInvoice("CN-2026-0001", InvoiceTypes.CreditNote, posted: true, contact: _customer, gross: gross, tax: 0m);

    private Invoice AddTarget(decimal gross) =>
        _invoices.AddInvoice("INV-2026-0002", posted: true, contact: _customer, gross: gross, tax: 0m);

    private ApplyCreditNoteCommandHandler Handler() => new(
        _invoices.Invoices,
        _applications,
        _invoices.Sales.Events.Object,
        _invoices.Sales.Calendar.Object,
        _invoices.CurrentUser.Object,
        _invoices.Sales.UnitOfWork.Object);
}
