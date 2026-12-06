// <copyright file="PassiveInvoiceAssemblerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.SupplierInvoices;

public sealed class PassiveInvoiceAssemblerTests
{
    private readonly PassiveInvoicesHarness _harness = new();

    [Fact]
    public async Task Assemble_MapsTheDocumentAndNamesTheSupplier()
    {
        var supplier = _harness.AddSupplier("Fornitore SRL");
        var invoice = _harness.AddInvoice(supplier.Id, "F-9", total: 200m, net: 163.93m, tax: 36.07m);
        invoice.SetTerms(new DateOnly(2026, 7, 1), 1.1m);

        var dto = await _harness.Assembler.AssembleAsync(invoice, CancellationToken.None);

        Assert.Equal("F-9", dto.InvoiceNumber);
        Assert.Equal(200m, dto.TotalAmount);
        Assert.Equal(new DateOnly(2026, 7, 1), dto.DueDate);
        Assert.Equal(1.1m, dto.ExchangeRate);
        Assert.Equal("Fornitore SRL", dto.SupplierName);
    }

    [Fact]
    public async Task Assemble_WithoutTheSupplierLeavesTheNameEmpty()
    {
        var invoice = _harness.AddInvoice();

        var dto = await _harness.Assembler.AssembleAsync(invoice, CancellationToken.None);

        Assert.Null(dto.SupplierName);
    }

    [Fact]
    public async Task Assemble_NullInvoice_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Assembler.AssembleAsync(null!, CancellationToken.None));

    [Fact]
    public void NameOf_PrefersTheDisplayNameAndIgnoresMissingOrBlankOnes()
    {
        var company = CrmFixtures.Contact("Acme");
        var blank = new Contact(ContactTypes.Supplier, "IT");

        Assert.Equal("Acme", PassiveInvoiceAssembler.NameOf(company));
        Assert.Null(PassiveInvoiceAssembler.NameOf(blank));
        Assert.Null(PassiveInvoiceAssembler.NameOf(null));
    }
}
