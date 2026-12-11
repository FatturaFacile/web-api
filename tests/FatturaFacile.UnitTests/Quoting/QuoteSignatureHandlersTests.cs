// <copyright file="QuoteSignatureHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Conversion;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Signing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class QuoteSignatureHandlersTests
{
    private const string Ip = "203.0.113.9";

    private readonly QuotingPortalHarness _portal = new();

    private QuotingHarness Quoting => _portal.Quoting;

    [Fact]
    public async Task Initiate_OpensTheEnvelope_SendsTheCodeAndRecordsTheConsent()
    {
        var sent = await _portal.SendAsync();

        var step = await Initiate(sent.Token, email: null, channel: null);

        var envelope = Assert.Single(Quoting.Envelopes.Added);
        Assert.Equal(envelope.Id, step.EnvelopeId);
        Assert.Equal((true, "email"), (step.OtpSent, step.Channel));
        Assert.Equal(QuotingHarness.Now.AddMinutes(10), step.ExpiresAt);
        Assert.Equal(("native_otp", CpqSignatureLevels.SesOtp, "Jane Buyer", "Buyer"), (envelope.Provider, envelope.Level, envelope.SignerName, envelope.SignerRole));
        Assert.Equal(("buyer@acme.test", "+41790000000"), (envelope.SignerEmail, envelope.SignerPhone));
        Assert.Equal((true, Ip, "Browser/1.0"), (envelope.ConsentGiven, envelope.SignerIp, envelope.SignerUserAgent));
        Assert.Equal("hash:" + _portal.Sender.LastCode, envelope.OtpHash);
        Assert.Matches("^[0-9]{6}$", _portal.Sender.LastCode);
        Assert.Equal(("email", "buyer@acme.test", sent.Quote.QuoteNumber), (_portal.Sender.Sent[0].Channel, _portal.Sender.Sent[0].Destination, _portal.Sender.Sent[0].QuoteNumber));
        Assert.Equal(new[] { "signature_initiated", "otp_sent" }, Names("signature_initiated", "otp_sent"));
    }

    [Fact]
    public async Task Initiate_BySms_UsesThePhoneOfTheSignerOrOfTheQuote()
    {
        var sent = await _portal.SendAsync();

        var own = await Initiate(sent.Token, email: "other@acme.test", channel: "sms", phone: "+41791111111");
        var fallback = await Initiate(sent.Token, email: null, channel: "sms");

        Assert.Equal(("sms", "sms"), (own.Channel, fallback.Channel));
        Assert.Equal("+41791111111", _portal.Sender.Sent[0].Destination);
        Assert.Equal("+41790000000", _portal.Sender.Sent[1].Destination);
        Assert.Equal("other@acme.test", Quoting.Envelopes.Added[0].SignerEmail);
    }

    [Theory]
    [InlineData("email", "signer_email")]
    [InlineData("sms", "signer_phone")]
    public async Task Initiate_WithoutADestinationForTheCode_IsRefused(string channel, string field)
    {
        var sent = await _portal.SendAsync(withDestination: false);

        var failure = await Assert.ThrowsAsync<RequestValidationException>(() => Initiate(sent.Token, email: null, channel: channel));

        Assert.True(failure.Errors.ContainsKey(field));
        Assert.Empty(_portal.Sender.Sent);
    }

    [Fact]
    public async Task Initiate_AnAdvancedSignature_SendsTheCustomerToTheCeremonyOfTheProvider()
    {
        var sent = await _portal.SendAsync(level: CpqSignatureLevels.Aes, withDestination: false);

        var step = await Initiate(sent.Token, email: null, channel: null);

        var envelope = Assert.Single(Quoting.Envelopes.Added);
        Assert.Equal(("acme-tsp", CpqSignatureLevels.Aes), (envelope.Provider, envelope.Level));
        Assert.StartsWith("tsp_", step.ProviderReference, StringComparison.Ordinal);
        Assert.Equal(step.ProviderReference, envelope.ProviderReference);
        Assert.Equal($"https://tsp.test/sign?reference={step.ProviderReference}&document={sent.Quote.QuoteNumber}", step.RedirectUrl!.ToString());
        Assert.Null(step.OtpSent);
        Assert.Empty(_portal.Sender.Sent);
        Assert.DoesNotContain(Quoting.Events.Added, e => string.Equals(e.EventName, "otp_sent", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Initiate_TheCeremonyAddress_JoinsAnExistingQueryAndMayBeMissing()
    {
        var sent = await _portal.SendAsync(level: CpqSignatureLevels.Qes);
        _portal.Options.Value.Tsp.CeremonyUrl = "https://tsp.test/sign?tenant=1";
        var joined = await Initiate(sent.Token, email: null, channel: null);
        _portal.Options.Value.Tsp.CeremonyUrl = string.Empty;
        var none = await Initiate(sent.Token, email: null, channel: null);

        Assert.Contains("?tenant=1&reference=", joined.RedirectUrl!.ToString(), StringComparison.Ordinal);
        Assert.Null(none.RedirectUrl);
    }

    [Fact]
    public async Task Complete_AcceptsTheQuote_WritesTheSignedDocumentsAndTheCertificate()
    {
        var sent = await _portal.SendAsync();
        _ = await Selections(sent.Token, new Dictionary<string, bool>(StringComparer.Ordinal) { [sent.Optional.Id.ToString()] = true });
        var step = await Initiate(sent.Token, email: null, channel: null);

        var summary = await Complete(sent.Token, step.EnvelopeId, _portal.Sender.LastCode);

        var envelope = Quoting.Envelopes.Added.Single();
        Assert.Equal(("OFF-2026-00001.01", CpqQuoteStatuses.Accepted), (summary.QuoteNumber, summary.Status));
        Assert.Equal((CpqQuoteStatuses.Accepted, QuotingHarness.Now), (sent.Quote.Status, sent.Quote.AcceptedAt));
        Assert.Equal((280m, 25m, 305m), (sent.Quote.TotalNet, sent.Quote.TotalTax, sent.Quote.TotalGross));
        Assert.Equal(CpqSignatureEnvelope.Completed, envelope.Status);
        Assert.Equal(sent.Quote.SignedDocumentHash, envelope.DocumentHash);
        Assert.Equal(summary.SignedDocumentHash, sent.Quote.SignedDocumentHash);
        Assert.Equal(summary.AuditCertificateHash, sent.Quote.AuditCertificateHash);
        Assert.Contains("\"method\":\"otp\"", envelope.VerificationMetadata, StringComparison.Ordinal);
        Assert.Contains("\"pdfa_compliant\":false", envelope.VerificationMetadata, StringComparison.Ordinal);
        Assert.Null(envelope.OtpHash);
        Assert.Equal(1, envelope.OtpAttempts);

        var proposal = _portal.Store.Files[sent.Quote.SignedDocumentPath!];
        var certificate = _portal.Store.Files[sent.Quote.AuditCertificatePath!];
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(proposal)), sent.Quote.SignedDocumentHash);
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(certificate)), sent.Quote.AuditCertificateHash);
        Assert.StartsWith("%PDF", Encoding.ASCII.GetString(proposal), StringComparison.Ordinal);
        Assert.Contains("Support", Encoding.ASCII.GetString(proposal), StringComparison.Ordinal);
        Assert.Contains("Event chain intact: yes", Encoding.ASCII.GetString(certificate), StringComparison.Ordinal);
        Assert.Equal(new[] { "signature_initiated", "otp_sent", "signed" }, Names("signature_initiated", "otp_sent", "signed"));
    }

    [Fact]
    public async Task Complete_Repeated_OnlyAnswersTheSummary()
    {
        var sent = await _portal.SendAsync();
        var step = await Initiate(sent.Token, email: null, channel: null);
        var first = await Complete(sent.Token, step.EnvelopeId, _portal.Sender.LastCode);
        var documents = _portal.Store.Files.Count;

        var second = await Complete(sent.Token, step.EnvelopeId, "000000");

        Assert.Equal(first, second);
        Assert.Equal(documents, _portal.Store.Files.Count);
        Assert.Single(Quoting.Events.Added, e => string.Equals(e.EventName, "signed", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Complete_AWrongCode_IsCountedAndSaved_AndTooManyOfThemForceANewCode()
    {
        var sent = await _portal.SendAsync();
        var step = await Initiate(sent.Token, email: null, channel: null);
        var envelope = Quoting.Envelopes.Added.Single();
        var wrong = string.Equals(_portal.Sender.LastCode, "111111", StringComparison.Ordinal) ? "222222" : "111111";

        for (var attempt = 1; attempt <= 5; attempt++)
        {
            var failure = await Assert.ThrowsAsync<RequestValidationException>(() => Complete(sent.Token, step.EnvelopeId, wrong));
            Assert.Equal("The one-time code is not valid.", failure.Errors["otp"][0]);
            Assert.Equal(attempt, envelope.OtpAttempts);
        }

        var blocked = await Assert.ThrowsAsync<RequestValidationException>(() => Complete(sent.Token, step.EnvelopeId, _portal.Sender.LastCode));

        Assert.Contains("Too many attempts", blocked.Errors["otp"][0], StringComparison.Ordinal);
        Quoting.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeast(5));
        Assert.Equal(CpqQuoteStatuses.Sent, sent.Quote.Status);
    }

    [Fact]
    public async Task Complete_AnExpiredCodeOrNoneAtAll_AsksForANewOne()
    {
        var sent = await _portal.SendAsync();
        var step = await Initiate(sent.Token, email: null, channel: null);
        Quoting.Clock.SetupGet(c => c.UtcNow).Returns(QuotingHarness.Now.AddMinutes(11));

        var expired = await Assert.ThrowsAsync<RequestValidationException>(() => Complete(sent.Token, step.EnvelopeId, _portal.Sender.LastCode));

        Assert.Contains("expired", expired.Errors["otp"][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Complete_TheEnvelopeOfAnotherQuoteOrNoneAtAll_IsNotFound()
    {
        var sent = await _portal.SendAsync();
        var other = await _portal.SendAsync();
        var step = await Initiate(other.Token, email: null, channel: null);

        var foreign = await Assert.ThrowsAsync<EntityNotFoundException>(() => Complete(sent.Token, step.EnvelopeId, "123456"));
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => Complete(sent.Token, Guid.NewGuid(), "123456"));

        Assert.Equal(QuotingErrors.EnvelopeNotFound, foreign.Code);
        Assert.Equal(QuotingErrors.EnvelopeNotFound, unknown.Code);
    }

    [Fact]
    public async Task Complete_OnAQuoteAlreadyAccepted_OnlySummarizesIt()
    {
        var sent = await _portal.SendAsync();
        var step = await Initiate(sent.Token, email: null, channel: null);
        sent.Quote.Accept(QuotingHarness.Now, customerSelections: null);

        var summary = await Complete(sent.Token, step.EnvelopeId, _portal.Sender.LastCode);

        Assert.Equal(CpqQuoteStatuses.Accepted, summary.Status);
        Assert.Null(summary.SignedDocumentHash);
        Assert.Empty(_portal.Store.Files);
    }

    [Fact]
    public async Task Complete_ConvertsTheQuoteIntoAnOrder_WhenItAsksFor()
    {
        _ = _portal.Mediator.Setup(m => m.Send(It.IsAny<ConvertCpqQuoteToSalesOrderCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(new CpqOrderConversionDto(Guid.NewGuid(), "SO-1"));
        var sent = await _portal.SendAsync(autoConvertTarget: CpqConversionTargets.SalesOrder, withContact: true);
        var step = await Initiate(sent.Token, email: null, channel: null);

        _ = await Complete(sent.Token, step.EnvelopeId, _portal.Sender.LastCode);

        _portal.Mediator.Verify(m => m.Send(It.Is<ConvertCpqQuoteToSalesOrderCommand>(c => c.Id == sent.Quote.Id), It.IsAny<CancellationToken>()), Times.Once);
        _portal.Mediator.Verify(m => m.Send(It.IsAny<ConvertCpqQuoteToInvoiceCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Complete_ConvertsTheQuoteIntoAnInvoice_WhenItAsksFor()
    {
        _ = _portal.Mediator.Setup(m => m.Send(It.IsAny<ConvertCpqQuoteToInvoiceCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync((CpqInvoiceConversionDto)null!);
        var sent = await _portal.SendAsync(autoConvertTarget: CpqConversionTargets.Invoice, withContact: true);
        var step = await Initiate(sent.Token, email: null, channel: null);

        _ = await Complete(sent.Token, step.EnvelopeId, _portal.Sender.LastCode);

        _portal.Mediator.Verify(m => m.Send(It.Is<ConvertCpqQuoteToInvoiceCommand>(c => c.Id == sent.Quote.Id), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Complete_AFailedConversion_DoesNotUndoTheSignature_AndLeavesATrace()
    {
        _ = _portal.Mediator.Setup(m => m.Send(It.IsAny<ConvertCpqQuoteToSalesOrderCommand>(), It.IsAny<CancellationToken>())).ThrowsAsync(QuotingErrors.NoBillableLine());
        var sent = await _portal.SendAsync(autoConvertTarget: CpqConversionTargets.SalesOrder, withContact: true);
        var step = await Initiate(sent.Token, email: null, channel: null);

        var summary = await Complete(sent.Token, step.EnvelopeId, _portal.Sender.LastCode);

        Assert.Equal(CpqQuoteStatuses.Accepted, summary.Status);
        var trace = Quoting.Events.Added.Single(e => string.Equals(e.EventName, "auto_convert_failed", StringComparison.Ordinal));
        Assert.Contains(QuotingErrors.NothingBillable, trace.Payload, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData(CpqConversionTargets.SalesOrder, false)]
    [InlineData("unknown", true)]
    public async Task Complete_DoesNotConvert_WithoutATargetOrACustomerRecord(string? target, bool withContact)
    {
        var sent = await _portal.SendAsync(autoConvertTarget: target, withContact: withContact);
        var step = await Initiate(sent.Token, email: null, channel: null);

        _ = await Complete(sent.Token, step.EnvelopeId, _portal.Sender.LastCode);

        _portal.Mediator.Verify(m => m.Send(It.IsAny<ConvertCpqQuoteToSalesOrderCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        _portal.Mediator.Verify(m => m.Send(It.IsAny<ConvertCpqQuoteToInvoiceCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Webhook_OfTheProvider_AcceptsTheQuote_AndRepeatingItIsSafe()
    {
        var sent = await _portal.SendAsync(level: CpqSignatureLevels.Qes);
        var step = await Initiate(sent.Token, email: null, channel: null);
        var payload = Callback(step.ProviderReference!);

        var summary = await Webhook(step.ProviderReference!, payload, Sign(payload).ToUpperInvariant());
        var again = await Webhook(step.ProviderReference!, payload, Sign(payload));

        var envelope = Quoting.Envelopes.Added.Single();
        Assert.Equal(CpqQuoteStatuses.Accepted, summary.Status);
        Assert.Equal(summary, again);
        Assert.Contains("\"certificate_serial\":\"SN-1\"", envelope.VerificationMetadata, StringComparison.Ordinal);
        Assert.Contains("\"method\":\"tsp\"", envelope.VerificationMetadata, StringComparison.Ordinal);
        Assert.Equal((Ip, "Jane Buyer"), (envelope.SignerIp, envelope.SignerName));
        Assert.Single(Quoting.Events.Added, e => string.Equals(e.EventName, "signed", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Webhook_ThatIsNotAuthenticOrDoesNotCompleteTheEnvelope_IsForbidden()
    {
        var sent = await _portal.SendAsync(level: CpqSignatureLevels.Aes);
        var step = await Initiate(sent.Token, email: null, channel: null);
        var reference = step.ProviderReference!;
        var good = Callback(reference);
        var pending = "{\"reference\":\"" + reference + "\",\"status\":\"pending\"}";
        var other = Callback("tsp_other");
        const string NotJson = "not json";

        await ForbiddenAsync(reference, good, "deadbeef");
        await ForbiddenAsync(reference, good, string.Empty);
        await ForbiddenAsync(reference, pending, Sign(pending));
        await ForbiddenAsync(reference, other, Sign(other));
        await ForbiddenAsync(reference, NotJson, Sign(NotJson));
        await ForbiddenAsync(reference, "[]", Sign("[]"));
        await ForbiddenAsync(reference, string.Empty, Sign(string.Empty));
        await ForbiddenAsync("tsp_unknown", good, Sign(good));
        await ForbiddenAsync(string.Empty, good, Sign(good));
        _portal.Options.Value.Tsp.WebhookSecret = string.Empty;
        await ForbiddenAsync(reference, good, Sign(good));
        Assert.Equal(CpqQuoteStatuses.Sent, sent.Quote.Status);
    }

    [Fact]
    public async Task Webhook_OfASimpleSignatureEnvelope_IsForbidden()
    {
        var sent = await _portal.SendAsync();
        var envelope = new CpqSignatureEnvelope(sent.Quote.Id, CpqSignatureLevels.SesOtp, "native_otp", "Jane Buyer");
        envelope.AssignTenant(sent.Quote.TenantId);
        envelope.SetProviderReference("ref-ses");
        Quoting.Envelopes.Items.Add(envelope);
        var payload = Callback("ref-ses");

        await ForbiddenAsync("ref-ses", payload, Sign(payload));
    }

    [Fact]
    public void Providers_PickTheOneTimeCodeForTheSimpleLevelAndTheTspForTheOthers()
    {
        Assert.Same(_portal.Otp, _portal.Providers.For(CpqSignatureLevels.SesOtp));
        Assert.Same(_portal.Tsp, _portal.Providers.For(CpqSignatureLevels.Aes));
        Assert.Same(_portal.Tsp, _portal.Providers.For(CpqSignatureLevels.Qes));
        Assert.Equal("native_otp", _portal.Otp.Provider);
        Assert.Equal("acme-tsp", _portal.Tsp.Provider);
    }

    [Fact]
    public async Task Handlers_RefuseANullRequest()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => new InitiateQuoteSignatureCommandHandler(_portal.Gate, _portal.Providers, Quoting.Envelopes, Quoting.Audit, Quoting.UnitOfWork.Object).Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => CompleteHandler().Handle(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => WebhookHandler().Handle(null!, CancellationToken.None));
        _ = Assert.Throws<ArgumentNullException>(() => QuoteSignatureFinalizer.Summary(null!));
    }

    private static string Callback(string reference) =>
        "{\"reference\":\"" + reference + "\",\"status\":\"completed\",\"level\":\"qes\",\"certificate_serial\":\"SN-1\",\"signed_at\":\"2026-06-15T10:31:00Z\"}";

    private string[] Names(params string[] wanted) =>
        [.. Quoting.Events.Added.Select(e => e.EventName).Where(name => wanted.Contains(name, StringComparer.Ordinal))];

    private string Sign(string payload) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(_portal.Options.Value.Tsp.WebhookSecret.Length == 0 ? "tsp-secret" : _portal.Options.Value.Tsp.WebhookSecret), Encoding.UTF8.GetBytes(payload)));

    private async Task ForbiddenAsync(string reference, string payload, string signature)
    {
        var failure = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Webhook(reference, payload, signature));
        Assert.Equal(QuotingErrors.SignatureCallbackRejected, failure.Code);
    }

    private Task<QuoteSignatureStepDto> Initiate(string token, string? email, string? channel, string? phone = null) =>
        new InitiateQuoteSignatureCommandHandler(_portal.Gate, _portal.Providers, Quoting.Envelopes, Quoting.Audit, Quoting.UnitOfWork.Object)
            .Handle(new InitiateQuoteSignatureCommand(token, null, "Jane Buyer", "Buyer", email, phone, channel, true, Ip, "Browser/1.0"), CancellationToken.None);

    private CompleteQuoteSignatureCommandHandler CompleteHandler() => new(_portal.Gate, _portal.Providers, Quoting.Envelopes, _portal.Finalizer);

    private Task<QuoteSignatureSummaryDto> Complete(string token, Guid envelopeId, string otp) =>
        CompleteHandler().Handle(new CompleteQuoteSignatureCommand(token, null, envelopeId.ToString(), otp, Ip, "Browser/1.0"), CancellationToken.None);

    private ReceiveQuoteSignatureWebhookCommandHandler WebhookHandler() =>
        new(new InMemoryCrossTenantReader<CpqSignatureEnvelope>(Quoting.Envelopes), Quoting.Envelopes, Quoting.Quotes, Quoting.Tenants.Object, _portal.Providers, _portal.Finalizer);

    private Task<QuoteSignatureSummaryDto> Webhook(string reference, string payload, string signature) =>
        WebhookHandler().Handle(new ReceiveQuoteSignatureWebhookCommand(reference, payload, signature, Ip), CancellationToken.None);

    private Task<PublicProposalDto> Selections(string token, IReadOnlyDictionary<string, bool> choices) =>
        new UpdateCustomerQuoteSelectionsCommandHandler(_portal.Gate, Quoting.Quotes, Quoting.Audit, Quoting.UnitOfWork.Object)
            .Handle(new UpdateCustomerQuoteSelectionsCommand(token, null, choices, Ip), CancellationToken.None);
}
