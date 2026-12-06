// <copyright file="DeliveryNoteHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services every delivery note test needs, on top of the sales order harness.
/// </summary>
public sealed class DeliveryNoteHarness
{
    private int _sequenceNumber;

    public DeliveryNoteHarness()
    {
        Sales.Calendar.Setup(c => c.NowAsync(It.IsAny<CancellationToken>())).ReturnsAsync(LocalNow);
        Sales.Sequence
            .Setup(s => s.NextAsync(DocumentTypes.DeliveryNote, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns((string _, int year, CancellationToken _) =>
            {
                _sequenceNumber++;
                var label = $"DDT-{year.ToString(CultureInfo.InvariantCulture)}-{_sequenceNumber.ToString("D4", CultureInfo.InvariantCulture)}";
                return Task.FromResult(new DocumentNumber(label, _sequenceNumber, year));
            });
        NoteLines = new DeliveryNoteLineStore(NoteItems, Sales.Tenants.Object);
        Registrar = new DeliveryNoteRegistrar(Notes, Sales.Sequence.Object);
        Dispatcher = new DeliveryNoteDispatcher(Sales.Calendar.Object, Sales.Clock.Object);
        Assembler = new DeliveryNoteAssembler(NoteItems, Sales.Contacts, TestMapper.Create());
        Shipper = new SalesOrderShipper(Sales.Lines, Sales.Items, Registrar, NoteLines, Dispatcher, Sales.Calendar.Object, Sales.Events.Object);
    }

    public static DateTime LocalNow { get; } = new(2026, 6, 15, 12, 0, 0, DateTimeKind.Unspecified);

    public SalesOrderHarness Sales { get; } = new();

    public InMemoryRepository<DeliveryNote> Notes { get; } = new();

    public InMemoryRepository<DeliveryNoteItem> NoteItems { get; } = new();

    public DeliveryNoteLineStore NoteLines { get; }

    public DeliveryNoteRegistrar Registrar { get; }

    public DeliveryNoteDispatcher Dispatcher { get; }

    public DeliveryNoteAssembler Assembler { get; }

    public SalesOrderShipper Shipper { get; }

    public DeliveryNote AddNote(string number = "DDT-2026-0001", string status = DeliveryNoteStatus.Draft, Guid? contact = null, Guid? order = null, DateOnly? date = null, bool showPrices = false)
    {
        var note = new DeliveryNote(contact ?? Guid.NewGuid(), number, date ?? SalesFixtures.Today);
        if (order is { } orderId)
        {
            note.LinkOrder(orderId);
        }

        note.SetShowPrices(showPrices);
        if (string.Equals(status, DeliveryNoteStatus.Issued, StringComparison.Ordinal))
        {
            note.Issue(SalesFixtures.Now, LocalNow);
        }
        else if (!string.Equals(status, DeliveryNoteStatus.Draft, StringComparison.Ordinal))
        {
            note.ChangeStatus(status);
        }

        note.AssignTenant(Sales.TenantId);
        note.StampCreated(SalesFixtures.Now, by: null);
        Notes.Items.Add(note);
        return note;
    }

    public DeliveryNoteItem AddNoteItem(DeliveryNote note, string description = "Line", int position = 0, decimal quantity = 1m, decimal unitPrice = 100m, decimal taxRate = 22m, Guid? orderItem = null)
    {
        var item = new DeliveryNoteItem(note.Id, description, quantity, unitPrice, taxRate);
        item.AssignTenant(note.TenantId);
        item.SetPosition(position);
        item.SetReferences(orderItem, null);
        NoteItems.Items.Add(item);
        return item;
    }

    public SalesOrder ConfirmedOrderWithLines(params decimal[] quantities)
    {
        var order = Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        for (var index = 0; index < quantities.Length; index++)
        {
            _ = Sales.AddItem(order, "Line " + index.ToString(CultureInfo.InvariantCulture), index, quantities[index], unitPrice: 10m, taxRate: 22m);
        }

        return order;
    }
}
