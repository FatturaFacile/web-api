// <copyright file="QuoteHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Quotes;

public sealed class QuoteHandlersTests
{
    private readonly SalesHarness _sales = new();

    [Fact]
    public async Task Save_Create_NumbersTheQuoteStoresItsLinesAndRecordsTheEvent()
    {
        var contact = _sales.AddContact("Acme");
        var command = new SaveQuoteCommand
        {
            ContactId = Set<Guid?>(contact.Id),
            Date = Set<DateOnly?>(new DateOnly(2026, 3, 1)),
            Currency = Set<string?>("CHF"),
            ValidUntil = Set<DateOnly?>(new DateOnly(2026, 4, 1)),
            Notes = Set<string?>("note"),
            CustomText = Set<string?>("text"),
            RevisionNotes = Set<string?>("rev"),
            AllowOptionalSelection = Set<bool?>(true),
            Status = Set<string?>(QuoteStatus.Sent),
            Items = Set<IReadOnlyList<QuoteLineInput>?>([SalesFixtures.Line(quantity: 2m, unitPrice: 10m, taxRate: 0m)]),
        };

        var dto = await _sales.SaveHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_sales.Quotes.Added);
        Assert.Equal("QT-2026-0001", stored.QuoteNumber);
        Assert.Equal(QuoteStatus.Sent, stored.Status);
        Assert.Equal("CHF", stored.Currency);
        Assert.Equal(20m, stored.TotalNet);
        Assert.Equal(("note", "text", "rev", true), (stored.Notes, stored.CustomText, stored.RevisionNotes, stored.AllowOptionalSelection));
        Assert.Equal(stored.Id, dto.Id);
        Assert.Single(dto.Items!);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, stored.Id, "created", null, It.IsAny<CancellationToken>()), Times.Once);
        _sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_Create_WithoutAStatusStaysInDraft()
    {
        var contact = _sales.AddContact("Acme");
        var command = new SaveQuoteCommand
        {
            ContactId = Set<Guid?>(contact.Id),
            Date = Set<DateOnly?>(new DateOnly(2026, 3, 1)),
            Currency = Set<string?>("EUR"),
            Items = Set<IReadOnlyList<QuoteLineInput>?>([SalesFixtures.Line()]),
        };

        var dto = await _sales.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(QuoteStatus.Draft, dto.Status);
    }

    [Fact]
    public async Task Save_Update_ChangesOnlyTheSuppliedFields()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Sent);
        _ = _sales.AddItem(quote, "Old");
        var other = _sales.AddContact("Other");
        var command = new SaveQuoteCommand(quote.Id)
        {
            ContactId = Set<Guid?>(other.Id),
            Notes = Set<string?>("only notes"),
        };

        _ = await _sales.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(other.Id, quote.ContactId);
        Assert.Equal("only notes", quote.Notes);
        Assert.Equal(QuoteStatus.Sent, quote.Status);
        Assert.Single(_sales.Items.Items);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "updated", null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_Update_ReplacesTheLinesAndAppliesTheHeader()
    {
        var quote = _sales.AddQuote();
        _ = _sales.AddItem(quote, "Old");
        var command = new SaveQuoteCommand(quote.Id)
        {
            Date = Set<DateOnly?>(new DateOnly(2026, 7, 1)),
            Currency = Set<string?>("USD"),
            ValidUntil = Set<DateOnly?>(null),
            CustomText = Set<string?>("t"),
            RevisionNotes = Set<string?>("r"),
            AllowOptionalSelection = Set<bool?>(null),
            Items = Set<IReadOnlyList<QuoteLineInput>?>([SalesFixtures.Line(taxRate: 0m, description: "New")]),
        };

        _ = await _sales.SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal(["New"], _sales.Items.Items.Select(i => i.Description));
        Assert.Equal((new DateOnly(2026, 7, 1), "USD", null, "t", "r", false), (quote.Date, quote.Currency, quote.ValidUntil, quote.CustomText, quote.RevisionNotes, quote.AllowOptionalSelection));
        Assert.Equal(100m, quote.TotalNet);
    }

    [Fact]
    public async Task Save_Update_ChangesTheStatusAlongTheTransitionTable()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Sent);

        var dto = await _sales.SaveHandler().Handle(new SaveQuoteCommand(quote.Id) { Status = Set<string?>(QuoteStatus.Rejected) }, CancellationToken.None);

        Assert.Equal(QuoteStatus.Rejected, dto.Status);
    }

    [Fact]
    public async Task Save_Update_AcceptingWithinValidityIsAllowed()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Sent, validUntil: SalesFixtures.Today);

        var dto = await _sales.SaveHandler().Handle(new SaveQuoteCommand(quote.Id) { Status = Set<string?>(QuoteStatus.Accepted) }, CancellationToken.None);

        Assert.Equal(QuoteStatus.Accepted, dto.Status);
    }

    [Fact]
    public async Task Save_Update_AcceptingPastValidityIsRefused()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Sent, validUntil: SalesFixtures.Today.AddDays(-1));

        var error = await Assert.ThrowsAsync<RequestValidationException>(
            () => _sales.SaveHandler().Handle(new SaveQuoteCommand(quote.Id) { Status = Set<string?>(QuoteStatus.Accepted) }, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("quote"));
        Assert.Equal(QuoteStatus.Sent, quote.Status);
    }

    [Fact]
    public async Task Save_Update_RefusesAnInvalidTransition()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Rejected);

        var error = await Assert.ThrowsAsync<RequestValidationException>(
            () => _sales.SaveHandler().Handle(new SaveQuoteCommand(quote.Id) { Status = Set<string?>(QuoteStatus.Accepted) }, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("status"));
    }

    [Fact]
    public async Task Save_Update_OfALockedQuoteIsForbidden()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Accepted);

        await Assert.ThrowsAsync<ForbiddenAccessException>(
            () => _sales.SaveHandler().Handle(new SaveQuoteCommand(quote.Id) { Notes = Set<string?>("x") }, CancellationToken.None));
    }

    [Fact]
    public async Task Save_Update_ReplacingTheLinesOfAClosedQuoteIsRefused()
    {
        var quote = _sales.AddQuote(status: QuoteStatus.Rejected);
        var command = new SaveQuoteCommand(quote.Id) { Items = Set<IReadOnlyList<QuoteLineInput>?>([SalesFixtures.Line()]) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _sales.SaveHandler().Handle(command, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("items"));
    }

    [Fact]
    public async Task Save_Update_OfAnUnknownQuoteIsNotFound()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(
            () => _sales.SaveHandler().Handle(new SaveQuoteCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _sales.SaveHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_ReturnsTheAssembledQuote()
    {
        var quote = _sales.AddQuote();
        _ = _sales.AddItem(quote);
        var handler = new GetQuoteQueryHandler(_sales.Quotes, _sales.Assembler);

        var dto = await handler.Handle(new GetQuoteQuery(quote.Id), CancellationToken.None);

        Assert.Equal(quote.Id, dto.Id);
        Assert.Single(dto.Items!);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetQuoteQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesAnEditableQuote()
    {
        var quote = _sales.AddQuote();
        var handler = new DeleteQuoteCommandHandler(_sales.Quotes, _sales.UnitOfWork.Object);

        var result = await handler.Handle(new DeleteQuoteCommand(quote.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Empty(_sales.Quotes.Items);
        _sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_RefusesLockedQuotesAndUnknownIds()
    {
        var locked = _sales.AddQuote(status: QuoteStatus.Accepted);
        var handler = new DeleteQuoteCommandHandler(_sales.Quotes, _sales.UnitOfWork.Object);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new DeleteQuoteCommand(locked.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteQuoteCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Expire_MovesOnlyOverdueOpenQuotesToExpired()
    {
        var overdueSent = _sales.AddQuote("QT-1", QuoteStatus.Sent, SalesFixtures.Today.AddDays(-1));
        var overdueDraft = _sales.AddQuote("QT-2", QuoteStatus.Draft, SalesFixtures.Today.AddDays(-5));
        var dueToday = _sales.AddQuote("QT-3", QuoteStatus.Sent, SalesFixtures.Today);
        var unlimited = _sales.AddQuote("QT-4", QuoteStatus.Sent);
        var accepted = _sales.AddQuote("QT-5", QuoteStatus.Accepted, SalesFixtures.Today.AddDays(-9));
        var handler = new ExpireQuotesCommandHandler(_sales.Quotes, _sales.Calendar.Object, _sales.Events.Object, _sales.UnitOfWork.Object);

        var result = await handler.Handle(new ExpireQuotesCommand(), CancellationToken.None);

        Assert.Equal(2, result.Expired);
        Assert.Equal(QuoteStatus.Expired, overdueSent.Status);
        Assert.Equal(QuoteStatus.Expired, overdueDraft.Status);
        Assert.Equal(QuoteStatus.Sent, dueToday.Status);
        Assert.Equal(QuoteStatus.Sent, unlimited.Status);
        Assert.Equal(QuoteStatus.Accepted, accepted.Status);
        _sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, It.IsAny<Guid>(), "expired", null, It.IsAny<CancellationToken>()), Times.Exactly(2));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static Optional<T> Set<T>(T value) => new(value);
}
