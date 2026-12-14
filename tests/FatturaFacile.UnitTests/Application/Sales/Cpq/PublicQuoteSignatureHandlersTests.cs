// <copyright file="PublicQuoteSignatureHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Cpq;

public sealed class PublicQuoteSignatureHandlersTests
{
    private const string Token = "token-1";

    private readonly CpqHarness _cpq = new();

    private GetPublicQuoteSignatureQueryHandler Viewer => new(_cpq.Links, _cpq.Sales.Quotes, _cpq.Sales.Lines);

    private GetPublicQuoteSignaturePdfQueryHandler PdfHandler => new(_cpq.Links, _cpq.Sales.Quotes, _cpq.Sales.Lines, _cpq.Renderer);

    private RequestPublicQuoteChangesCommandHandler ChangesHandler => new(_cpq.Links, _cpq.Signatures, _cpq.Sales.Events.Object, _cpq.Sales.UnitOfWork.Object);

    private SignQuotePublicCommandHandler Signer => new(
        _cpq.Links,
        _cpq.Sales.Quotes,
        _cpq.Sales.Items,
        _cpq.Signatures,
        _cpq.Sales.Lines,
        _cpq.Sales.Rules,
        _cpq.Renderer,
        _cpq.Sales.Events.Object,
        _cpq.Sales.Clock.Object,
        _cpq.Sales.UnitOfWork.Object);

