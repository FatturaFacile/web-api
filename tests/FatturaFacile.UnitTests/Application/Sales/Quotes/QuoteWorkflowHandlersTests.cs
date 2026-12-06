// <copyright file="QuoteWorkflowHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Quotes;

public sealed class QuoteWorkflowHandlersTests
{
    private static readonly string PngBase64 = Convert.ToBase64String([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1]);

    private readonly SalesHarness _sales = new();
    private readonly Mock<IQuoteConversionGateway> _gateway = new();

    [Fact]
    public async Task Revise_CopiesTheLinesSupersedesTheSourceAndLinksTheRevision()
    {
        var source = _sales.AddQuote(status: QuoteStatus.Sent);
        _ = _sales.AddItem(source, "A", position: 0, quantity: 2m, unitPrice: 10m, taxRate: 0m);
        _ = _sales.AddItem(source, "B", position: 1, quantity: 1m, unitPrice: 5m, taxRate: 0m);

        var dto = await CreateReviseHandler().Handle(new ReviseQuoteCommand(source.Id), CancellationToken.None);

        var revision = _sales.Quotes.Added.Single();
        Assert.Equal(QuoteStatus.Superseded, source.Status);
        Assert.Equal(revision.Id, dto.Id);
        Assert.Equal(source.Id, revision.RevisionOfQuoteId);
        Assert.Equal(SalesFixtures.Today, revision.Date);
        Assert.Equal(25m, revision.TotalNet);
        Assert.Equal(["A", "B"], _sales.Items.Added.Where(i => i.QuoteId == revision.Id).Select(i => i.Description));
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, source.Id, "superseded", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, revision.Id, "created", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Revise_AppliesTheRequestedChanges()
    {
        var source = _sales.AddQuote(status: QuoteStatus.Draft);
        source.SetTexts("old notes", "old text");
        _ = _sales.AddItem(source, "Old");
        var date = new DateOnly(2027, 1, 10);
        var command = new ReviseQuoteCommand(source.Id)
        {
            Date = Set<DateOnly?>(date),
            ValidUntil = Set<DateOnly?>(date.AddDays(30)),
            Notes = Set<string?>("new notes"),
            RevisionNotes = Set<string?>("why"),
            Items = Set<IReadOnlyList<QuoteLineInput>?>([SalesFixtures.Line(taxRate: 0m, description: "Replaced")]),
        };

        _ = await CreateReviseHandler().Handle(command, CancellationToken.None);

        var revision = _sales.Quotes.Added.Single();
        Assert.Equal(date, revision.Date);
        Assert.Equal(date.AddDays(30), revision.ValidUntil);
        Assert.Equal(("new notes", "old text", "why"), (revision.Notes, revision.CustomText, revision.RevisionNotes));
        Assert.Equal(["Replaced"], _sales.Items.Added.Where(i => i.QuoteId == revision.Id).Select(i => i.Description));
    }

    [Fact]
    public async Task Revise_RefusesClosedAndUnknownQuotes()
    {
        var closed = _sales.AddQuote(status: QuoteStatus.Superseded);
        var handler = CreateReviseHandler();

        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new ReviseQuoteCommand(closed.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ReviseQuoteCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Reviser().ReviseAsync(null!, new ReviseQuoteCommand(Guid.NewGuid()), SalesFixtures.Today, SalesFixtures.Now, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.Reviser().ReviseAsync(closed, null!, SalesFixtures.Today, SalesFixtures.Now, CancellationToken.None));
    }

    [Fact]
    public async Task Sign_StoresTheSignatureAndRecordsTheEvent()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Sent);

        var dto = await CreateSignHandler().Handle(new SignQuoteCommand(quote.Id, "Jane", PngBase64), CancellationToken.None);

        Assert.True(quote.IsSigned);
        Assert.Equal("Jane", quote.SignedBy);
        Assert.Equal(SalesFixtures.Now, quote.SignedAt);
        Assert.Equal("Jane", dto.SignedBy);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "signed", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Sign_RefusesSignedClosedAndUnknownQuotes()
    {
        var signed = _sales.AddQuote("QT-1", QuoteStatus.Sent);
        signed.Sign("Jane", PngBase64, SalesFixtures.Now);
        var closed = _sales.AddQuote("QT-2", QuoteStatus.Rejected);
        var handler = CreateSignHandler();

        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new SignQuoteCommand(signed.Id, "x", PngBase64), CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new SignQuoteCommand(closed.Id, "x", PngBase64), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SignQuoteCommand(Guid.NewGuid(), "x", PngBase64), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ConvertToOrder_DelegatesToTheGatewayWithTheQuoteAndItsLines()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Sent);
        _ = _sales.AddItem(quote);
        var outcome = Outcome();
        _gateway.Setup(g => g.ConvertToOrderAsync(quote, It.Is<IReadOnlyList<QuoteItem>>(i => i.Count == 1), It.IsAny<CancellationToken>())).ReturnsAsync(outcome);

        var result = await new ConvertQuoteToOrderCommandHandler(CreateGuard(), _gateway.Object, _sales.UnitOfWork.Object).Handle(new ConvertQuoteToOrderCommand(quote.Id), CancellationToken.None);

        Assert.Same(outcome, result);
        _sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ConvertToInvoice_DelegatesToTheGateway()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Accepted);
        var outcome = Outcome();
        _gateway.Setup(g => g.CreateInvoiceAsync(quote, It.IsAny<IReadOnlyList<QuoteItem>>(), It.IsAny<CancellationToken>())).ReturnsAsync(outcome);

