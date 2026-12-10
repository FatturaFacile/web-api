// <copyright file="CpqQuoteIssueHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quoting.Issuing;
using FatturaFacile.Application.Quoting.Snapshots;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class CpqQuoteIssueHandlerTests
{
    private readonly QuotingHarness _harness = new();

    [Fact]
    public async Task Issue_FreezesTheRevision_AndReturnsTheTokenAndThePinOnce()
    {
        var quote = _harness.AddQuote();
        _ = _harness.AddLine(quote, "Server", quantity: 2m, price: 100m, cost: 60m, tax: 22m);

        var result = await Handler().Handle(new IssueCpqQuoteCommand(quote.Id) { ValidityDays = new Optional<int?>(10), UsePin = new Optional<bool?>(true) }, CancellationToken.None);

        Assert.Equal(CpqQuoteStatuses.Sent, quote.Status);
        Assert.Equal(new DateOnly(2026, 6, 25), quote.ValidUntil);
        Assert.Equal(QuotingHarness.Now, quote.IssuedAt);
        Assert.NotNull(result.PortalToken);
        Assert.Equal(64, result.PortalToken.Length);
        Assert.Equal("https://portal.test/proposals/" + result.PortalToken, result.PortalUrl);
        Assert.Matches("^[0-9]{6}$", result.Pin);
        Assert.Equal("hash:" + result.Pin, quote.PublicPinHash);
        Assert.Equal(FatturaFacile.Application.Sales.Cpq.QuoteSignatureToken.Hash(result.PortalToken), quote.PublicTokenHash);
        Assert.Equal(new DateTime(2026, 6, 25, 23, 59, 59, DateTimeKind.Utc), quote.PublicExpiresAt);
        Assert.Equal(CpqQuoteStatuses.Sent, result.Quote.Status);
        var snapshot = QuoteJson.ReadSnapshot(quote.FrozenSnapshot!);
        Assert.Equal((200m, 244m), (snapshot.Totals.Net, snapshot.Totals.Payable));
        Assert.Equal(QuoteJson.Hash(snapshot), quote.SnapshotHash);
        var audit = Assert.Single(_harness.Events.Added);
        Assert.Equal(("sent", _harness.UserId.ToString(), 1), (audit.EventName, audit.Actor, audit.Sequence));
    }

    [Fact]
    public async Task Issue_WithoutPin_UsesTheDefaultValidity_AndTheDateOfTheQuote()
    {
        var plain = _harness.AddQuote();
        _ = _harness.AddLine(plain, "Item", price: 10m);
        var dated = _harness.AddQuote(sequence: 2);
        dated.SetHeader(dated.ToHeader() with { ValidUntil = new DateOnly(2026, 12, 31) });
        _ = _harness.AddLine(dated, "Item", price: 10m);

        var first = await Handler().Handle(new IssueCpqQuoteCommand(plain.Id), CancellationToken.None);
        var second = await Handler().Handle(new IssueCpqQuoteCommand(dated.Id), CancellationToken.None);

        Assert.Null(first.Pin);
        Assert.Null(plain.PublicPinHash);
        Assert.Equal(new DateOnly(2026, 7, 15), plain.ValidUntil);
        Assert.Equal(new DateOnly(2026, 12, 31), dated.ValidUntil);
        Assert.NotNull(second.PortalToken);
    }

    [Fact]
    public async Task Issue_RefusesAQuoteWithoutLines_AFrozenOneAndAnUnknownOne()
    {
        var empty = _harness.AddQuote();
        var sent = _harness.AddQuote(sequence: 2);
        _ = _harness.AddLine(sent, "Item", price: 1m);
        _ = await Handler().Handle(new IssueCpqQuoteCommand(sent.Id), CancellationToken.None);

        var noLines = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new IssueCpqQuoteCommand(empty.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new IssueCpqQuoteCommand(sent.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new IssueCpqQuoteCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

        Assert.Equal("cpq_quote_without_lines", noLines.Code);
    }

    [Fact]
    public async Task Issue_WithAMarginBelowTheQuoteGuardrail_ParksTheRevisionForApproval()
    {
        var quote = _harness.AddQuote(minMargin: 50m);
        _ = _harness.AddLine(quote, "Server", price: 100m, cost: 80m);

        var result = await Handler().Handle(new IssueCpqQuoteCommand(quote.Id), CancellationToken.None);

        Assert.Equal((CpqQuoteStatuses.PendingApproval, true), (result.Quote.Status, result.Quote.RequiresApproval));
        Assert.Null(result.PortalToken);
        Assert.Null(result.Pin);
        Assert.Null(result.PortalUrl);
        Assert.Null(quote.FrozenSnapshot);
        Assert.Equal("approval_requested", Assert.Single(_harness.Events.Added).EventName);
    }

    [Fact]
    public async Task ApproveAndIssue_OverridesTheQuoteGuardrail()
    {
        var quote = _harness.AddQuote(minMargin: 50m);
        _ = _harness.AddLine(quote, "Server", price: 100m, cost: 80m);
        _ = await Handler().Handle(new IssueCpqQuoteCommand(quote.Id), CancellationToken.None);

        var result = await Handler().Handle(new IssueCpqQuoteCommand(quote.Id, OverrideMarginGuardrail: true), CancellationToken.None);

        Assert.Equal(CpqQuoteStatuses.Sent, quote.Status);
        Assert.NotNull(result.PortalToken);
        Assert.Equal(["approval_requested", "sent"], _harness.Events.Added.Select(e => e.EventName));
        Assert.Contains("\"margin_override\":true", _harness.Events.Added[1].Payload, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Issue_HonoursTheMarginPolicyOfThePricingModule_UntilAnOverrideIsApproved()
    {
        var product = _harness.Pricing.AddProduct(cost: 90m, sale: 100m);
        _ = _harness.Pricing.AddPolicy(MarginScopes.Global, null, 30m);
        var quote = _harness.AddQuote();
        _ = _harness.AddLine(quote, "Server", price: 100m, cost: 90m, productId: product.Id);

        var blocked = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler().Handle(new IssueCpqQuoteCommand(quote.Id), CancellationToken.None));
        _harness.Pricing.Approvals.Items.Add(new MarginOverrideApproval(MarginDocumentTypes.CpqQuote, quote.Id, 10m, 30m, _harness.UserId, QuotingHarness.Now));
        var allowed = await Handler().Handle(new IssueCpqQuoteCommand(quote.Id), CancellationToken.None);

        Assert.Equal("margin_override_required", blocked.Code);
        Assert.Equal(CpqQuoteStatuses.Sent, allowed.Quote.Status);
    }

    [Fact]
    public async Task Issue_SupersedesTheEarlierOpenRevisionsOfTheSameQuote()
    {
        var first = _harness.AddQuote();
        _ = _harness.AddLine(first, "Item", price: 10m);
        _ = await Handler().Handle(new IssueCpqQuoteCommand(first.Id), CancellationToken.None);
        var second = _harness.AddQuote(sequence: 2);
        second.StartRevision(first.RootQuoteId!.Value, first.Id, 2);
        _ = _harness.AddLine(second, "Item", price: 12m);
        var unrelated = _harness.AddQuote(sequence: 3);
        _ = _harness.AddLine(unrelated, "Item", price: 1m);
        _ = await Handler().Handle(new IssueCpqQuoteCommand(unrelated.Id), CancellationToken.None);

        _ = await Handler().Handle(new IssueCpqQuoteCommand(second.Id), CancellationToken.None);

        Assert.Equal(CpqQuoteStatuses.Superseded, first.Status);
        Assert.Null(first.PublicTokenHash);
        Assert.Equal(CpqQuoteStatuses.Sent, unrelated.Status);
        Assert.Equal(CpqQuoteStatuses.Sent, second.Status);
        Assert.Contains(_harness.Events.Added, e => e.QuoteId == first.Id && string.Equals(e.EventName, "superseded", StringComparison.Ordinal));
        Assert.Equal(2, _harness.Events.Added.Count(e => e.QuoteId == first.Id));
    }

    private IssueCpqQuoteCommandHandler Handler() =>
        new(
            _harness.Quotes,
            _harness.Sections,
            _harness.Lines,
            _harness.Audit,
            _harness.Pricing.Documents,
            _harness.Pricing.Guardrail,
            _harness.Hasher.Object,
            _harness.User.Object,
            _harness.Clock.Object,
            _harness.Options,
            _harness.UnitOfWork.Object);
}
