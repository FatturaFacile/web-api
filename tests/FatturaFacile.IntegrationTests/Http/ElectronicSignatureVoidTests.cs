// <copyright file="ElectronicSignatureVoidTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SignatureTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Voiding an envelope and previewing a business document before it is sent for signature.</summary>
/// <param name="factory">The API host.</param>
public sealed class ElectronicSignatureVoidTests(SignatureFactory factory) : IClassFixture<SignatureFactory>
{
    [Fact]
    public async Task Void_StopsTheLinks_TellsWhoWasAsked_AndAuditsIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigVoid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = Mail("first");
        var second = Mail("second");
        var envelope = await client.CreateEnvelopeAsync([.. Recipient(0, "First", first, order: 1), .. Recipient(1, "Second", second, order: 2)]);
        var id = envelope.GetProperty("id").GetString()!;
        var token = factory.Notifier.TokenFor(first);

        using var voided = await client.PostAsJsonAsync($"{Root}/envelopes/{id}/void", new { reason = "  Wrong contract  " });
        var data = (await voided.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, voided.StatusCode);
        Assert.Equal("cancelled", data.GetProperty("status").GetString());
        Assert.Equal("cancelled", data.RecipientOf(first).GetProperty("status").GetString());
        Assert.Equal("cancelled", data.RecipientOf(second).GetProperty("status").GetString());
        Assert.Equal(1, factory.Notifier.Count("voided", first));
        Assert.Equal(0, factory.Notifier.Count("voided", second));
        Assert.Equal("Wrong contract", factory.Notifier.Sent.Single(m => string.Equals(m.Kind, "voided", StringComparison.Ordinal) && string.Equals(m.ToEmail, first, StringComparison.Ordinal)).Reason);

        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var signed = await anonymous.SignAsync(token);
        Assert.Equal(HttpStatusCode.Gone, signed.StatusCode);

        using var audit = await client.GetAtAsync($"{Root}/envelopes/{id}/audit");
        var auditBody = await audit.ReadJsonAsync();
        Assert.True(auditBody.GetProperty("meta").GetProperty("chain_valid").GetBoolean());
        var cancelled = auditBody.GetProperty("data").EnumerateArray().Single(e => string.Equals(e.GetProperty("event").GetString(), "envelope_cancelled", StringComparison.Ordinal));
        Assert.Equal("Wrong contract", cancelled.GetProperty("metadata").GetProperty("reason").GetString());