    [Fact]
    public async Task Show_ReturnsTheQuoteWithoutCostsAndActivatesTheTenantOfTheLink()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, unitPrice: 50m, cost: 20m, snapshot: /*lang=json,strict*/ """{"labels":["Red"]}""");
        _ = _cpq.AddLine(quote, unitPrice: 5m, optional: true, selected: false, position: 1);
        _ = _cpq.AddLink(quote, Token, "fr");

        var page = await Viewer.Handle(new GetPublicQuoteSignatureQuery(Token), CancellationToken.None);

        Assert.Equal("fr", page.Locale);
        Assert.Equal("QT-2026-0001", page.Quote.QuoteNumber);
        Assert.Equal(2, page.Quote.Items.Count);
        Assert.Equal("Red", page.Quote.Items[0].Specs[0].GetString());
        Assert.Equal(JsonValueKind.Array, page.Quote.Items[1].Specs.ValueKind);
        Assert.Equal(0, page.Quote.Items[1].Specs.GetArrayLength());
        Assert.False(page.Quote.Items[1].IsSelected);
        _cpq.Sales.Tenants.Verify(t => t.SetTenant(_cpq.Sales.TenantId), Times.Once);
    }

    [Fact]
    public async Task Show_KeepsTheLabelsOfAnObjectAndIgnoresAnEmptySnapshot()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLine(quote, snapshot: /*lang=json,strict*/ """{"labels":{"Color":"red"}}""", position: 0);
        _ = _cpq.AddLine(quote, snapshot: /*lang=json,strict*/ """{"labels":null}""", position: 1);
        _ = _cpq.AddLine(quote, snapshot: /*lang=json,strict*/ """{"other":1}""", position: 2);
        _ = _cpq.AddLine(quote, snapshot: null, position: 3);
        _ = _cpq.AddLink(quote, Token);

        var page = await Viewer.Handle(new GetPublicQuoteSignatureQuery(Token), CancellationToken.None);

        Assert.Equal(JsonValueKind.Object, page.Quote.Items[0].Specs.ValueKind);
        Assert.All(page.Quote.Items.Skip(1), item => Assert.Equal(0, item.Specs.GetArrayLength()));
    }

    [Fact]
    public async Task Resolve_ExplainsWhyALinkCannotBeUsed()
    {
        var quote = _cpq.Sales.AddQuote();
        var revoked = _cpq.AddLink(quote, "revoked");
        revoked.Revoke(SalesFixtures.Now);
        var signed = _cpq.AddLink(quote, "signed");
        signed.MarkSigned(new QuoteSignatureEvidence("Jane", "CEO", null, "typed", "Jane", null, null, null, "h"), SalesFixtures.Now);
        var changed = _cpq.AddLink(quote, "changed");
        changed.MarkChangesRequested("Change", null, null);
        _ = _cpq.AddLink(quote, "expired", expiresAt: SalesFixtures.Now.AddMinutes(-1));
        _ = _cpq.AddLink(quote, "edge", expiresAt: SalesFixtures.Now);

        Assert.Equal("This signature link is not valid.", await TokenErrorAsync("unknown"));
        Assert.Equal("This signature link is not valid.", await TokenErrorAsync(null));
        Assert.Equal("This signature link has been revoked.", await TokenErrorAsync("revoked"));
        Assert.Equal("This signature link has already been used.", await TokenErrorAsync("signed"));
        Assert.Equal("This signature link has already been used.", await TokenErrorAsync("changed"));
        Assert.Equal("This signature link has expired.", await TokenErrorAsync("expired"));
        Assert.Equal("This signature link has expired.", await TokenErrorAsync("edge"));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Viewer.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Show_FailsWhenTheQuoteBehindTheLinkIsGone()
    {
        _ = _cpq.AddLink(_cpq.Sales.AddQuote(), Token);
        _cpq.Sales.Quotes.Items.Clear();

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Viewer.Handle(new GetPublicQuoteSignatureQuery(Token), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => PdfHandler.Handle(new GetPublicQuoteSignaturePdfQuery(Token, null), CancellationToken.None));
    }

    [Fact]
    public async Task Pdf_UsesTheLanguageOfTheLinkOrTheOneTheCustomerChose()
    {
        var contact = _cpq.Sales.AddContact("Acme");
        var quote = _cpq.Sales.AddQuote(contact: contact.Id);
        _ = _cpq.AddLine(quote, snapshot: /*lang=json,strict*/ """{"labels":["Red"]}""");
        _ = _cpq.AddLink(quote, Token, "de");
        Translate("sales.cpq_pdf.title", LocaleCode.GermanSwitzerland, "Offerte");
        Translate("sales.cpq_pdf.title", LocaleCode.English, "Quote EN");

        var byLink = await PdfHandler.Handle(new GetPublicQuoteSignaturePdfQuery(Token, null), CancellationToken.None);
        var chosen = await PdfHandler.Handle(new GetPublicQuoteSignaturePdfQuery(Token, "en"), CancellationToken.None);
        var unsupported = await PdfHandler.Handle(new GetPublicQuoteSignaturePdfQuery(Token, "xx"), CancellationToken.None);

        Assert.Equal("quote-QT-2026-0001.pdf", byLink.FileName);
        Assert.Contains("Offerte QT-2026-0001", Text(byLink), StringComparison.Ordinal);
        Assert.Contains("Quote EN QT-2026-0001", Text(chosen), StringComparison.Ordinal);
        Assert.Contains("Offerte QT-2026-0001", Text(unsupported), StringComparison.Ordinal);
        Assert.Contains("Acme", Text(byLink), StringComparison.Ordinal);
        await Assert.ThrowsAsync<ArgumentNullException>(() => PdfHandler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task RequestChanges_ClosesTheLinkAndRecordsTheMessage()
    {
        var quote = _cpq.Sales.AddQuote();
        var link = _cpq.AddLink(quote, Token);
        var agent = new string('a', 600);

        var result = await ChangesHandler.Handle(new RequestPublicQuoteChangesCommand(Token, "Lower the price", "10.0.0.1", agent), CancellationToken.None);

        Assert.Equal(QuoteSignatureStatuses.ChangesRequested, result.Status);
        Assert.Equal("Lower the price", link.ChangeRequest);
        Assert.Equal("10.0.0.1", link.IpAddress);
        Assert.Equal(500, link.UserAgent!.Length);
        _cpq.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "changes_requested", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _cpq.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<RequestValidationException>(() => ChangesHandler.Handle(new RequestPublicQuoteChangesCommand(Token, "again", null, null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => ChangesHandler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task RequestChanges_KeepsAShortUserAgent()
    {
        _ = _cpq.AddLink(_cpq.Sales.AddQuote(), Token);

        var result = await ChangesHandler.Handle(new RequestPublicQuoteChangesCommand(Token, "Change", null, "curl"), CancellationToken.None);

        Assert.Equal(QuoteSignatureStatuses.ChangesRequested, result.Status);
        Assert.Null(result.IpAddress);
    }

    [Fact]
    public async Task Sign_WithATypedSignatureAcceptsTheQuoteAndStoresTheAudit()
    {
        var quote = _cpq.Sales.AddQuote();
        var line = _cpq.AddLine(quote, unitPrice: 10m);
        var link = _cpq.AddLink(quote, Token, "en");

        var result = await Signer.Handle(Typed(), CancellationToken.None);

        Assert.Equal(QuoteStatus.Accepted, quote.Status);
        Assert.Equal("Jane Doe", quote.SignedBy);
        Assert.Null(quote.SignatureData);
        Assert.Equal(QuoteSignatureStatuses.SignedOnline, link.Status);
        Assert.Equal("CEO", link.SignerRole);
        Assert.Equal("PO-7", link.PurchaseOrderNumber);
        Assert.Equal("typed", link.SignatureType);
        Assert.Equal("10.0.0.1", link.IpAddress);
        Assert.Equal(QuotePayloadHasher.Hash(quote, [line]), link.PayloadHash);
        Assert.Equal(64, link.PdfHash!.Length);
        Assert.Equal(SalesFixtures.Now, link.SignedAt);
        Assert.Equal(link.PayloadHash, result.PayloadHash);
        Assert.Equal("[]", Json(link.SelectedOptionalItemIds));
        _cpq.Sales.Events.Verify(e => e.RecordAsync(DocumentTypes.Quote, quote.Id, "signed_online", It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _cpq.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Signer.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Sign_WithADrawnSignatureKeepsTheImageOnTheQuote()
    {
        var quote = _cpq.Sales.AddQuote(status: QuoteStatus.Sent);
        _ = _cpq.AddLink(quote, Token);

        _ = await Signer.Handle(Typed() with { SignatureType = "drawn", SignatureData = CpqHarness.PngBase64 }, CancellationToken.None);

        Assert.Equal(CpqHarness.PngBase64, quote.SignatureData);
    }

    [Fact]
    public async Task Sign_RefusesADrawnSignatureThatIsNotAPng()
    {
        var quote = _cpq.Sales.AddQuote();
        _ = _cpq.AddLink(quote, Token);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Signer.Handle(Typed() with { SignatureType = "drawn", SignatureData = "bm90LWEtcG5n" }, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("signature_data"));
        Assert.Equal(QuoteStatus.Draft, quote.Status);
    }

    [Fact]
    public async Task Sign_AppliesTheOptionalLinesTheCustomerChoseAndRecomputesTheTotals()
    {
        var quote = _cpq.Sales.AddQuote();
        quote.SetAllowOptionalSelection(allowed: true);
        _ = _cpq.AddLine(quote, unitPrice: 100m, position: 0);
        var taken = _cpq.AddLine(quote, unitPrice: 50m, optional: true, selected: true, position: 1);
        var wanted = _cpq.AddLine(quote, unitPrice: 30m, optional: true, selected: false, position: 2);
        var link = _cpq.AddLink(quote, Token);

        _ = await Signer.Handle(Typed() with { SelectedOptionalItemIds = [wanted.Id.ToString(), wanted.Id.ToString()] }, CancellationToken.None);

        Assert.False(taken.IsSelected);
        Assert.True(wanted.IsSelected);
        Assert.Equal((130m, 130m, 28.6m, 158.6m), (quote.Subtotal, quote.TotalNet, quote.TotalTax, quote.TotalGross));
        Assert.Equal($"[\"{wanted.Id}\"]", Json(link.SelectedOptionalItemIds));
    }

    [Fact]
    public async Task Sign_KeepsTheSelectionWhenNoneIsSentOrTheQuoteDoesNotAllowIt()
    {
        var quote = _cpq.Sales.AddQuote();
        var taken = _cpq.AddLine(quote, unitPrice: 50m, optional: true, selected: true, position: 0);
        var link = _cpq.AddLink(quote, Token);
        var other = _cpq.AddLink(quote, "other");

        _ = await Signer.Handle(Typed() with { SelectedOptionalItemIds = [Guid.NewGuid().ToString()] }, CancellationToken.None);
        quote = _cpq.Sales.AddQuote("QT-2");
        var kept = _cpq.AddLine(quote, unitPrice: 50m, optional: true, selected: true, position: 0);
        var second = _cpq.AddLink(quote, "second");
        _ = await Signer.Handle(Typed() with { Token = "second", SelectedOptionalItemIds = null }, CancellationToken.None);

        Assert.True(taken.IsSelected);
        Assert.True(kept.IsSelected);
        Assert.Equal($"[\"{taken.Id}\"]", Json(link.SelectedOptionalItemIds));
        Assert.Equal($"[\"{kept.Id}\"]", Json(second.SelectedOptionalItemIds));
        Assert.True(other.IsPending);
    }

    [Fact]
    public async Task Sign_RefusesALineThatIsNotAnOptionalLineOfTheQuote()
    {
        var quote = _cpq.Sales.AddQuote();
        quote.SetAllowOptionalSelection(allowed: true);
        var fixedLine = _cpq.AddLine(quote, position: 0);
        _ = _cpq.AddLink(quote, Token);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Signer.Handle(Typed() with { SelectedOptionalItemIds = [fixedLine.Id.ToString()] }, CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("selected_optional_item_ids"));
        Assert.Equal(QuoteStatus.Draft, quote.Status);
    }

    [Fact]
    public async Task Sign_RefusesAQuoteThatCannotBeSignedNeedsAnApprovalOrIsPastItsValidity()
    {
        var rejected = _cpq.Sales.AddQuote("QT-1", QuoteStatus.Rejected);
        _ = _cpq.AddLink(rejected, "rejected");
        var expired = _cpq.Sales.AddQuote("QT-2", validUntil: SalesFixtures.Today.AddDays(-1));
        _ = _cpq.AddLink(expired, "expired");
        var discounted = _cpq.Sales.AddQuote("QT-3");
        _ = _cpq.AddLine(discounted, discount: 40m);
        _ = _cpq.AddTier(1, maxLine: 10m);
        _ = _cpq.AddLink(discounted, "discounted");

        var notSignable = await Assert.ThrowsAsync<RequestValidationException>(() => Signer.Handle(Typed() with { Token = "rejected" }, CancellationToken.None));
        var past = await Assert.ThrowsAsync<RequestValidationException>(() => Signer.Handle(Typed() with { Token = "expired" }, CancellationToken.None));
        var approval = await Assert.ThrowsAsync<RequestValidationException>(() => Signer.Handle(Typed() with { Token = "discounted" }, CancellationToken.None));

        Assert.True(notSignable.Errors.ContainsKey("quote"));
        Assert.True(past.Errors.ContainsKey("quote"));
        Assert.Contains("approval", approval.Errors["quote"][0], StringComparison.Ordinal);
        Assert.Equal(QuoteStatus.Draft, expired.Status);
    }

    [Fact]
    public async Task Sign_ATrimmedUserAgentIsStored()
    {
        var quote = _cpq.Sales.AddQuote();
        var link = _cpq.AddLink(quote, Token);

        _ = await Signer.Handle(Typed() with { UserAgent = new string('u', 700) }, CancellationToken.None);

        Assert.Equal(500, link.UserAgent!.Length);
    }

    [Fact]
    public async Task SignValidator_ChecksEveryField()
    {
        var validator = new SignQuotePublicCommandValidator();
        var empty = new SignQuotePublicCommand(Token, null, null, null, null, null, null, null, null, null);

        var missing = await validator.ValidateAsync(empty);
        var invalidType = await validator.ValidateAsync(Typed() with { SignatureType = "scribble" });
        var badDrawn = await validator.ValidateAsync(Typed() with { SignatureType = "drawn", SignatureData = "bm90LWEtcG5n" });
        var emptyDrawn = await validator.ValidateAsync(Typed() with { SignatureType = "drawn", SignatureData = null });
        var longTyped = await validator.ValidateAsync(Typed() with { SignatureData = new string('x', 151) });
        var longFields = await validator.ValidateAsync(Typed() with { SignerName = new string('n', 151), SignerRole = new string('r', 151), PurchaseOrderNumber = new string('p', 101) });
        var badIds = await validator.ValidateAsync(Typed() with { SelectedOptionalItemIds = ["nope", Guid.NewGuid().ToString()], AcceptTerms = false });
        var valid = await validator.ValidateAsync(Typed() with { SelectedOptionalItemIds = [Guid.NewGuid().ToString()], PurchaseOrderNumber = null });
        var validDrawn = await validator.ValidateAsync(Typed() with { SignatureType = "drawn", SignatureData = CpqHarness.PngBase64 });

        Assert.Equal(["signer_name", "signer_role", "signature_type", "signature_data", "accept_terms"], missing.Errors.Select(e => e.PropertyName));
        Assert.Equal("The selected signature type is invalid.", invalidType.Errors[0].ErrorMessage);
        Assert.Equal("signature_data", Assert.Single(badDrawn.Errors).PropertyName);
        Assert.Equal("The signature data field is required.", Assert.Single(emptyDrawn.Errors).ErrorMessage);
        Assert.Equal("signature_data", Assert.Single(longTyped.Errors).PropertyName);
        Assert.Equal(["signer_name", "signer_role", "purchase_order_number"], longFields.Errors.Select(e => e.PropertyName));
        Assert.Equal(2, badIds.Errors.Count);
        Assert.True(valid.IsValid);
        Assert.True(validDrawn.IsValid);
    }

    [Fact]
    public async Task ChangesValidator_RequiresABoundedMessage()
    {
        var validator = new RequestPublicQuoteChangesCommandValidator();

        var missing = await validator.ValidateAsync(new RequestPublicQuoteChangesCommand(Token, null, null, null));
        var tooLong = await validator.ValidateAsync(new RequestPublicQuoteChangesCommand(Token, new string('m', 2001), null, null));
        var valid = await validator.ValidateAsync(new RequestPublicQuoteChangesCommand(Token, "Please", null, null));

        Assert.Equal("The message field is required.", Assert.Single(missing.Errors).ErrorMessage);
        Assert.Equal("message", Assert.Single(tooLong.Errors).PropertyName);
        Assert.True(valid.IsValid);
    }

    [Fact]
    public async Task Renderer_PrintsTheLinesTheTotalsTheNotesAndTheSignatureCertificate()
    {
        var contact = _cpq.Sales.AddContact("Acme");
        var quote = _cpq.Sales.AddQuote(validUntil: new DateOnly(2026, 7, 1), contact: contact.Id);
        quote.SetTexts("Thanks for choosing us", null);
        quote.SetTotals(100m, 0m, 100m, 22m, 122m);
        var lines = new[]
        {
            _cpq.AddLine(quote, unitPrice: 100m, snapshot: /*lang=json,strict*/ """{"labels":["Red","Large"]}""", position: 0),
            _cpq.AddLine(quote, unitPrice: 10m, optional: true, selected: false, snapshot: /*lang=json,strict*/ """{"labels":{"Color":"blue"}}""", position: 1),
            _cpq.AddLine(quote, unitPrice: 10m, optional: true, selected: true, snapshot: /*lang=json,strict*/ """{"labels":5}""", position: 2),
        };
        var link = _cpq.AddLink(quote, Token);
        link.MarkSigned(new QuoteSignatureEvidence("Jane Doe", "CEO", "PO-7", "typed", "Jane", null, "10.0.0.1", null, "abc123"), SalesFixtures.Now);

        var withDetails = await _cpq.Renderer.RenderAsync(quote, lines, "en", showTechnicalDetails: true, link, CancellationToken.None);
        var without = await _cpq.Renderer.RenderAsync(quote, lines, "en", showTechnicalDetails: false, signature: null, CancellationToken.None);
        var text = Text(withDetails);

        Assert.StartsWith("%PDF", text, StringComparison.Ordinal);
        foreach (var expected in new[] { "Quote QT-2026-0001", "Valid until: 2026-07-01", "Customer: Acme", "Specifications: Red", "Specifications: Large", "Specifications: Color: blue", "optional, not selected", "Thanks for choosing us", "Signature certificate", "Signed by: Jane Doe", "Purchase order: PO-7", "Payload SHA-256: abc123", "Total: 122.00 EUR" })
        {
            Assert.Contains(expected, text, StringComparison.Ordinal);
        }

        Assert.DoesNotContain("Specifications", Text(without), StringComparison.Ordinal);
        Assert.DoesNotContain("Signature certificate", Text(without), StringComparison.Ordinal);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _cpq.Renderer.RenderAsync(null!, lines, "en", showTechnicalDetails: true, signature: null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _cpq.Renderer.RenderAsync(quote, null!, "en", showTechnicalDetails: true, signature: null, CancellationToken.None));
    }

    [Fact]
    public async Task Renderer_SkipsTheOptionalPartsThatAreMissing()
    {
        var quote = _cpq.Sales.AddQuote();
        var link = _cpq.AddLink(quote, Token);
        link.MarkSigned(new QuoteSignatureEvidence("Jane", "CEO", null, "typed", "Jane", null, null, null, "h"), SalesFixtures.Now);

        var pdf = await _cpq.Renderer.RenderAsync(quote, [], "de", showTechnicalDetails: true, link, CancellationToken.None);

        Assert.DoesNotContain("Purchase order", Text(pdf), StringComparison.Ordinal);
        Assert.DoesNotContain("Valid until", Text(pdf), StringComparison.Ordinal);
        Assert.DoesNotContain("Notes:", Text(pdf), StringComparison.Ordinal);
    }

    private static string Text(QuotePdfFile file) => Encoding.Latin1.GetString(file.Content.ToArray());

    private static string Json(string? value) => value ?? string.Empty;

    private static SignQuotePublicCommand Typed() => new(
        Token,
        "Jane Doe",
        "CEO",
        "PO-7",
        "typed",
        "Jane Doe",
        null,
        true,
        "10.0.0.1",
        "agent");

    private void Translate(string key, LocaleCode locale, string text) =>
        _cpq.Translator
            .Setup(t => t.TranslateAsync(key, locale, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(text);

    private async Task<string> TokenErrorAsync(string? token)
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Viewer.Handle(new GetPublicQuoteSignatureQuery(token), CancellationToken.None));
        return error.Errors["token"][0];
    }
}
