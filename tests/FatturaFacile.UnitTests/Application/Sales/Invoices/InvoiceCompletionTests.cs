// <copyright file="InvoiceCompletionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceCompletionTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Complete_RecordsTheSourceEventSavesAndAssembles()
    {
        var invoice = _invoices.AddInvoice();
        var source = Guid.NewGuid();

        var dto = await _invoices.Completion.CompleteAsync(invoice, "invoiced_from_order", source, CancellationToken.None);

        Assert.Equal(invoice.Id, dto.Id);
        _invoices.Sales.Events.Verify(
            e => e.RecordAsync(
                DocumentTypes.Invoice,
                invoice.Id,
                "invoiced_from_order",
                It.Is<IReadOnlyDictionary<string, object?>?>(d => d != null && Equals(d["source_id"], source)),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Complete_InvalidArguments_Throw()
    {
        var invoice = _invoices.AddInvoice();

        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Completion.CompleteAsync(null!, "x", Guid.NewGuid(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Completion.CompleteAsync(invoice, null!, Guid.NewGuid(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => _invoices.Completion.CompleteAsync(invoice, " ", Guid.NewGuid(), CancellationToken.None));
    }
}