        using var again = await client.PostAsJsonAsync($"{Root}/envelopes/{id}/void", new { });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("signature_envelope_closed", await CodeOfAsync(again));
    }

    [Fact]
    public async Task Void_AcceptsADraftAndAnEmptyBody_AndRefusesACompletedEnvelope()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigVoidDraft");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await client.CreateEnvelopeAsync(Recipient(0, "Draft", Mail("draft")), send: false);
        var draftId = draft.GetProperty("id").GetString()!;

        using var voided = await client.PostAsync(new Uri($"{Root}/envelopes/{draftId}/void", UriKind.Relative), content: null);
        Assert.Equal(HttpStatusCode.OK, voided.StatusCode);
        Assert.Equal("cancelled", (await voided.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.DoesNotContain(factory.Notifier.Sent, m => string.Equals(m.Kind, "voided", StringComparison.Ordinal) && m.ToEmail?.StartsWith("draft-", StringComparison.Ordinal) == true);

        var email = Mail("done");
        var done = await client.CreateEnvelopeAsync(Recipient(0, "Done", email));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var signed = await anonymous.SignAsync(factory.Notifier.TokenFor(email));
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        using var late = await client.PostAsJsonAsync($"{Root}/envelopes/{done.GetProperty("id").GetString()}/void", new { });
        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
    }

    [Fact]
    public async Task Void_FreesTheDocumentForANewEnvelope()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigVoidAgain");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        object[] recipients = [new { full_name = "Buyer", email = Mail("buyer") }];
        var body = new { signable_type = "purchase_order", signable_id = FakeSignableDocumentSource.SmallOrder, required_level = "FES", jurisdiction = "eIDAS", recipients };

        using var first = await client.PostAsJsonAsync($"{Root}/envelopes", body);
        var firstId = (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
        using var blocked = await client.PostAsJsonAsync($"{Root}/envelopes", body);
        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);

        using var voided = await client.PostAsJsonAsync($"{Root}/envelopes/{firstId}/void", new { });
        Assert.Equal(HttpStatusCode.OK, voided.StatusCode);
        using var second = await client.PostAsJsonAsync($"{Root}/envelopes", body);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
    }

    [Fact]
    public async Task Void_RefusesALongReason_AndIsGuarded()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigVoidGuardA");
        var foreign = await factory.SeedPurchasesWorldAsync("SigVoidGuardB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var outsider = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var envelope = await client.CreateEnvelopeAsync(Recipient(0, "Guarded", Mail("guarded")), send: false);
        var id = envelope.GetProperty("id").GetString()!;

        using var tooLong = await client.PostAsJsonAsync($"{Root}/envelopes/{id}/void", new { reason = new string('r', 501) });
        using var notText = await client.PostAsJsonAsync($"{Root}/envelopes/{id}/void", new { reason = 5 });
        using var unknown = await client.PostAsJsonAsync($"{Root}/envelopes/{Guid.NewGuid()}/void", new { });
        using var readerVoid = await reader.PostAsJsonAsync($"{Root}/envelopes/{id}/void", new { });
        using var anonymousVoid = await anonymous.PostAsJsonAsync($"{Root}/envelopes/{id}/void", new { });
        using var foreignVoid = await outsider.PostAsJsonAsync($"{Root}/envelopes/{id}/void", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("reason"));
        Assert.True((await notText.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerVoid.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousVoid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignVoid.StatusCode);
    }

    [Fact]
    public async Task Preview_RendersABusinessDocument_AndRefusesWhatItCannotRender()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var rendered = await client.GetAtAsync($"{Root}/preview?signable_type=purchase_order&signable_id={FakeSignableDocumentSource.SmallOrder}&locale=de-CH");
        var content = await rendered.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.OK, rendered.StatusCode);
        Assert.Equal("application/pdf", rendered.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF", content, StringComparison.Ordinal);
        Assert.Contains("nosniff", rendered.Headers.GetValues("X-Content-Type-Options"));

        using var withoutLocale = await client.GetAtAsync($"{Root}/preview?signable_type=purchase_order&signable_id={FakeSignableDocumentSource.AdvancedOrder}");
        Assert.Equal(HttpStatusCode.OK, withoutLocale.StatusCode);

        using var unknown = await client.GetAtAsync($"{Root}/preview?signable_type=purchase_order&signable_id={Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("signature_document_not_found", await CodeOfAsync(unknown));

        using var noSource = await client.GetAtAsync($"{Root}/preview?signable_type=quote&signable_id={Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSource.StatusCode);
        Assert.Equal("signature_source_unavailable", await CodeOfAsync(noSource));

        using var empty = await client.GetAtAsync($"{Root}/preview");
        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("signable_type"));
        Assert.True(emptyBody.HasError("signable_id"));

        foreach (var query in new[] { "signable_type=upload&signable_id=" + Guid.NewGuid(), "signable_type=memo&signable_id=" + Guid.NewGuid(), "signable_type=quote&signable_id=nope", "signable_type=quote&signable_id=" + Guid.NewGuid() + "&locale=xx" })
        {
            using var invalid = await client.GetAtAsync($"{Root}/preview?{query}");
            Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        }
    }

    [Fact]
    public async Task Preview_NeedsTheRightToSend_AndALogin()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigPreviewGuard");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var path = $"{Root}/preview?signable_type=purchase_order&signable_id={FakeSignableDocumentSource.SmallOrder}";

        using var forbidden = await reader.GetAtAsync(path);
        using var unauthorized = await anonymous.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    private static string Mail(string tag) => $"{tag}-{Guid.NewGuid():N}@sign.test";

    private static async Task<string> CodeOfAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("code").GetString()!;
}
