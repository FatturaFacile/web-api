// <copyright file="QuoteSignatureLinkHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Cpq;

public sealed class QuoteSignatureLinkHandlersTests
{
    private readonly CpqHarness _cpq = new();

    private CreateQuoteSignatureLinkCommandHandler Creator => new(_cpq.Sales.Quotes, _cpq.Signatures, _cpq.Links, _cpq.Sales.Events.Object, _cpq.Sales.Clock.Object, _cpq.Sales.UnitOfWork.Object);

    private RevokeQuoteSignatureLinkCommandHandler Revoker => new(_cpq.Sales.Quotes, _cpq.Signatures, _cpq.Sales.Clock.Object, _cpq.Sales.UnitOfWork.Object);

    private VerifyQuoteSignatureQueryHandler Verifier => new(_cpq.Sales.Quotes, _cpq.Signatures, _cpq.Sales.Lines);

    [Fact]
    public async Task Create_StoresOnlyTheHashOfTheTokenAndRecordsTheEvent()
    {
        var quote = _cpq.Sales.AddQuote();

        var link = await Creator.Handle(new CreateQuoteSignatureLinkCommand(quote.Id, "de", 24), CancellationToken.None);

        var stored = Assert.Single(_cpq.Signatures.Added);
        Assert.Equal(64, link.Token.Length);
        Assert.Equal(QuoteSignatureToken.Hash(link.Token), stored.TokenHash);
        Assert.NotEqual(link.Token, stored.TokenHash);
        Assert.Equal(("de", QuoteSignatureStatuses.Pending, SalesFixtures.Now.AddHours(24)), (link.Request.Locale, link.Request.Status, link.Request.ExpiresAt));
        Assert.Equal(_cpq.Sales.TenantId, stored.TenantId);
        Assert.Equal("/quote-signature/" + link.Token, link.Path);
        Assert.Equal(string.Empty, link.Url);
        _cpq.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "signature_link_created", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _cpq.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_UsesTheDefaultValidityAndLanguage()
    {
        var quote = _cpq.Sales.AddQuote(status: QuoteStatus.Approved);

        var link = await Creator.Handle(new CreateQuoteSignatureLinkCommand(quote.Id, "xx", null), CancellationToken.None);

        Assert.Equal("it", link.Request.Locale);
        Assert.Equal(SalesFixtures.Now.AddHours(QuoteSignatureLinks.DefaultValidityHours), link.Request.ExpiresAt);
    }

    [Fact]
    public async Task Create_RefusesAnUnknownLockedOrNotSignableQuote()
    {
        var accepted = _cpq.Sales.AddQuote("QT-1", QuoteStatus.Accepted);
        var rejected = _cpq.Sales.AddQuote("QT-2", QuoteStatus.Rejected);
        var pending = _cpq.Sales.AddQuote("QT-3", QuoteStatus.PendingApproval);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Creator.Handle(new CreateQuoteSignatureLinkCommand(Guid.NewGuid(), "it", null), CancellationToken.None));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Creator.Handle(new CreateQuoteSignatureLinkCommand(accepted.Id, "it", null), CancellationToken.None));
        var notSignable = await Assert.ThrowsAsync<RequestValidationException>(() => Creator.Handle(new CreateQuoteSignatureLinkCommand(rejected.Id, "it", null), CancellationToken.None));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Creator.Handle(new CreateQuoteSignatureLinkCommand(pending.Id, "it", null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Creator.Handle(null!, CancellationToken.None));

        Assert.Equal("This quote can no longer be signed.", notSignable.Errors["quote"][0]);
        Assert.Empty(_cpq.Signatures.Added);
    }

