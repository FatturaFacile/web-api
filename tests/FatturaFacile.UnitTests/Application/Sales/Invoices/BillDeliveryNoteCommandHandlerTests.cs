// <copyright file="BillDeliveryNoteCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class BillDeliveryNoteCommandHandlerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Bill_InvoicesTheNoteAndMarksItInvoiced()
    {
        var note = _invoices.AddIssuedNote(Guid.NewGuid());

        var dto = await Handler().Handle(new BillDeliveryNoteCommand(note.Id), CancellationToken.None);

        Assert.Equal((note.Id, 10m), (dto.DeliveryNoteId, dto.TotalNet));
        Assert.Equal(DeliveryNoteStatus.Invoiced, note.Status);
    }

    [Fact]
    public async Task Bill_AppliesTheOverridesOfTheCommand()
    {
        var note = _invoices.AddIssuedNote(Guid.NewGuid());
        var command = new BillDeliveryNoteCommand(note.Id)
        {
            Overrides = new BillingOverrides { Notes = new Optional<string?>("Delivered"), DueDate = new Optional<DateOnly?>(new DateOnly(2026, 9, 1)) },
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        Assert.Equal(("Delivered", new DateOnly(2026, 9, 1)), (dto.Notes, dto.DueDate));
    }

    [Fact]
    public async Task Bill_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private BillDeliveryNoteCommandHandler Handler() => new(_invoices.NoteInvoicer);
}