        var result = await new ConvertQuoteToInvoiceCommandHandler(CreateGuard(), _gateway.Object, _sales.UnitOfWork.Object).Handle(new ConvertQuoteToInvoiceCommand(quote.Id), CancellationToken.None);

        Assert.Same(outcome, result);
    }

    [Fact]
    public async Task ConvertToDeliveryNote_PassesTheTransportDetails()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Approved);
        var outcome = Outcome();
        var transport = new QuoteDeliveryNoteRequest(CarrierName: "DHL");
        _gateway.Setup(g => g.CreateDeliveryNoteAsync(quote, It.IsAny<IReadOnlyList<QuoteItem>>(), transport, It.IsAny<CancellationToken>())).ReturnsAsync(outcome);

        var result = await new ConvertQuoteToDeliveryNoteCommandHandler(CreateGuard(), _gateway.Object, _sales.UnitOfWork.Object).Handle(new ConvertQuoteToDeliveryNoteCommand(quote.Id, transport), CancellationToken.None);

        Assert.Same(outcome, result);
    }

    [Fact]
    public async Task Conversions_RefuseNonConvertibleExpiredAndUnknownQuotes()
    {
        var rejected = _sales.AddQuote("QT-1", QuoteStatus.Rejected);
        var overdue = _sales.AddQuote("QT-2", QuoteStatus.Sent, SalesFixtures.Today.AddDays(-1));
        var order = new ConvertQuoteToOrderCommandHandler(CreateGuard(), _gateway.Object, _sales.UnitOfWork.Object);
        var invoice = new ConvertQuoteToInvoiceCommandHandler(CreateGuard(), _gateway.Object, _sales.UnitOfWork.Object);
        var note = new ConvertQuoteToDeliveryNoteCommandHandler(CreateGuard(), _gateway.Object, _sales.UnitOfWork.Object);

        await Assert.ThrowsAsync<RequestValidationException>(() => order.Handle(new ConvertQuoteToOrderCommand(rejected.Id), CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => invoice.Handle(new ConvertQuoteToInvoiceCommand(overdue.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => note.Handle(new ConvertQuoteToDeliveryNoteCommand(Guid.NewGuid(), new QuoteDeliveryNoteRequest()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => order.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => invoice.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => note.Handle(null!, CancellationToken.None));
        _gateway.VerifyNoOtherCalls();
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static QuoteConversionOutcome Outcome() => new(Guid.NewGuid(), JsonElement.Parse("""{"id":1}"""));

    private QuoteConversionGuard CreateGuard() => new(_sales.Quotes, _sales.Lines, _sales.Rules);

    private ReviseQuoteCommandHandler CreateReviseHandler() =>
        new(_sales.Quotes, _sales.Reviser(), _sales.Calendar.Object, _sales.Clock.Object, _sales.Assembler, _sales.UnitOfWork.Object);

    private SignQuoteCommandHandler CreateSignHandler() =>
        new(_sales.Quotes, _sales.Events.Object, _sales.Clock.Object, _sales.Assembler, _sales.UnitOfWork.Object);
}
