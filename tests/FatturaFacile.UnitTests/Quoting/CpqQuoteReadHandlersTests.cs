// <copyright file="CpqQuoteReadHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Compare;
using FatturaFacile.Application.Quoting.Documents;
using FatturaFacile.Application.Quoting.Quotes;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class CpqQuoteReadHandlersTests
{
    private readonly QuotingHarness _harness = new();

    [Fact]
    public async Task Get_ReturnsTheRevisionWithItsRelations()
    {
        var quote = _harness.AddQuote();
        _ = _harness.AddSection(quote, "Hardware");
        _ = _harness.AddLine(quote, "Server", quantity: 2m, price: 100m, cost: 60m);
        _ = await _harness.Audit.RecordAsync(quote, "created", "user", ipAddress: null, payload: null, CancellationToken.None);
        var handler = new GetCpqQuoteQueryHandler(_harness.Quotes, _harness.Sections, _harness.Lines, _harness.Events, _harness.Envelopes, _harness.Comments);

        var dto = await handler.Handle(new GetCpqQuoteQuery(quote.Id), CancellationToken.None);

        Assert.Equal(quote.Id, dto.Id);
        Assert.Single(dto.Sections!);
        Assert.Single(dto.Lines!);
        Assert.Equal("created", Assert.Single(dto.AuditEvents!).Event);
        Assert.Empty(dto.SignatureEnvelopes!);
        Assert.Empty(dto.Comments!);
    }

    [Fact]
    public async Task Get_UnknownQuote_IsNotFound()
    {
        var handler = new GetCpqQuoteQueryHandler(_harness.Quotes, _harness.Sections, _harness.Lines, _harness.Events, _harness.Envelopes, _harness.Comments);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetCpqQuoteQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(QuotingErrors.QuoteNotFound, error.Code);
    }

    [Fact]
    public async Task List_FiltersAndPages()
    {
        var contact = Guid.NewGuid();
        var first = _harness.AddQuote(sequence: 1);
        var second = _harness.AddQuote(sequence: 2);
        var third = _harness.AddQuote(sequence: 3);
        first.SetHeader(first.ToHeader() with { ContactId = contact, ValidUntil = new DateOnly(2026, 7, 1) });
        second.SetHeader(second.ToHeader() with { SalesRepId = contact });
        third.RequestApproval();
        var handler = new ListCpqQuotesQueryHandler(_harness.Quotes, new FakeQueryExecutor());

        var all = await handler.Handle(new ListCpqQuotesQuery(null, null, null, null, 25, null), CancellationToken.None);
        var byContact = await handler.Handle(new ListCpqQuotesQuery(null, contact.ToString(), null, null, 25, null), CancellationToken.None);
        var byRep = await handler.Handle(new ListCpqQuotesQuery(null, null, contact.ToString(), null, 25, null), CancellationToken.None);
        var byStatus = await handler.Handle(new ListCpqQuotesQuery("pending_approval", null, null, null, 25, null), CancellationToken.None);
        var byRoot = await handler.Handle(new ListCpqQuotesQuery(null, null, null, null, 25, first.Id.ToString()), CancellationToken.None);
        var expiring = await handler.Handle(new ListCpqQuotesQuery(null, null, null, "2026-07-31", 25, null), CancellationToken.None);
        var badDate = await handler.Handle(new ListCpqQuotesQuery(null, null, null, "tomorrow", 25, null), CancellationToken.None);
        var badId = await handler.Handle(new ListCpqQuotesQuery(null, "not-a-guid", null, null, 25, null), CancellationToken.None);
        var paged = await handler.Handle(new ListCpqQuotesQuery(null, null, null, null, 1000, null, Page: 0), CancellationToken.None);

        Assert.Equal(3, all.Total);
        Assert.Equal([first.Id], byContact.Items.Select(q => q.Id));
        Assert.Equal([second.Id], byRep.Items.Select(q => q.Id));
        Assert.Equal([third.Id], byStatus.Items.Select(q => q.Id));
        Assert.Equal([first.Id], byRoot.Items.Select(q => q.Id));
        Assert.Equal([first.Id], expiring.Items.Select(q => q.Id));
        Assert.Equal(0, badDate.Total);
        Assert.Equal(0, badId.Total);
        Assert.Equal((100, 1), (paged.PerPage, paged.CurrentPage));
    }

    [Fact]
    public async Task Compare_DiffsTheLiveAndTheFrozenRevision()
    {
        var first = _harness.AddQuote(sequence: 1);
        var line = _harness.AddLine(first, "Server", quantity: 2m, price: 100m, cost: 60m);
        var second = _harness.AddQuote(sequence: 2);
        second.StartRevision(first.Id, first.Id, 2);
        var changed = _harness.AddLine(second, "Server", quantity: 2m, price: 120m, cost: 60m);
        changed.SetOrigin(line.Id);
        var handler = new CompareCpqQuotesQueryHandler(_harness.Quotes, _harness.Sections, _harness.Lines);

        var live = await handler.Handle(new CompareCpqQuotesQuery(first.Id, second.Id), CancellationToken.None);
        var snapshot = QuoteSnapshotBuilder.Build(second, [], [changed]);
        second.Issue(QuoteJson.Write(snapshot), QuoteJson.Hash(snapshot), new DateOnly(2026, 7, 15), new string('b', 64), pinHash: null, QuotingHarness.Now.AddDays(30), QuotingHarness.Now);
        var frozen = await handler.Handle(new CompareCpqQuotesQuery(first.Id, second.Id), CancellationToken.None);

        Assert.Equal(first.QuoteNumber, live.From);
        Assert.Single(live.Lines.Modified);
        Assert.Equal("200.00", live.Totals["net"].From);
        Assert.Equal("240.00", live.Totals["net"].To);
        Assert.Equal(live.Lines.Modified.Count, frozen.Lines.Modified.Count);
    }

    [Fact]
    public async Task Compare_RefusesUnrelatedQuotes_AndUnknownOnes()
    {
        var first = _harness.AddQuote(sequence: 1);
        var other = _harness.AddQuote(sequence: 2);
        var handler = new CompareCpqQuotesQueryHandler(_harness.Quotes, _harness.Sections, _harness.Lines);

        var different = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new CompareCpqQuotesQuery(first.Id, other.Id), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new CompareCpqQuotesQuery(first.Id, Guid.NewGuid()), CancellationToken.None));
        var missingFirst = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new CompareCpqQuotesQuery(Guid.NewGuid(), first.Id), CancellationToken.None));

        Assert.Equal(QuotingErrors.DifferentQuotes, different.Code);
        Assert.Equal(QuotingErrors.QuoteNotFound, missing.Code);
        Assert.Equal(QuotingErrors.QuoteNotFound, missingFirst.Code);
    }

    [Fact]
    public async Task Document_ServesTheProposalAndTheCertificate()
    {
        var quote = _harness.AddQuote();
        quote.StoreSignedDocument("p/proposal.pdf", new string('a', 64));
        quote.StoreAuditCertificate("p/certificate.pdf", new string('b', 64));
        var store = new Mock<IQuoteDocumentStore>();
        store.Setup(s => s.ReadAsync("p/proposal.pdf", It.IsAny<CancellationToken>())).ReturnsAsync(Bytes(1, 2, 3));
        store.Setup(s => s.ReadAsync("p/certificate.pdf", It.IsAny<CancellationToken>())).ReturnsAsync(Bytes(4, 5));
        var handler = new GetCpqQuoteDocumentQueryHandler(_harness.Quotes, store.Object);

        var proposal = await handler.Handle(new GetCpqQuoteDocumentQuery(quote.Id, "proposal"), CancellationToken.None);
        var certificate = await handler.Handle(new GetCpqQuoteDocumentQuery(quote.Id, "certificate"), CancellationToken.None);

        Assert.Equal(Bytes(1, 2, 3), proposal.Content.ToArray());
        Assert.Equal(("application/pdf", quote.QuoteNumber + "-proposal.pdf"), (proposal.ContentType, proposal.FileName));
        Assert.Equal(Bytes(4, 5), certificate.Content.ToArray());
    }

    [Fact]
    public async Task Document_UnknownKindMissingPathOrMissingFile_IsNotFound()
    {
        var quote = _harness.AddQuote();
        var stored = _harness.AddQuote(sequence: 2);
        stored.StoreSignedDocument("p/gone.pdf", new string('a', 64));
        var store = new Mock<IQuoteDocumentStore>();
        store.Setup(s => s.ReadAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        var handler = new GetCpqQuoteDocumentQueryHandler(_harness.Quotes, store.Object);

        var kind = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetCpqQuoteDocumentQuery(quote.Id, "other"), CancellationToken.None));
        var path = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetCpqQuoteDocumentQuery(quote.Id, "proposal"), CancellationToken.None));
        var file = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetCpqQuoteDocumentQuery(stored.Id, "proposal"), CancellationToken.None));
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetCpqQuoteDocumentQuery(Guid.NewGuid(), "proposal"), CancellationToken.None));

        Assert.All([kind, path, file], error => Assert.Equal(QuotingErrors.DocumentNotFound, error.Code));
        Assert.Equal(QuotingErrors.QuoteNotFound, unknown.Code);
    }

    private static byte[] Bytes(params byte[] values) => values;
}
