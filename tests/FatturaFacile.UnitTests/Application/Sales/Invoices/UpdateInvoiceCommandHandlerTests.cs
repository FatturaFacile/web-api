// <copyright file="UpdateInvoiceCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class UpdateInvoiceCommandHandlerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Update_ChangesTheSuppliedFieldsOnly()
    {
        var invoice = _invoices.AddInvoice();
        invoice.SetNotes("old");

        var dto = await Handler().Handle(
            new UpdateInvoiceCommand(invoice.Id)
            {
                DueDate = Set<DateOnly?>(SalesFixtures.Today.AddDays(10)),
                Notes = Set<string?>("new"),
                Locale = Set<string?>("de-CH"),
            },
            CancellationToken.None);

        Assert.Equal((SalesFixtures.Today.AddDays(10), "new", "de-CH"), (dto.DueDate, dto.Notes, dto.Locale));
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_WithoutFieldsKeepsTheInvoice()
    {
        var invoice = _invoices.AddInvoice();
        invoice.SetNotes("keep");

        var dto = await Handler().Handle(new UpdateInvoiceCommand(invoice.Id), CancellationToken.None);

        Assert.Equal("keep", dto.Notes);
        Assert.Null(dto.DueDate);
    }

    [Fact]
    public async Task Update_ClearsTheDueDateWhenNull()
    {
        var invoice = _invoices.AddInvoice();
        invoice.SetDueDate(SalesFixtures.Today.AddDays(5));

        var dto = await Handler().Handle(new UpdateInvoiceCommand(invoice.Id) { DueDate = Set<DateOnly?>(null) }, CancellationToken.None);

        Assert.Null(dto.DueDate);
    }

    [Fact]
    public async Task Update_APaidInvoiceIsForbidden()
    {
        var invoice = _invoices.AddInvoice();
        invoice.ApplyCollected(invoice.AmountDue);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new UpdateInvoiceCommand(invoice.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Update_TheDueDateOfAnIssuedInvoiceOrBeforeTheDocumentDateIsRejected()
    {
        var posted = _invoices.AddInvoice(posted: true);
        var draft = _invoices.AddInvoice("INV-2");

        await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(new UpdateInvoiceCommand(posted.Id) { DueDate = Set<DateOnly?>(SalesFixtures.Today) }, CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(new UpdateInvoiceCommand(draft.Id) { DueDate = Set<DateOnly?>(SalesFixtures.Today.AddDays(-1)) }, CancellationToken.None));
    }

    [Fact]
    public async Task Update_UnknownInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new UpdateInvoiceCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Update_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static Optional<T> Set<T>(T value) => new(value);

    private UpdateInvoiceCommandHandler Handler() => new(_invoices.Invoices, _invoices.Assembler, _invoices.Sales.UnitOfWork.Object);
}
