// <copyright file="InvoiceAssemblerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceAssemblerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Assemble_AddsTheContactSummaryAndTheOrderedLines()
    {
        var contact = _invoices.Sales.AddContact("Acme");
        var invoice = _invoices.AddInvoice(contact: contact.Id);
        _ = _invoices.AddInvoiceItem(invoice, "B", 1);
        _ = _invoices.AddInvoiceItem(invoice, "A", 0);

        var dto = await _invoices.Assembler.AssembleAsync(invoice, CancellationToken.None);

        Assert.Equal(invoice.Id, dto.Id);
        Assert.Equal("Acme", dto.Contact!.Name);
        Assert.Equal(["A", "B"], dto.Items!.Select(i => i.Description));
    }

    [Fact]
    public async Task Assemble_WithoutAContactOmitsTheSummary()
    {
        var dto = await _invoices.Assembler.AssembleAsync(_invoices.AddInvoice(), CancellationToken.None);

        Assert.Null(dto.Contact);
        Assert.Empty(dto.Items!);
    }

    [Fact]
    public void Summarize_NullContact_IsNull() =>
        Assert.Null(InvoiceAssembler.Summarize(null));

    [Fact]
    public async Task Assemble_NullArguments_Throw()
    {
        var invoice = _invoices.AddInvoice();

        Assert.Throws<ArgumentNullException>(() => _invoices.Assembler.Assemble(null!, [], null));
        Assert.Throws<ArgumentNullException>(() => _invoices.Assembler.Assemble(invoice, null!, null));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Assembler.AssembleAsync(null!, CancellationToken.None));
    }
}
