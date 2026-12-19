// <copyright file="ElectronicSignatureSigningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SignatureTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The ceremony of the recipients through their personal link: viewing, the identity check by text message, signing, refusing,
/// routing to the next signer, completion with the signed document and the certificate, expiry and the guards of the link.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ElectronicSignatureSigningTests(SignatureFactory factory) : IClassFixture<SignatureFactory>
{
    [Fact]
    public async Task SequentialEnvelope_IsSignedInOrder_CompletesAndSealsTheDocument()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var first = Mail("s1");
        var second = Mail("s2");
        var copy = Mail("cc");
        var content = Document + Guid.NewGuid().ToString("N");
        using var created = await client.PostEnvelopeAsync(UploadFields([.. Recipient(0, "First Signer", first, order: 1), .. Recipient(1, "Second Signer", second, order: 2), .. Recipient(2, "Copy", copy, role: "CC_RECIPIENT")]), content);
        var envelope = (await created.ReadJsonAsync()).GetProperty("data");
        var id = envelope.GetProperty("id").GetString()!;
        var token = factory.Notifier.TokenFor(first);

        using var view = await anonymous.GetAtAsync($"{Public}/{token}");
        var page = (await view.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, view.StatusCode);
        Assert.Equal("Service agreement", page.GetProperty("envelope").GetProperty("title").GetString());
        Assert.Equal("First Signer", page.GetProperty("recipient").GetProperty("full_name").GetString());
        Assert.True(page.GetProperty("recipient").GetProperty("can_sign").GetBoolean());
        Assert.False(page.GetProperty("recipient").GetProperty("requires_identity_document").GetBoolean());
        Assert.False(page.GetProperty("can_download_signed").GetBoolean());
        Assert.Equal(JsonValueKind.Object, page.GetProperty("consents").ValueKind);

        using var document = await anonymous.GetAtAsync($"{Public}/{token}/document");
        Assert.Equal(HttpStatusCode.OK, document.StatusCode);
        Assert.Equal(content, await document.Content.ReadAsStringAsync());

        using var challenge = await anonymous.PostAsJsonAsync($"{Public}/{token}/challenge", new { });
        Assert.Equal("none", (await challenge.ReadJsonAsync()).GetProperty("data").GetProperty("type").GetString());

        using var noConsent = await anonymous.PostAsJsonAsync($"{Public}/{token}/sign", new { consent_terms = false, consent_legal = true, signature_method = "typed", signature_data = "x" });
        using var noMethod = await anonymous.PostAsJsonAsync($"{Public}/{token}/sign", new { consent_terms = true, consent_legal = true, signature_method = "stamp" });
        using var noData = await anonymous.PostAsJsonAsync($"{Public}/{token}/sign", new { consent_terms = true, consent_legal = true, signature_method = "drawn" });
        Assert.True((await noConsent.ReadJsonAsync()).HasError("consent_terms"));
        Assert.True((await noMethod.ReadJsonAsync()).HasError("signature_method"));
        Assert.True((await noData.ReadJsonAsync()).HasError("signature_data"));

        using var signed = await anonymous.SignAsync(token);
        var result = (await signed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.Equal("signed", result.GetProperty("status").GetString());
        Assert.Equal("partially_signed", result.GetProperty("envelope_status").GetString());
        Assert.Equal(1, factory.Notifier.Count("request", second));

        using var again = await anonymous.SignAsync(token);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("signature_already_signed", await CodeOfAsync(again));

        using var midway = await client.GetAtAsync($"{Root}/envelopes/{id}");
        var midwayBody = (await midway.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("partially_signed", midwayBody.GetProperty("status").GetString());
        Assert.Equal("signed", midwayBody.RecipientOf(first).GetProperty("status").GetString());
        Assert.Equal("pending", midwayBody.RecipientOf(second).GetProperty("status").GetString());
        Assert.Equal("typed:native_fes", midwayBody.RecipientOf(first).GetProperty("signature_method").GetString());

        var secondToken = factory.Notifier.TokenFor(second);
        using var last = await anonymous.SignAsync(secondToken);
        Assert.Equal("completed", (await last.ReadJsonAsync()).GetProperty("data").GetProperty("envelope_status").GetString());
        Assert.Equal(1, factory.Notifier.Count("completed", first));
        Assert.Equal(1, factory.Notifier.Count("completed", second));
        Assert.Equal(1, factory.Notifier.Count("completed", copy));

        using var done = await client.GetAtAsync($"{Root}/envelopes/{id}");
        var doneBody = (await done.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("completed", doneBody.GetProperty("status").GetString());
        Assert.True(doneBody.GetProperty("has_signed_document").GetBoolean());
        Assert.Equal(doneBody.GetProperty("original_sha256").GetString(), doneBody.GetProperty("signed_sha256").GetString());

        using var signedFile = await client.GetAtAsync($"{Root}/envelopes/{id}/download/signed");
        Assert.Equal(content, await signedFile.Content.ReadAsStringAsync());
        using var certificate = await client.GetAtAsync($"{Root}/envelopes/{id}/download/certificate");
        var pdf = await certificate.Content.ReadAsByteArrayAsync();
        Assert.Equal(HttpStatusCode.OK, certificate.StatusCode);
        Assert.Equal("application/pdf", certificate.Content.Headers.ContentType?.MediaType);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf, 0, 4));

        using var afterwards = await anonymous.GetAtAsync($"{Public}/{token}");
        Assert.True((await afterwards.ReadJsonAsync()).GetProperty("data").GetProperty("can_download_signed").GetBoolean());
        using var signedForSigner = await anonymous.GetAtAsync($"{Public}/{token}/document");
        Assert.Equal(content, await signedForSigner.Content.ReadAsStringAsync());

        using var audit = await client.GetAtAsync($"{Root}/envelopes/{id}/audit");
        var auditBody = await audit.ReadJsonAsync();
        var events = auditBody.GetProperty("data").EnumerateArray().Select(e => e.GetProperty("event").GetString()).ToList();
        Assert.True(auditBody.GetProperty("meta").GetProperty("chain_valid").GetBoolean());
        Assert.Equal("envelope_created", events[0]);
        foreach (var expected in new[] { "envelope_sent", "document_viewed", "challenge_sent", "consent_given", "identity_verified", "recipient_signed", "envelope_sealed", "timestamp_unavailable", "envelope_completed", "document_downloaded" })
        {
            Assert.Contains(expected, events);
        }

        var sequences = auditBody.GetProperty("data").EnumerateArray().Select(e => e.GetProperty("sequence").GetInt32()).ToList();
        Assert.Equal(Enumerable.Range(1, sequences.Count), sequences);
    }

    [Fact]
    public async Task ParallelEnvelope_CompletesWhenTheLastRecipientSigns()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigParFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var first = Mail("a");
        var second = Mail("b");
        var approver = Mail("ap");
        var envelope = await client.CreateEnvelopeAsync([.. Recipient(0, "A", first), .. Recipient(1, "B", second), .. Recipient(2, "Approver", approver, role: "APPROVER")], routing: "parallel");
        var id = envelope.GetProperty("id").GetString()!;

        using var one = await anonymous.SignAsync(factory.Notifier.TokenFor(second));
        using var two = await anonymous.SignAsync(factory.Notifier.TokenFor(approver));
        using var three = await anonymous.SignAsync(factory.Notifier.TokenFor(first));

        Assert.Equal("partially_signed", (await one.ReadJsonAsync()).GetProperty("data").GetProperty("envelope_status").GetString());
        Assert.Equal("partially_signed", (await two.ReadJsonAsync()).GetProperty("data").GetProperty("envelope_status").GetString());
        Assert.Equal("completed", (await three.ReadJsonAsync()).GetProperty("data").GetProperty("envelope_status").GetString());
        using var shown = await client.GetAtAsync($"{Root}/envelopes/{id}");
        Assert.Equal("completed", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Sign_SurvivesAFailingMailTransport()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigMailDown");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var email = Mail("quiet");
        var envelope = await client.CreateEnvelopeAsync(Recipient(0, "Quiet", email));
        var token = factory.Notifier.TokenFor(email);

        factory.Notifier.Fail = true;
        try
        {
            using var signed = await anonymous.SignAsync(token);
            Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
            Assert.Equal("completed", (await signed.ReadJsonAsync()).GetProperty("data").GetProperty("envelope_status").GetString());
            using var another = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Down", Mail("down"))));
            Assert.Equal(HttpStatusCode.Created, another.StatusCode);
        }
        finally
        {
            factory.Notifier.Fail = false;
        }

        Assert.Equal("pending", envelope.GetProperty("status").GetString());
    }

    [Fact]
    public async Task SmsEnvelope_RequiresTheCodeAndTheIdentityDocument()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigOtp");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var email = Mail("mobile");
        var phone = Phone();
        var envelope = await client.CreateEnvelopeAsync(Recipient(0, "Mobile Signer", email, phone: phone, method: "sms_otp"), level: "FEA");
        var id = envelope.GetProperty("id").GetString()!;
        var token = factory.Notifier.TokenFor(email);
        object identity = new { id_document_type = "passport", id_document_number = "X1234567", fiscal_code = "RSSMRA80A01H501U" };

        using var view = await anonymous.GetAtAsync($"{Public}/{token}");
        var recipient = (await view.ReadJsonAsync()).GetProperty("data").GetProperty("recipient");
        Assert.Equal("sms_otp", recipient.GetProperty("auth_method").GetString());
        Assert.True(recipient.GetProperty("requires_identity_document").GetBoolean());
        var hint = recipient.GetProperty("phone_hint").GetString();
        Assert.NotNull(hint);
        Assert.DoesNotContain(phone, hint, StringComparison.Ordinal);

        using var early = await anonymous.SignAsync(token, SignBody(otp: "123456", identity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal("signature_otp_expired", await CodeOfAsync(early));

        using var challenge = await anonymous.PostAsJsonAsync($"{Public}/{token}/challenge", new { });
        var challengeBody = (await challenge.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("otp", challengeBody.GetProperty("type").GetString());
        Assert.Equal("sms", challengeBody.GetProperty("channel").GetString());
        Assert.Equal(1, factory.Sms.CountTo(phone));
        var code = factory.Sms.LastCode(phone);

        using var noDocument = await anonymous.SignAsync(token, SignBody(otp: code));
        Assert.Equal("signature_identity_document_required", await CodeOfAsync(noDocument));

        using var badType = await anonymous.SignAsync(token, SignBody(otp: code, new { id_document_type = "library_card", id_document_number = "1" }));
        Assert.True((await badType.ReadJsonAsync()).HasError("identity.id_document_type"));

        using var wrong = await anonymous.SignAsync(token, SignBody(otp: string.Equals(code, "000000", StringComparison.Ordinal) ? "000001" : "000000", identity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal("signature_otp_invalid", await CodeOfAsync(wrong));

        using var good = await anonymous.SignAsync(token, SignBody(otp: code, identity));
        Assert.Equal(HttpStatusCode.OK, good.StatusCode);
        Assert.Equal("completed", (await good.ReadJsonAsync()).GetProperty("data").GetProperty("envelope_status").GetString());

        using var audit = await client.GetAtAsync($"{Root}/envelopes/{id}/audit");
        var auditBody = await audit.ReadJsonAsync();
        Assert.True(auditBody.GetProperty("meta").GetProperty("chain_valid").GetBoolean());
        Assert.Contains(auditBody.GetProperty("data").EnumerateArray(), e => string.Equals(e.GetProperty("event").GetString(), "challenge_failed", StringComparison.Ordinal));
    }

    [Fact]
    public async Task SmsEnvelope_LocksTheCodeAfterTooManyWrongTries()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigLock");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var email = Mail("locked");
        var phone = Phone();
        _ = await client.CreateEnvelopeAsync(Recipient(0, "Locked", email, phone: phone, method: "sms_otp"), level: "FEA");
        var token = factory.Notifier.TokenFor(email);
        object identity = new { id_document_type = "identity_card", id_document_number = "CA1" };
        using var challenge = await anonymous.PostAsJsonAsync($"{Public}/{token}/challenge", new { });
        Assert.Equal(HttpStatusCode.OK, challenge.StatusCode);
        var code = factory.Sms.LastCode(phone);
        var wrong = string.Equals(code, "000000", StringComparison.Ordinal) ? "000001" : "000000";

        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var miss = await anonymous.SignAsync(token, SignBody(otp: wrong, identity));
            Assert.Equal(HttpStatusCode.UnprocessableEntity, miss.StatusCode);
        }

        using var locked = await anonymous.SignAsync(token, SignBody(otp: code, identity));
        Assert.Equal(HttpStatusCode.TooManyRequests, locked.StatusCode);
        Assert.Equal("signature_otp_locked", await CodeOfAsync(locked));

        using var fresh = await anonymous.PostAsJsonAsync($"{Public}/{token}/challenge", new { });
        Assert.Equal(HttpStatusCode.OK, fresh.StatusCode);
        Assert.Equal(2, factory.Sms.CountTo(phone));
        using var good = await anonymous.SignAsync(token, SignBody(otp: factory.Sms.LastCode(phone), identity));
        Assert.Equal(HttpStatusCode.OK, good.StatusCode);
    }

    [Fact]
    public async Task Decline_EndsTheEnvelope_AndNotifiesTheSender()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigDecline");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var first = Mail("no");
        var second = Mail("later");
        var reason = "Terms are not acceptable " + Guid.NewGuid().ToString("N");
        var envelope = await client.CreateEnvelopeAsync([.. Recipient(0, "Refuser", first, order: 1), .. Recipient(1, "Other", second, order: 2)]);
        var id = envelope.GetProperty("id").GetString()!;
        var token = factory.Notifier.TokenFor(first);

        using var missing = await anonymous.PostAsJsonAsync($"{Public}/{token}/decline", new { });
        using var tooShort = await anonymous.PostAsJsonAsync($"{Public}/{token}/decline", new { reason = "no" });
        using var tooLong = await anonymous.PostAsJsonAsync($"{Public}/{token}/decline", new { reason = new string('r', 1001) });
        Assert.True((await missing.ReadJsonAsync()).HasError("reason"));
        Assert.True((await tooShort.ReadJsonAsync()).HasError("reason"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("reason"));

        using var declined = await anonymous.PostAsJsonAsync($"{Public}/{token}/decline", new { reason });
        Assert.Equal(HttpStatusCode.OK, declined.StatusCode);
        Assert.Contains(factory.Notifier.Sent, m => string.Equals(m.Kind, "declined", StringComparison.Ordinal) && string.Equals(m.Reason, reason, StringComparison.Ordinal));

        using var shown = await client.GetAtAsync($"{Root}/envelopes/{id}");
        var body = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("declined", body.GetProperty("status").GetString());
        Assert.Equal("declined", body.RecipientOf(first).GetProperty("status").GetString());
        Assert.Equal(reason, body.RecipientOf(first).GetProperty("decline_reason").GetString());
        Assert.Equal("cancelled", body.RecipientOf(second).GetProperty("status").GetString());

        using var afterSign = await anonymous.SignAsync(token);
        using var afterChallenge = await anonymous.PostAsJsonAsync($"{Public}/{token}/challenge", new { });
        using var afterDocument = await anonymous.GetAtAsync($"{Public}/{token}/document");
        Assert.Equal(HttpStatusCode.Gone, afterSign.StatusCode);
        Assert.Equal("signature_envelope_closed", await CodeOfAsync(afterSign));
        Assert.Equal(HttpStatusCode.Gone, afterChallenge.StatusCode);
        Assert.Equal(HttpStatusCode.Gone, afterDocument.StatusCode);

        using var dashboard = await client.GetAtAsync($"{Root}/dashboard");
        Assert.Equal(1, (await dashboard.ReadJsonAsync()).GetProperty("data").GetProperty("declined_or_failed").GetInt32());
    }

    [Fact]
    public async Task ExpiredLink_ClosesTheEnvelope_AndRefusesTheCeremony()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigExpire");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var email = Mail("late");
        var title = "Expiring " + Guid.NewGuid().ToString("N");
        using var created = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Late", email), extra: ("title", title)));
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
        var token = factory.Notifier.TokenFor(email);
        await factory.ExpireAsync(id);

        using var view = await anonymous.GetAtAsync($"{Public}/{token}");
        var page = (await view.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, view.StatusCode);
        Assert.Equal("expired", page.GetProperty("envelope").GetProperty("status").GetString());
        Assert.False(page.GetProperty("recipient").GetProperty("can_sign").GetBoolean());
        Assert.Contains(factory.Notifier.Sent, m => string.Equals(m.Kind, "expired", StringComparison.Ordinal) && string.Equals(m.Title, title, StringComparison.Ordinal));

        using var sign = await anonymous.SignAsync(token);
        using var challenge = await anonymous.PostAsJsonAsync($"{Public}/{token}/challenge", new { });
        using var decline = await anonymous.PostAsJsonAsync($"{Public}/{token}/decline", new { reason = "Too late" });
        Assert.Equal(HttpStatusCode.Gone, sign.StatusCode);
        Assert.Equal("signature_envelope_expired", await CodeOfAsync(sign));
        Assert.Equal(HttpStatusCode.Gone, challenge.StatusCode);
        Assert.Equal(HttpStatusCode.Gone, decline.StatusCode);

        using var shown = await client.GetAtAsync($"{Root}/envelopes/{id}");
        Assert.Equal("expired", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        using var dashboard = await client.GetAtAsync($"{Root}/dashboard");
        Assert.Equal(1, (await dashboard.ReadJsonAsync()).GetProperty("data").GetProperty("declined_or_failed").GetInt32());
    }

    [Fact]
    public async Task EnvelopeThatExpiresBetweenTheViewAndTheSignature_AnswersGone()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigExpireSign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var email = Mail("between");
        var envelope = await client.CreateEnvelopeAsync(Recipient(0, "Between", email));
        var token = factory.Notifier.TokenFor(email);
        using var view = await anonymous.GetAtAsync($"{Public}/{token}");
        Assert.Equal(HttpStatusCode.OK, view.StatusCode);

        await factory.ExpireAsync(envelope.GetProperty("id").GetString()!);
        using var sign = await anonymous.SignAsync(token);

        Assert.Equal(HttpStatusCode.Gone, sign.StatusCode);
        Assert.Equal("signature_envelope_expired", await CodeOfAsync(sign));
    }

    [Fact]
    public async Task UnknownLinks_AnswerNotFound_OnEveryPublicRoute()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var token = "unknown-" + Guid.NewGuid().ToString("N");

        using var show = await anonymous.GetAtAsync($"{Public}/{token}");
        using var document = await anonymous.GetAtAsync($"{Public}/{token}/document");
        using var challenge = await anonymous.PostAsJsonAsync($"{Public}/{token}/challenge", new { });
        using var decline = await anonymous.PostAsJsonAsync($"{Public}/{token}/decline", new { reason = "Because" });
        using var sign = await anonymous.SignAsync(token);

        foreach (var response in new[] { show, document, challenge, decline, sign })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal("signature_link_invalid", await CodeOfAsync(response));
        }
    }

    [Fact]
    public async Task PublicRoutes_AreRateLimitedPerClientAddress()
    {
        await using var throttled = new SignatureThrottledFactory();
        using var anonymous = throttled.CreateHttpsClient(handleCookies: false);
        var path = $"{Public}/unknown";

        using var first = await anonymous.GetAtAsync(path);
        using var second = await anonymous.GetAtAsync(path);
        using var third = await anonymous.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }

    [Fact]
    public async Task ChallengeAndSignRoutes_AreRateLimitedMoreStrictly()
    {
        await using var throttled = new SignatureThrottledFactory();
        using var anonymous = throttled.CreateHttpsClient(handleCookies: false);
        var path = $"{Public}/unknown/challenge";

        using var first = await anonymous.PostAsJsonAsync(path, new { });
        using var second = await anonymous.PostAsJsonAsync(path, new { });
        using var third = await anonymous.PostAsJsonAsync(path, new { });

        Assert.Equal(HttpStatusCode.NotFound, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }

    private static string Mail(string tag) => $"{tag}-{Guid.NewGuid():N}@sign.test";

    private static string Phone() => "+4179" + RandomNumberGenerator.GetInt32(1_000_000, 9_999_999).ToString(CultureInfo.InvariantCulture);

    private static async Task<string> CodeOfAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("code").GetString()!;
}
