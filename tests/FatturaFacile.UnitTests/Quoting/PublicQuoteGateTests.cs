// <copyright file="PublicQuoteGateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class PublicQuoteGateTests
{
    private readonly QuotingPortalHarness _portal = new();

    [Fact]
    public async Task Resolve_OpensTheQuoteBehindTheToken_AndSetsTheCompany()
    {
        var sent = await _portal.SendAsync();

        var quote = await _portal.Gate.ResolveAsync(sent.Token, session: null, allowClosed: false, CancellationToken.None);

        Assert.Same(sent.Quote, quote);
        _portal.Quoting.Tenants.Verify(t => t.SetTenant(sent.Quote.TenantId), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-a-token")]
    public async Task Resolve_AnUnknownToken_NeverSaysWhy(string? token)
    {
        _ = await _portal.SendAsync();

        var failure = await Assert.ThrowsAsync<EntityNotFoundException>(() => _portal.Gate.ResolveAsync(token, session: null, allowClosed: true, CancellationToken.None));

        Assert.Equal(QuotingErrors.ProposalLinkInvalid, failure.Code);
    }

    [Fact]
    public async Task Resolve_AnOpenProposalPastItsExpiry_IsRefused()
    {
        var sent = await _portal.SendAsync();
        _portal.Quoting.Clock.SetupGet(c => c.UtcNow).Returns(sent.Quote.PublicExpiresAt!.Value.AddSeconds(1));

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _portal.Gate.ResolveAsync(sent.Token, session: null, allowClosed: true, CancellationToken.None));
    }

    [Fact]
    public async Task Resolve_AClosedProposal_OnlyOpensForItsDocuments()
    {
        var sent = await _portal.SendAsync();
        sent.Quote.Accept(QuotingHarness.Now, customerSelections: null);
        _portal.Quoting.Clock.SetupGet(c => c.UtcNow).Returns(sent.Quote.PublicExpiresAt!.Value.AddDays(30));

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _portal.Gate.ResolveAsync(sent.Token, session: null, allowClosed: false, CancellationToken.None));
        var accepted = await _portal.Gate.ResolveAsync(sent.Token, session: null, allowClosed: true, CancellationToken.None);
        sent.Quote.MarkConvertedToOrder(Guid.NewGuid());
        var converted = await _portal.Gate.ResolveAsync(sent.Token, session: null, allowClosed: true, CancellationToken.None);

        Assert.Same(sent.Quote, accepted);
        Assert.Same(sent.Quote, converted);
    }

    [Fact]
    public async Task Resolve_ARejectedOrSupersededProposal_IsRefusedEvenForDocuments()
    {
        var rejected = await _portal.SendAsync();
        var token = rejected.Token;
        rejected.Quote.Reject(QuotingHarness.Now, "no");

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _portal.Gate.ResolveAsync(token, session: null, allowClosed: true, CancellationToken.None));

        var superseded = await _portal.SendAsync();
        superseded.Quote.Supersede();
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _portal.Gate.ResolveAsync(superseded.Token, session: null, allowClosed: true, CancellationToken.None));
    }

    [Fact]
    public async Task Resolve_AProposalWithAPin_NeedsTheSessionThePinOpened()
    {
        var sent = await _portal.SendAsync(pin: true);

        var without = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _portal.Gate.ResolveAsync(sent.Token, session: null, allowClosed: false, CancellationToken.None));
        var session = await _portal.Gate.VerifyPinAsync(sent.Token, sent.Pin!, CancellationToken.None);
        var wrong = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _portal.Gate.ResolveAsync(sent.Token, "forged", allowClosed: false, CancellationToken.None));
        var quote = await _portal.Gate.ResolveAsync(sent.Token, session, allowClosed: false, CancellationToken.None);

        Assert.Equal(QuotingErrors.ProposalPinRequired, without.Code);
        Assert.Equal(QuotingErrors.ProposalPinRequired, wrong.Code);
        Assert.Same(sent.Quote, quote);
        Assert.Equal(TimeSpan.FromMinutes(120), _portal.Sessions.LastLifetime);
    }

    [Fact]
    public async Task VerifyPin_AWrongPin_IsCounted_AndTheProposalLocksAfterTooManyOfThem()
    {
        var sent = await _portal.SendAsync(pin: true);

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var wrong = await Assert.ThrowsAsync<RequestValidationException>(() => _portal.Gate.VerifyPinAsync(sent.Token, "000000-x", CancellationToken.None));
            Assert.True(wrong.Errors.ContainsKey("pin"));
        }

        var locked = await Assert.ThrowsAsync<TooManyRequestsException>(() => _portal.Gate.VerifyPinAsync(sent.Token, sent.Pin!, CancellationToken.None));

        Assert.Equal(QuotingErrors.ProposalLocked, locked.Code);
        Assert.Equal(900, locked.RetryAfterSeconds);
        Assert.Equal(TimeSpan.FromMinutes(15), _portal.Sessions.LastWindow);
    }

    [Fact]
    public async Task VerifyPin_TheRightPin_ForgetsTheAttempts()
    {
        var sent = await _portal.SendAsync(pin: true);
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _portal.Gate.VerifyPinAsync(sent.Token, "nope", CancellationToken.None));

        var session = await _portal.Gate.VerifyPinAsync(sent.Token, sent.Pin!, CancellationToken.None);

        Assert.StartsWith("session-", session, StringComparison.Ordinal);
        Assert.Equal(0, await _portal.Sessions.CountFailuresAsync(sent.Quote.Id, CancellationToken.None));
    }

    [Fact]
    public async Task VerifyPin_WithoutAPinOrOnAClosedOrExpiredProposal_IsAnInvalidLink()
    {
        var plain = await _portal.SendAsync();
        var protectedProposal = await _portal.SendAsync(pin: true);
        var expired = await _portal.SendAsync(pin: true);
        var rejected = await _portal.SendAsync(pin: true);
        rejected.Quote.Reject(QuotingHarness.Now, "no");

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _portal.Gate.VerifyPinAsync(plain.Token, "123456", CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _portal.Gate.VerifyPinAsync("unknown", "123456", CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _portal.Gate.VerifyPinAsync(rejected.Token, rejected.Pin!, CancellationToken.None));
        _portal.Quoting.Clock.SetupGet(c => c.UtcNow).Returns(expired.Quote.PublicExpiresAt!.Value.AddHours(1));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _portal.Gate.VerifyPinAsync(protectedProposal.Token, protectedProposal.Pin!, CancellationToken.None));
    }
}
