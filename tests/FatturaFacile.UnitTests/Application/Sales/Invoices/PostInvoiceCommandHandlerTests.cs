// <copyright file="PostInvoiceCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class PostInvoiceCommandHandlerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Post_IssuesTheDraftAndRecordsIt()
    {
        var invoice = _invoices.AddInvoice();

        var dto = await _invoices.PostHandler().Handle(new PostInvoiceCommand(invoice.Id), CancellationToken.None);

        Assert.Equal((invoice.Id, InvoiceStatuses.Posted), (dto.Id, dto.Status));
        Assert.Equal((1m, InvoiceExchangeRateSources.AccountingCurrency), (invoice.ExchangeRate, invoice.ExchangeRateSource));
        Assert.Equal((DeliveryNoteHarness.LocalNow, _invoices.UserId), (invoice.PostedAt, invoice.PostedBy));
        _invoices.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, invoice.Id, "posted", null, It.IsAny<CancellationToken>()), Times.Once);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _invoices.Academy.Verify(a => a.PublishAsync(AcademyErpEvents.InvoicePosted, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Post_AnApprovedInvoiceIsPostedAndItsInstallmentsAreScheduled()
    {
        var term = _invoices.AddPaymentTerm(30, endOfMonth: false, (50m, 10), (50m, 20));
        var invoice = _invoices.AddInvoice(gross: 100m, tax: 0m);
        invoice.SetPaymentDetails(term.Id, null, null);
        invoice.Approve();

        var dto = await _invoices.PostHandler().Handle(new PostInvoiceCommand(invoice.Id), CancellationToken.None);

        Assert.Equal(InvoiceStatuses.Posted, dto.Status);
        Assert.Equal([50m, 50m], _invoices.InvoiceInstallments.Added.Select(r => r.Amount));
    }

    [Fact]
    public async Task Post_ADraftWithADeclarationConsumesIt()
    {
        var invoice = _invoices.AddInvoice(gross: 100m, tax: 0m);
        var declaration = _invoices.AddDeclaration(invoice.ContactId);
        invoice.LinkDeclaration(declaration.Id);

        _ = await _invoices.PostHandler().Handle(new PostInvoiceCommand(invoice.Id), CancellationToken.None);

        Assert.Equal(100m, declaration.ConsumedAmount);
    }

    [Fact]
    public async Task Post_AnInvoiceAlreadyPostedIsReturnedUntouched()
    {
        var invoice = _invoices.AddInvoice(posted: true);

        var dto = await _invoices.PostHandler().Handle(new PostInvoiceCommand(invoice.Id), CancellationToken.None);

        Assert.Equal((invoice.Id, InvoiceStatuses.Posted), (dto.Id, dto.Status));
        Assert.Null(invoice.PostedBy);
        _invoices.Sales.Events.Verify(e => e.RecordAsync(It.IsAny<string>(), It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Never);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Post_AProformaCannotBePosted()
    {
        var proforma = _invoices.AddInvoice(type: InvoiceTypes.Proforma);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.PostHandler().Handle(new PostInvoiceCommand(proforma.Id), CancellationToken.None));

        Assert.Equal(PostInvoiceCommandHandler.ProformaNotPostableCode, error.Code);
        Assert.Equal(InvoiceStatuses.Draft, proforma.Status);
    }

    [Fact]
    public async Task Post_WithoutTheExchangeRateTheInvoiceStaysADraft()
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-9", InvoiceTypes.Standard, SalesFixtures.Today, "CHF");
        invoice.AssignTenant(_invoices.Sales.TenantId);
        _invoices.Invoices.Items.Add(invoice);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.PostHandler().Handle(new PostInvoiceCommand(invoice.Id), CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
        Assert.Equal(InvoiceStatuses.Draft, invoice.Status);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Post_UnknownInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _invoices.PostHandler().Handle(new PostInvoiceCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Post_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.PostHandler().Handle(null!, CancellationToken.None));
}
