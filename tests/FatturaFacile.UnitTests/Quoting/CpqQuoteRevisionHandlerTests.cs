// <copyright file="CpqQuoteRevisionHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Revisions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class CpqQuoteRevisionHandlerTests
{
    private readonly QuotingPortalHarness _portal = new();

    private QuotingHarness Quoting => _portal.Quoting;

    [Fact]
    public async Task Revision_ClonesTheHeaderTheSectionsAndTheLines_KeepingTheirLineage()
    {
        var sent = await _portal.SendAsync();
        var section = Quoting.AddSection(sent.Quote, "Hardware");
        sent.Mandatory.Place(section.Id, 0);

        var draft = await Handler().Handle(new CreateCpqQuoteRevisionCommand(sent.Quote.Id), CancellationToken.None);

        var created = Quoting.Quotes.Added.Single();
        Assert.Equal("OFF-2026-00001.02", draft.QuoteNumber);
        Assert.Equal((2, CpqQuoteStatuses.Draft), (draft.Revision, draft.Status));
        Assert.Equal((sent.Quote.Id, sent.Quote.Id), (created.RootQuoteId, created.ParentQuoteId));
        Assert.Equal(("Acme SA", "buyer@acme.test"), (created.CustomerName, created.CustomerEmail));
        Assert.Null(created.ValidUntil);
        Assert.Null(created.PublicTokenHash);
        var newSection = Assert.Single(Quoting.Sections.Added);
        Assert.Equal((section.Id, created.Id), (newSection.OriginId, newSection.QuoteId));
        Assert.Equal(4, Quoting.Lines.Added.Count);
        var cloned = Quoting.Lines.Added.Single(l => l.OriginId == sent.Mandatory.Id);
        Assert.Equal((newSection.Id, 2m, 100m), (cloned.SectionId, cloned.Quantity, cloned.UnitPrice));
        Assert.Equal(CpqSelectionModes.Optional, Quoting.Lines.Added.Single(l => l.OriginId == sent.Optional.Id).SelectionMode);
        Assert.Equal(CpqQuoteStatuses.Sent, sent.Quote.Status);
        var audit = Assert.Single(Quoting.Events.Added, e => e.QuoteId == created.Id);
        Assert.Equal(("revision_created", Quoting.UserId.ToString()), (audit.EventName, audit.Actor));
        Assert.True(created.TotalNet > 0m);
    }

    [Fact]
    public async Task Revision_OfARevisionAlreadyCloned_NamesTheLatestOne()
    {
        var sent = await _portal.SendAsync();
        _ = await Handler().Handle(new CreateCpqQuoteRevisionCommand(sent.Quote.Id), CancellationToken.None);

        var failure = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new CreateCpqQuoteRevisionCommand(sent.Quote.Id), CancellationToken.None));

        Assert.Equal(QuotingErrors.NotLatestRevision, failure.Code);
        Assert.Equal("OFF-2026-00001.02", failure.Parameters["latest_number"]);
    }

    [Theory]
    [InlineData(CpqQuoteStatuses.Draft)]
    [InlineData(CpqQuoteStatuses.Converted)]
    [InlineData(CpqQuoteStatuses.Superseded)]
    public async Task Revision_RefusesAQuoteThatCannotBeRevised(string status)
    {
        var quote = Quoting.AddQuote();
        _ = Quoting.AddLine(quote, "Item", price: 10m);
        if (!string.Equals(status, CpqQuoteStatuses.Draft, StringComparison.Ordinal))
        {
            quote.Issue("{}", "hash", new DateOnly(2026, 7, 1), "token", pinHash: null, QuotingHarness.Now.AddDays(5), QuotingHarness.Now);
            if (string.Equals(status, CpqQuoteStatuses.Converted, StringComparison.Ordinal))
            {
                quote.MarkConvertedToOrder(Guid.NewGuid());
            }
            else
            {
                quote.Supersede();
            }
        }

        var failure = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new CreateCpqQuoteRevisionCommand(quote.Id), CancellationToken.None));

        Assert.Equal(QuotingErrors.RevisionNotAllowed, failure.Code);
        Assert.Equal(status, failure.Parameters["status"]);
    }

    [Fact]
    public async Task Revision_OfARejectedQuote_IsAllowed()
    {
        var sent = await _portal.SendAsync();
        sent.Quote.Reject(QuotingHarness.Now, "later");

        var draft = await Handler().Handle(new CreateCpqQuoteRevisionCommand(sent.Quote.Id), CancellationToken.None);

        Assert.Equal(2, draft.Revision);
    }

    [Fact]
    public async Task Revision_OfAnUnknownQuote_IsNotFound()
    {
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new CreateCpqQuoteRevisionCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));
    }

    private CreateCpqQuoteRevisionCommandHandler Handler() =>
        new(Quoting.Quotes, Quoting.Sections, Quoting.Lines, Quoting.Audit, Quoting.User.Object);
}
