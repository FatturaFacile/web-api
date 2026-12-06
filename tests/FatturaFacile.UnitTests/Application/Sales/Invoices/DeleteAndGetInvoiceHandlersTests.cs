// <copyright file="DeleteAndGetInvoiceHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class DeleteAndGetInvoiceHandlersTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Delete_RemovesADraftAndSaves()
    {
        var invoice = _invoices.AddInvoice(type: InvoiceTypes.Proforma);

        var deleted = await DeleteHandler().Handle(new DeleteInvoiceCommand(invoice.Id), CancellationToken.None);

        Assert.True(deleted);
        Assert.Empty(_invoices.Invoices.Items);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_AnIssuedInvoiceIsForbidden()
    {
        var invoice = _invoices.AddInvoice(posted: true);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => DeleteHandler().Handle(new DeleteInvoiceCommand(invoice.Id), CancellationToken.None));
        Assert.Single(_invoices.Invoices.Items);
    }

    [Fact]
    public async Task Delete_UnknownInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => DeleteHandler().Handle(new DeleteInvoiceCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Delete_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => DeleteHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Get_ReturnsTheInvoiceWithContactAndLines()
    {
        var contact = _invoices.Sales.AddContact("Acme");
        var invoice = _invoices.AddInvoice(contact: contact.Id);
        _ = _invoices.AddInvoiceItem(invoice);

        var dto = await GetHandler().Handle(new GetInvoiceQuery(invoice.Id), CancellationToken.None);

        Assert.Equal(invoice.Id, dto.Id);
        Assert.Equal("Acme", dto.Contact!.Name);
        Assert.Single(dto.Items!);
    }

    [Fact]
    public async Task Get_UnknownInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => GetHandler().Handle(new GetInvoiceQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Get_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => GetHandler().Handle(null!, CancellationToken.None));

    private DeleteInvoiceCommandHandler DeleteHandler() => new(_invoices.Invoices, _invoices.Sales.UnitOfWork.Object);

    private GetInvoiceQueryHandler GetHandler() => new(_invoices.Invoices, _invoices.Assembler);
}
