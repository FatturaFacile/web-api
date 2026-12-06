// <copyright file="QuoteToDeliveryNoteConverterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.DeliveryNotes;

public sealed class QuoteToDeliveryNoteConverterTests
{
    private readonly DeliveryNoteHarness _notes = new();

    [Fact]
    public async Task Convert_ShipsEveryQuoteLineAndEndsTheQuoteAccepted()
    {
        var quote = SalesFixtures.Quote(status: QuoteStatus.Sent, contact: Guid.NewGuid(), tenant: _notes.Sales.TenantId);
        quote.SetTexts("Quote notes", null);
        var lines = new[] { SalesFixtures.Item(quote, "Widget", 0, 2m, 50m, 22m), SalesFixtures.Item(quote, "Gadget", 1, 1m, 100m, 10m) };

        var outcome = await CreateConverter().ConvertAsync(quote, lines, new QuoteDeliveryNoteRequest(CarrierName: "DHL", TransportBy: "carrier", ShowPrices: true), CancellationToken.None);

        var note = Assert.Single(_notes.Notes.Added);
        Assert.Equal(note.Id, outcome.DocumentId);
        Assert.Equal(("DDT-2026-0001", quote.ContactId, null, DeliveryNoteStatus.Issued), (note.DdtNumber, note.ContactId, note.SalesOrderId, note.Status));
        Assert.Equal(("Quote notes", "DHL", "carrier", SalesFixtures.Today), (note.Notes, note.CarrierName, note.TransportBy, note.Date));
        Assert.Equal(["Widget", "Gadget"], _notes.NoteItems.Added.Select(i => i.Description));
        Assert.Equal([2m, 1m], _notes.NoteItems.Added.Select(i => i.Quantity));
        Assert.Equal([50m, 100m], _notes.NoteItems.Added.Select(i => i.UnitPrice));
        Assert.All(_notes.NoteItems.Added, i => Assert.Null(i.SalesOrderItemId));
        Assert.Equal(QuoteStatus.Accepted, quote.Status);
        Assert.Equal("DDT-2026-0001", outcome.Document.GetProperty("ddt_number").GetString());
        Assert.False(outcome.Document.TryGetProperty("contact", out _));
        _notes.Sales.Events.Verify(
            e => e.RecordAsync(
                DocumentTypes.Quote,
                quote.Id,
                "converted_to_delivery_note",
                It.Is<IReadOnlyDictionary<string, object?>>(p => Equals(p["delivery_note_id"], note.Id)),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _notes.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Convert_TheTransportNotesWinOverTheNotesOfTheQuote()
    {
        var quote = SalesFixtures.Quote();
        quote.SetTexts("Quote notes", null);

        _ = await CreateConverter().ConvertAsync(quote, [], new QuoteDeliveryNoteRequest(Notes: "Transport notes"), CancellationToken.None);

        Assert.Equal("Transport notes", Assert.Single(_notes.Notes.Added).Notes);
        Assert.Empty(_notes.NoteItems.Added);
    }

    [Fact]
    public async Task Convert_AQuoteThatCannotBeAccepted_IsRefused()
    {
        var quote = SalesFixtures.Quote(status: QuoteStatus.Rejected);

        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => CreateConverter().ConvertAsync(quote, [], new QuoteDeliveryNoteRequest(), CancellationToken.None));
    }

    [Fact]
    public async Task Convert_RejectsNullArguments()
    {
        var converter = CreateConverter();
        var quote = SalesFixtures.Quote();

        await Assert.ThrowsAsync<ArgumentNullException>(() => converter.ConvertAsync(null!, [], new QuoteDeliveryNoteRequest(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => converter.ConvertAsync(quote, null!, new QuoteDeliveryNoteRequest(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => converter.ConvertAsync(quote, [], null!, CancellationToken.None));
    }

    [Fact]
    public void Request_ToTransport_CopiesEveryTransportField()
    {
        var warehouse = Guid.NewGuid();
        var departure = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Unspecified);
        var request = new QuoteDeliveryNoteRequest([1m], warehouse, "Reso", "Box", 2, 3m, 4m, "DHL", "AB", departure, "EXW", "carrier", "Express", "TRK", "Via Roma", true, "Notes");

        var transport = request.ToTransport();

        Assert.Equal(new DeliveryNoteTransport(warehouse, "Reso", "Box", 2, 3m, 4m, "DHL", "AB", departure, "EXW", "carrier", "Express", "TRK", "Via Roma", true, "Notes"), transport);
    }

    private QuoteToDeliveryNoteConverter CreateConverter() =>
        new(_notes.Registrar, _notes.NoteLines, _notes.Dispatcher, _notes.Sales.Calendar.Object, _notes.Sales.Events.Object, _notes.Assembler, _notes.Sales.UnitOfWork.Object);
}
