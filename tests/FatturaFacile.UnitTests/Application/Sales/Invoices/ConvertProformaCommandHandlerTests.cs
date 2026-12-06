// <copyright file="ConvertProformaCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class ConvertProformaCommandHandlerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Convert_IssuesAnInvoiceFromTheProformaLines()
    {
        var proforma = _invoices.AddInvoice("PRO-1", InvoiceTypes.Proforma);
        proforma.SetFiscalFlags("CH", splitPayment: true, reverseCharge: false);
        proforma.SetPaymentDetails(null, "MP08", "TP01");
        proforma.SetNotes("proforma notes");
        _ = _invoices.AddInvoiceItem(proforma, "B", 1, quantity: 2m, unitPrice: 10m, taxRate: 8.1m);
        _ = _invoices.AddInvoiceItem(proforma, "A", 0);

        var dto = await _invoices.ConvertProformaHandler().Handle(new ConvertProformaCommand(proforma.Id), CancellationToken.None);

        var invoice = Assert.Single(_invoices.Invoices.Added);
        Assert.Equal(dto.Id, invoice.Id);
        Assert.Equal(InvoiceTypes.Standard, invoice.InvoiceType);
        Assert.Equal(InvoiceStatuses.Posted, invoice.Status);
        Assert.Equal(proforma.Id, invoice.ProformaId);
        Assert.Equal(("CH", true, "MP08", "TP01", "proforma notes"), (invoice.Jurisdiction, invoice.SplitPayment, invoice.PaymentMethod, invoice.PaymentTerms, invoice.Notes));
        Assert.Equal(["A", "B"], _invoices.InvoiceItems.Added.Select(i => i.Description));
        _invoices.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Invoice, invoice.Id, "converted_from_proforma", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Convert_UnknownInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _invoices.ConvertProformaHandler().Handle(new ConvertProformaCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Convert_ANonProformaIsRejected()
    {
        var invoice = _invoices.AddInvoice();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.ConvertProformaHandler().Handle(new ConvertProformaCommand(invoice.Id), CancellationToken.None));

        Assert.Contains("Only proforma invoices can be converted.", error.Errors["invoice"]);
    }

    [Fact]
    public async Task Convert_AProformaAlreadyConvertedIsRejected()
    {
        var proforma = _invoices.AddInvoice("PRO-1", InvoiceTypes.Proforma);
        _invoices.AddInvoice("INV-1").SetSources(null, null, null, proforma.Id, null);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _invoices.ConvertProformaHandler().Handle(new ConvertProformaCommand(proforma.Id), CancellationToken.None));

        Assert.Contains("This proforma has already been converted.", error.Errors["invoice"]);
    }

    [Fact]
    public async Task Convert_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.ConvertProformaHandler().Handle(null!, CancellationToken.None));
}
