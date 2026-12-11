// <copyright file="PublicProposalHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class PublicProposalHandlersTests
{
    private readonly QuotingPortalHarness _portal = new();

    private QuotingHarness Quoting => _portal.Quoting;

    [Fact]
    public async Task Show_TheFirstTime_MarksTheProposalViewed_AndShowsNoCostOrMargin()
    {
        var sent = await _portal.SendAsync();

        var view = await Show(sent.Token);
        var again = await Show(sent.Token);

        Assert.Equal(CpqQuoteStatuses.Viewed, sent.Quote.Status);
        Assert.Equal(QuotingHarness.Now, sent.Quote.ViewedAt);
        Assert.Equal(1, Quoting.Events.Added.Count(e => string.Equals(e.EventName, "viewed", StringComparison.Ordinal)));
        var viewed = Quoting.Events.Added.Single(e => string.Equals(e.EventName, "viewed", StringComparison.Ordinal));
        Assert.Equal(("customer", "203.0.113.9"), (viewed.Actor, viewed.IpAddress));
        Assert.Equal(("OFF-2026-00001.01", "Acme SA", "EUR"), (view.QuoteNumber, view.CustomerName, view.Currency));
        Assert.Equal(("230.00", "20.00", "250.00", "250.00"), (view.Totals.Net, view.Totals.Tax, view.Totals.Gross, view.Totals.Payable));
        Assert.Equal(new[] { "Server", "Plan A" }, view.Lines.Where(l => l.Selected).Select(l => l.Description).ToArray());
        Assert.Equal("0.00", view.Lines.Single(l => string.Equals(l.Description, "Support", StringComparison.Ordinal)).Net);
        Assert.Equal(2, view.TaxBreakdown.Count);
        Assert.False(view.HasSignedDocument);
        Assert.Empty(view.Comments);
        Assert.Equal(CpqQuoteStatuses.Viewed, again.Status);
        Assert.DoesNotContain("cost", QuoteJson.Write(view), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("margin", QuoteJson.Write(view), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Show_CarriesTheCommentsTheChoicesAndTheSignedDocumentFlag()
    {
        var sent = await _portal.SendAsync();
        var comment = new CpqComment(sent.Quote.Id, "user", "We can add it.");
        comment.AssignTenant(sent.Quote.TenantId);
        Quoting.Comments.Items.Add(comment);
        _ = await Selections(sent.Token, new Dictionary<string, bool>(StringComparer.Ordinal) { [sent.Optional.Id.ToString()] = true });
        sent.Quote.StoreSignedDocument("signed.pdf", new string('a', 64));

        var view = await Show(sent.Token);

        Assert.True(view.HasSignedDocument);
        Assert.Equal("We can add it.", Assert.Single(view.Comments).Body);
        Assert.True(view.Lines.Single(l => string.Equals(l.Description, "Support", StringComparison.Ordinal)).Selected);
        Assert.Equal(CpqQuoteStatuses.Negotiating, view.Status);
    }

    [Fact]
    public async Task Selections_RepriceTheProposal_Normalise_AndStartTheNegotiation()
    {
        var sent = await _portal.SendAsync();

        var view = await Selections(sent.Token, new Dictionary<string, bool>(StringComparer.Ordinal) { [sent.Optional.Id.ToString()] = true, [sent.PlanB.Id.ToString()] = true });

        Assert.Equal(CpqQuoteStatuses.Negotiating, sent.Quote.Status);
        Assert.Equal(("290.00", "25.00", "315.00"), (view.Totals.Net, view.Totals.Tax, view.Totals.Payable));
        Assert.Equal((290m, 25m, 315m), (sent.Quote.TotalNet, sent.Quote.TotalTax, sent.Quote.TotalGross));
        var stored = QuoteJson.ReadSelections(sent.Quote.CustomerSelections);
        Assert.Equal(3, stored.Count);
        Assert.True(stored[sent.Optional.Id]);
        Assert.True(stored[sent.PlanB.Id]);
        Assert.False(stored[sent.PlanA.Id]);
        Assert.False(stored.ContainsKey(sent.Mandatory.Id));
        var audit = Quoting.Events.Added.Single(e => string.Equals(e.EventName, "option_toggled", StringComparison.Ordinal));
        Assert.Equal("customer", audit.Actor);
        Assert.Contains("315", audit.Payload, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Selections_OnAMandatoryOrUnknownLine_AreRefused()
    {
        var sent = await _portal.SendAsync();

        var mandatory = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Selections(sent.Token, new Dictionary<string, bool>(StringComparer.Ordinal) { [sent.Mandatory.Id.ToString()] = false }));
        var unknown = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Selections(sent.Token, new Dictionary<string, bool>(StringComparer.Ordinal) { [Guid.NewGuid().ToString()] = true }));

        Assert.Equal(QuotingErrors.SelectionLocked, mandatory.Code);
        Assert.Equal(QuotingErrors.SelectionLocked, unknown.Code);
        Assert.Equal(CpqQuoteStatuses.Sent, sent.Quote.Status);
    }

    [Fact]
    public async Task Selections_WithoutAnyChoice_KeepTheDefaults()
    {
        var sent = await _portal.SendAsync();

        var view = await new UpdateCustomerQuoteSelectionsCommandHandler(_portal.Gate, Quoting.Quotes, Quoting.Audit, Quoting.UnitOfWork.Object)
            .Handle(new UpdateCustomerQuoteSelectionsCommand(sent.Token, null, null, null), CancellationToken.None);

        Assert.Equal("250.00", view.Totals.Payable);
    }

    [Fact]
    public async Task Reject_ClosesTheProposalWithTheReason_AndTheLinkStopsWorking()
    {
        var sent = await _portal.SendAsync();
        var handler = new RejectPublicQuoteCommandHandler(_portal.Gate, Quoting.Quotes, Quoting.Audit, Quoting.Clock.Object, Quoting.UnitOfWork.Object);

        var outcome = await handler.Handle(new RejectPublicQuoteCommand(sent.Token, null, "  Too expensive  ", "203.0.113.9"), CancellationToken.None);

        Assert.Equal("rejected", outcome.Status);
        Assert.Equal((CpqQuoteStatuses.Rejected, "Too expensive", QuotingHarness.Now), (sent.Quote.Status, sent.Quote.RejectionReason, sent.Quote.RejectedAt));
        Assert.Null(sent.Quote.PublicTokenHash);
        Assert.Contains(Quoting.Events.Added, e => string.Equals(e.EventName, "rejected", StringComparison.Ordinal) && e.Payload!.Contains("Too expensive", StringComparison.Ordinal));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RejectPublicQuoteCommand(sent.Token, null, "again", null), CancellationToken.None));
    }

    [Fact]
    public async Task Comment_IsStoredOnTheProposal_WithTheNameOfTheCustomerAndTheLine()
    {
        var sent = await _portal.SendAsync();
        var handler = new PostPublicQuoteCommentCommandHandler(_portal.Gate, Quoting.Comments, Quoting.Audit, Quoting.UnitOfWork.Object);

        var named = await handler.Handle(new PostPublicQuoteCommentCommand(sent.Token, null, "Is support included?", sent.Optional.Id, "Jane", "203.0.113.9"), CancellationToken.None);
        var anonymous = await handler.Handle(new PostPublicQuoteCommentCommand(sent.Token, null, "Thanks", null, null, null), CancellationToken.None);

        var stored = Quoting.Comments.Added;
        Assert.Equal(2, stored.Count);
        Assert.Equal((named.Id, "customer", "Jane", sent.Optional.Id), (stored[0].Id, stored[0].AuthorType, stored[0].AuthorName, stored[0].LineId));
        Assert.Equal((anonymous.Id, sent.Quote.TenantId), (stored[1].Id, stored[1].TenantId));
        var audit = Quoting.Events.Added.Where(e => string.Equals(e.EventName, "comment_posted", StringComparison.Ordinal)).ToList();
        Assert.Equal(new[] { "Jane", "customer" }, audit.Select(e => e.Actor).ToArray());
    }

    [Fact]
    public async Task VerifyPin_AnswersTheSession()
    {
        var sent = await _portal.SendAsync(pin: true);

        var session = await new VerifyPublicQuoteAccessCommandHandler(_portal.Gate).Handle(new VerifyPublicQuoteAccessCommand(sent.Token, sent.Pin, "203.0.113.9"), CancellationToken.None);

        Assert.StartsWith("session-", session.Session, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Document_ServesTheSignedFiles_EvenAfterTheLinkExpired_AndAnswers404Otherwise()
    {
        var sent = await _portal.SendAsync();
        var handler = new GetPublicQuoteDocumentQueryHandler(_portal.Gate, _portal.Store);
        sent.Quote.Accept(QuotingHarness.Now, customerSelections: null);
        sent.Quote.StoreSignedDocument("quotes/signed.pdf", new string('a', 64));
        sent.Quote.StoreAuditCertificate("quotes/certificate.pdf", new string('b', 64));
        _portal.Store.Files["quotes/signed.pdf"] = [1, 2, 3];
        _portal.Store.Files["quotes/certificate.pdf"] = [4, 5];
        _portal.Quoting.Clock.SetupGet(c => c.UtcNow).Returns(sent.Quote.PublicExpiresAt!.Value.AddDays(90));

        var proposal = await handler.Handle(new GetPublicQuoteDocumentQuery(sent.Token, null, "proposal"), CancellationToken.None);
        var certificate = await handler.Handle(new GetPublicQuoteDocumentQuery(sent.Token, null, "certificate"), CancellationToken.None);
        var unknownKind = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPublicQuoteDocumentQuery(sent.Token, null, "other"), CancellationToken.None));
        _portal.Store.Files.Remove("quotes/certificate.pdf");
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPublicQuoteDocumentQuery(sent.Token, null, "certificate"), CancellationToken.None));

        Assert.Equal(new byte[] { 1, 2, 3 }, proposal.Content.ToArray());
        Assert.Equal(("OFF-2026-00001.01-proposal.pdf", "application/pdf"), (proposal.FileName, proposal.ContentType));
        Assert.Equal("OFF-2026-00001.01-certificate.pdf", certificate.FileName);
        Assert.Equal(QuotingErrors.DocumentNotFound, unknownKind.Code);
        Assert.Equal(QuotingErrors.DocumentNotFound, missing.Code);
    }

    [Fact]
    public async Task Document_OfAProposalWithoutFiles_IsNotFound()
    {
        var sent = await _portal.SendAsync();
        var handler = new GetPublicQuoteDocumentQueryHandler(_portal.Gate, _portal.Store);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPublicQuoteDocumentQuery(sent.Token, null, "proposal"), CancellationToken.None));
    }

    [Fact]
    public void ViewBuilder_OfAQuoteNeverFrozen_IsAnInvalidLink()
    {
        var draft = Quoting.AddQuote();

        _ = Assert.Throws<EntityNotFoundException>(() => PublicQuoteViewBuilder.Build(draft, new Dictionary<Guid, bool>()));
        _ = Assert.Throws<ArgumentNullException>(() => PublicQuoteViewBuilder.Build(null!, new Dictionary<Guid, bool>()));
        _ = Assert.Throws<ArgumentNullException>(() => PublicQuoteViewBuilder.Build(draft, null!));
    }

    [Fact]
    public async Task Handlers_RefuseANullRequest()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new GetPublicQuoteProposalQueryHandler(_portal.Gate, Quoting.Quotes, Quoting.Comments, Quoting.Audit, Quoting.Clock.Object, Quoting.UnitOfWork.Object).Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new VerifyPublicQuoteAccessCommandHandler(_portal.Gate).Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new UpdateCustomerQuoteSelectionsCommandHandler(_portal.Gate, Quoting.Quotes, Quoting.Audit, Quoting.UnitOfWork.Object).Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new RejectPublicQuoteCommandHandler(_portal.Gate, Quoting.Quotes, Quoting.Audit, Quoting.Clock.Object, Quoting.UnitOfWork.Object).Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new PostPublicQuoteCommentCommandHandler(_portal.Gate, Quoting.Comments, Quoting.Audit, Quoting.UnitOfWork.Object).Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new GetPublicQuoteDocumentQueryHandler(_portal.Gate, _portal.Store).Handle(null!, CancellationToken.None));
    }

    private Task<PublicProposalDto> Show(string token) =>
        new GetPublicQuoteProposalQueryHandler(_portal.Gate, Quoting.Quotes, Quoting.Comments, Quoting.Audit, Quoting.Clock.Object, Quoting.UnitOfWork.Object)
            .Handle(new GetPublicQuoteProposalQuery(token, null, "203.0.113.9"), CancellationToken.None);

    private Task<PublicProposalDto> Selections(string token, IReadOnlyDictionary<string, bool> choices) =>
        new UpdateCustomerQuoteSelectionsCommandHandler(_portal.Gate, Quoting.Quotes, Quoting.Audit, Quoting.UnitOfWork.Object)
            .Handle(new UpdateCustomerQuoteSelectionsCommand(token, null, choices, "203.0.113.9"), CancellationToken.None);
}