    [Fact]
    public async Task Create_IsRefusedWhileTheQuoteNeedsAnApprovalItHasNot()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, discount: 30m);
        _ = _cpq.AddTier(1, maxLine: 10m);

        var refused = await Assert.ThrowsAsync<RequestValidationException>(() => Creator.Handle(new CreateQuoteSignatureLinkCommand(quote.Id, "it", null), CancellationToken.None));
        _ = _cpq.AddApproval(quote, 1, approved: true);
        var allowed = await Creator.Handle(new CreateQuoteSignatureLinkCommand(quote.Id, "it", null), CancellationToken.None);

        Assert.Equal("The quote needs an internal approval before it can go to the customer.", refused.Errors["quote"][0]);
        Assert.NotNull(allowed.Token);
    }

    [Fact]
    public async Task List_ReturnsTheLinksOfTheQuoteNewestFirst()
    {
        var quote = _cpq.Sales.AddQuote();
        var other = _cpq.Sales.AddQuote("QT-2");
        var older = _cpq.AddLink(quote, "a");
        var newer = _cpq.AddLink(quote, "b");
        _ = _cpq.AddLink(other, "c");
        older.StampCreated(SalesFixtures.Now.AddHours(-2), by: null);
        newer.StampCreated(SalesFixtures.Now.AddHours(-1), by: null);
        var handler = new ListQuoteSignatureRequestsQueryHandler(_cpq.Sales.Quotes, _cpq.Signatures);

        var result = await handler.Handle(new ListQuoteSignatureRequestsQuery(quote.Id), CancellationToken.None);

        Assert.Equal([newer.Id, older.Id], result.Select(r => r.Id));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ListQuoteSignatureRequestsQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Revoke_ClosesAPendingLinkAndLeavesTheOthersAlone()
    {
        var quote = _cpq.Sales.AddQuote();
        var pending = _cpq.AddLink(quote, "a");
        var signed = _cpq.AddLink(quote, "b");
        signed.MarkSigned(new QuoteSignatureEvidence("Jane", "CEO", null, "typed", "Jane", null, null, null, "hash"), SalesFixtures.Now);

        var revoked = await Revoker.Handle(new RevokeQuoteSignatureLinkCommand(quote.Id, pending.Id), CancellationToken.None);
        var untouched = await Revoker.Handle(new RevokeQuoteSignatureLinkCommand(quote.Id, signed.Id), CancellationToken.None);

        Assert.Equal(QuoteSignatureStatuses.Revoked, revoked.Status);
        Assert.Equal(QuoteSignatureStatuses.SignedOnline, untouched.Status);
        Assert.Equal(2, _cpq.Signatures.Updated.Count);
    }

    [Fact]
    public async Task Revoke_RefusesUnknownLockedAndForeignRequests()
    {
        var quote = _cpq.Sales.AddQuote();
        var other = _cpq.Sales.AddQuote("QT-2");
        var foreign = _cpq.AddLink(other, "x");
        var locked = _cpq.Sales.AddQuote("QT-3", QuoteStatus.Accepted);
        var lockedLink = _cpq.AddLink(locked, "y");

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Revoker.Handle(new RevokeQuoteSignatureLinkCommand(Guid.NewGuid(), foreign.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Revoker.Handle(new RevokeQuoteSignatureLinkCommand(quote.Id, Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Revoker.Handle(new RevokeQuoteSignatureLinkCommand(quote.Id, foreign.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Revoker.Handle(new RevokeQuoteSignatureLinkCommand(locked.Id, lockedLink.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Revoker.Handle(null!, CancellationToken.None));
        Assert.True(foreign.IsPending);
    }

    [Fact]
    public async Task Verify_ComparesTheStoredHashWithTheQuoteAsItIsNow()
    {
        var quote = _cpq.Sales.AddQuote();
        var line = _cpq.AddLine(quote, unitPrice: 10m);
        var link = _cpq.AddLink(quote);
        var hash = QuotePayloadHasher.Hash(quote, [line]);
        link.MarkSigned(new QuoteSignatureEvidence("Jane", "CEO", null, "typed", "Jane", null, null, null, hash), SalesFixtures.Now);

        var intact = await Verifier.Handle(new VerifyQuoteSignatureQuery(quote.Id, link.Id), CancellationToken.None);
        quote.SetTotals(1m, 0m, 1m, 0m, 1m);
        var changed = await Verifier.Handle(new VerifyQuoteSignatureQuery(quote.Id, link.Id), CancellationToken.None);

        Assert.True(intact.Valid);
        Assert.Equal(hash, intact.ExpectedHash);
        Assert.Equal(hash, intact.ActualHash);
        Assert.False(changed.Valid);
        Assert.NotEqual(hash, changed.ActualHash);
    }

    [Fact]
    public async Task Verify_IsFalseForALinkThatWasNotSignedAndRefusesUnknownRecords()
    {
        var quote = _cpq.Sales.AddQuote();
        var pending = _cpq.AddLink(quote);

        var result = await Verifier.Handle(new VerifyQuoteSignatureQuery(quote.Id, pending.Id), CancellationToken.None);

        Assert.False(result.Valid);
        Assert.Null(result.ExpectedHash);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Verifier.Handle(new VerifyQuoteSignatureQuery(Guid.NewGuid(), pending.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Verifier.Handle(new VerifyQuoteSignatureQuery(quote.Id, Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Verifier.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task CreateValidator_RequiresASupportedLocaleAndABoundedValidity()
    {
        var validator = new CreateQuoteSignatureLinkCommandValidator();

        var missing = await validator.ValidateAsync(new CreateQuoteSignatureLinkCommand(Guid.NewGuid(), null, null));
        var unsupported = await validator.ValidateAsync(new CreateQuoteSignatureLinkCommand(Guid.NewGuid(), "es", null));
        var low = await validator.ValidateAsync(new CreateQuoteSignatureLinkCommand(Guid.NewGuid(), "it", 0));
        var high = await validator.ValidateAsync(new CreateQuoteSignatureLinkCommand(Guid.NewGuid(), "it", 2161));
        var valid = await validator.ValidateAsync(new CreateQuoteSignatureLinkCommand(Guid.NewGuid(), "fr", 2160));

        Assert.Equal("The locale field is required.", Assert.Single(missing.Errors).ErrorMessage);
        Assert.Equal("The selected locale is invalid.", Assert.Single(unsupported.Errors).ErrorMessage);
        Assert.Equal("validity_hours", Assert.Single(low.Errors).PropertyName);
        Assert.Equal("validity_hours", Assert.Single(high.Errors).PropertyName);
        Assert.True(valid.IsValid);
    }

    [Fact]
    public void Dto_ReadsTheSelectedOptionalLines()
    {
        var quote = _cpq.Sales.AddQuote();
        var link = _cpq.AddLink(quote);
        var line = Guid.NewGuid();
        link.MarkSigned(new QuoteSignatureEvidence("Jane", "CEO", null, "typed", "Jane", $"[\"{line}\"]", null, null, "hash"), SalesFixtures.Now);

        var signed = QuoteSignatureRequestDto.From(link);
        var empty = QuoteSignatureRequestDto.From(_cpq.AddLink(quote, "z"));

        Assert.Equal([line], signed.SelectedOptionalItemIds);
        Assert.Empty(empty.SelectedOptionalItemIds);
        Assert.Throws<ArgumentNullException>(() => QuoteSignatureRequestDto.From(null!));
    }
}
