// <copyright file="CpqProposalPortalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The revisions of the CPQ quotes and the public customer portal: link, PIN, choices, signature, rejection, comments and documents.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class CpqProposalPortalTests(QuoteProposalFactory factory) : IClassFixture<QuoteProposalFactory>
{
    private const string Root = "/api/v1/cpq/quotes";

    private const string Portal = "/api/v1/public/proposals";

    private const string SessionHeader = "X-Proposal-Session";

    [Fact]
    public async Task Revisions_CloneTheLatestOpenRevision_AndTheNewDraftSupersedesTheOldLinkWhenSent()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqRevision");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(client);

        using var revision = await client.PostAsJsonAsync($"{Root}/{sent.Id}/revisions", new { });
        var draft = (await revision.ReadJsonAsync()).GetProperty("data");
        using var again = await client.PostAsJsonAsync($"{Root}/{sent.Id}/revisions", new { });
        using var fromDraft = await client.PostAsJsonAsync($"{Root}/{draft.Id()}/revisions", new { });
        using var oldLinkBefore = await Public().GetAtAsync($"{Portal}/{sent.Token}");
        using var issued = await client.PostAsJsonAsync($"{Root}/{draft.Id()}/issue", new { });
        using var oldLinkAfter = await Public().GetAtAsync($"{Portal}/{sent.Token}");
        var newToken = (await issued.ReadJsonAsync()).GetProperty("data").GetProperty("portal_token").GetString();
        using var newLink = await Public().GetAtAsync($"{Portal}/{newToken}");

        Assert.Equal(HttpStatusCode.Created, revision.StatusCode);
        Assert.EndsWith(".02", draft.GetProperty("quote_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("draft", 2), (draft.GetProperty("status").GetString(), draft.GetProperty("revision").GetInt32()));
        Assert.Equal(sent.Id, draft.GetProperty("parent_quote_id").GetString());
        Assert.Equal(2, draft.GetProperty("lines").GetArrayLength());
        Assert.Equal("cpq_revision_not_latest", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("cpq_revision_not_allowed", (await fromDraft.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, oldLinkBefore.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, oldLinkAfter.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newLink.StatusCode);
    }

    [Fact]
    public async Task Revisions_AreGuardedByModuleAccessAndTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqRevisionGuard");
        var other = await factory.SeedCatalogWorldAsync("CpqRevisionGuardOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var sent = await SendAsync(owner);

        using var asReader = await reader.PostAsJsonAsync($"{Root}/{sent.Id}/revisions", new { });
        using var asForeign = await foreign.PostAsJsonAsync($"{Root}/{sent.Id}/revisions", new { });
        using var asAnonymous = await anonymous.PostAsJsonAsync($"{Root}/{sent.Id}/revisions", new { });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/revisions", new { });

        Assert.Equal(HttpStatusCode.Forbidden, asReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, asForeign.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, asAnonymous.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Show_OpensTheProposalWithoutCostOrMargin_AndMarksItViewed()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqShow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(owner);

        using var response = await Public().GetAtAsync($"{Portal}/{sent.Token}");
        var page = (await response.ReadJsonAsync()).GetProperty("data");
        using var quote = await owner.GetAtAsync($"{Root}/{sent.Id}");
        var detail = (await quote.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Acme SA", page.GetProperty("customer_name").GetString());
        Assert.Equal(2, page.GetProperty("lines").GetArrayLength());
        Assert.Equal(200m, page.GetProperty("totals").GetProperty("net").AsDecimal());
        Assert.False(page.GetProperty("has_signed_document").GetBoolean());
        Assert.DoesNotContain("cost", page.GetRawText(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("margin", page.GetRawText(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal("viewed", detail.GetProperty("status").GetString());
        Assert.Contains("viewed", detail.GetProperty("audit_events").EnumerateArray().Select(e => e.GetProperty("event").GetString()));
    }

    [Theory]
    [InlineData("unknown-token")]
    [InlineData("0000000000000000000000000000000000000000000000000000000000000000")]
    public async Task Show_AnUnknownLink_IsNotFound(string token)
    {
        using var response = await Public().GetAtAsync($"{Portal}/{token}");

        var body = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("cpq_proposal_link_invalid", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Show_AnExpiredLink_IsNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqExpired");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(owner);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var quote = await ctx.Set<CpqQuote>().IgnoreQueryFilters([QueryFilterNames.Tenant]).SingleAsync(q => q.Id == Guid.Parse(sent.Id));
            ctx.Entry(quote).Property(q => q.PublicExpiresAt).CurrentValue = DateTime.UtcNow.AddDays(-1);
            return await ctx.SaveChangesAsync();
        });

        using var response = await Public().GetAtAsync($"{Portal}/{sent.Token}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Pin_ProtectsTheProposal_UntilTheSessionIsOpened_AndLocksAfterTooManyWrongOnes()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqPin");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(owner, pin: true);

        using var closed = await Public().GetAtAsync($"{Portal}/{sent.Token}");
        using var missing = await Public().PostAsJsonAsync($"{Portal}/{sent.Token}/verify-pin", new { });
        using var wrong = await Public().PostAsJsonAsync($"{Portal}/{sent.Token}/verify-pin", new { pin = "000000" });
        using var verified = await Public().PostAsJsonAsync($"{Portal}/{sent.Token}/verify-pin", new { pin = sent.Pin });
        var session = (await verified.ReadJsonAsync()).GetProperty("data").GetProperty("session").GetString()!;
        using var open = await PublicAsync(HttpMethod.Get, $"{Portal}/{sent.Token}", body: null, session);
        using var forged = await PublicAsync(HttpMethod.Get, $"{Portal}/{sent.Token}", body: null, "forged");

        Assert.Equal(HttpStatusCode.Forbidden, closed.StatusCode);
        Assert.Equal("cpq_proposal_pin_required", (await closed.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("pin"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.True((await wrong.ReadJsonAsync()).HasError("pin"));
        Assert.Equal(HttpStatusCode.OK, verified.StatusCode);
        Assert.Equal(HttpStatusCode.OK, open.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forged.StatusCode);

        var locked = await sent.LockAsync(this);
        Assert.Equal(HttpStatusCode.TooManyRequests, locked.StatusCode);
        Assert.True(locked.Headers.Contains("Retry-After"));
        locked.Dispose();
    }

    [Fact]
    public async Task Pin_OfAProposalWithoutOne_IsAnInvalidLink()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqNoPin");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(owner);

        using var response = await Public().PostAsJsonAsync($"{Portal}/{sent.Token}/verify-pin", new { pin = "123456" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Selections_RepriceTheProposal_AndRefuseMandatoryLinesAndBadInput()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqSelections");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(owner);
        var lines = await LinesAsync(sent.Token);

        using var response = await PublicAsync(HttpMethod.Put, $"{Portal}/{sent.Token}/selections", new { selections = new Dictionary<string, bool> { [lines["Support"]] = true } });
        var page = (await response.ReadJsonAsync()).GetProperty("data");
        using var mandatory = await PublicAsync(HttpMethod.Put, $"{Portal}/{sent.Token}/selections", new { selections = new Dictionary<string, bool> { [lines["Server"]] = false } });
        using var unknownLine = await PublicAsync(HttpMethod.Put, $"{Portal}/{sent.Token}/selections", new { selections = new Dictionary<string, bool> { [Guid.NewGuid().ToString()] = true } });
        using var notBoolean = await PublicAsync(HttpMethod.Put, $"{Portal}/{sent.Token}/selections", new { selections = new Dictionary<string, string> { [lines["Support"]] = "maybe" } });
        using var badKey = await PublicAsync(HttpMethod.Put, $"{Portal}/{sent.Token}/selections", new { selections = new Dictionary<string, bool> { ["nope"] = true } });
        using var missing = await PublicAsync(HttpMethod.Put, $"{Portal}/{sent.Token}/selections", new { });
        using var quote = await owner.GetAtAsync($"{Root}/{sent.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("negotiating", page.GetProperty("status").GetString());
        Assert.Equal(250m, page.GetProperty("totals").GetProperty("net").AsDecimal());
        Assert.True(page.GetProperty("lines").EnumerateArray().Single(l => string.Equals(l.GetProperty("description").GetString(), "Support", StringComparison.Ordinal)).GetProperty("selected").GetBoolean());
        Assert.Equal("cpq_selection_locked", (await mandatory.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownLine.StatusCode);
        Assert.True((await notBoolean.ReadJsonAsync()).HasError($"selections.{lines["Support"]}"));
        Assert.True((await badKey.ReadJsonAsync()).HasError("selections.nope"));
        Assert.True((await missing.ReadJsonAsync()).HasError("selections"));
        var detail = (await quote.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("negotiating", 250m), (detail.GetProperty("status").GetString(), detail.GetProperty("totals").GetProperty("net").AsDecimal()));
    }

    [Fact]
    public async Task Signature_BySimpleCode_AcceptsTheQuote_AndServesTheSignedDocuments()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqSign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(owner);
        var lines = await LinesAsync(sent.Token);
        _ = await PublicAsync(HttpMethod.Put, $"{Portal}/{sent.Token}/selections", new { selections = new Dictionary<string, bool> { [lines["Support"]] = true } });

        using var noConsent = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature", new { signer_name = "Jane Buyer" });
        using var refused = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature", new { signer_name = "Jane Buyer", consent = false });
        using var started = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature", new { signer_name = "Jane Buyer", signer_role = "CFO", consent = true });
        var step = (await started.ReadJsonAsync()).GetProperty("data");
        var envelope = step.GetProperty("envelope_id").GetString();
        var code = factory.Sender.LastCodeOf(sent.Number);
        var wrong = string.Equals(code, "111111", StringComparison.Ordinal) ? "222222" : "111111";
        using var badCode = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature/complete", new { envelope_id = envelope, otp = wrong });
        using var shortCode = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature/complete", new { envelope_id = envelope, otp = "12" });
        using var noEnvelope = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature/complete", new { envelope_id = Guid.NewGuid(), otp = code });
        using var done = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature/complete", new { envelope_id = envelope, otp = code });
        var summary = (await done.ReadJsonAsync()).GetProperty("data");
        using var repeated = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature/complete", new { envelope_id = envelope, otp = code });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noConsent.StatusCode);
        Assert.True((await noConsent.ReadJsonAsync()).HasError("consent"));
        Assert.True((await refused.ReadJsonAsync()).HasError("consent"));
        Assert.Equal(HttpStatusCode.OK, started.StatusCode);
        Assert.True(step.GetProperty("otp_sent").GetBoolean());
        Assert.Equal("email", step.GetProperty("channel").GetString());
        Assert.Equal("buyer@acme.test", factory.Sender.LastDestinationOf(sent.Number));
        Assert.True((await badCode.ReadJsonAsync()).HasError("otp"));
        Assert.True((await shortCode.ReadJsonAsync()).HasError("otp"));
        Assert.Equal(HttpStatusCode.NotFound, noEnvelope.StatusCode);
        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
        Assert.Equal("accepted", summary.GetProperty("status").GetString());
        Assert.Matches("^[0-9a-f]{64}$", summary.GetProperty("signed_document_hash").GetString());
        Assert.Matches("^[0-9a-f]{64}$", summary.GetProperty("audit_certificate_hash").GetString());
        Assert.Equal(summary.GetRawText(), (await repeated.ReadJsonAsync()).GetProperty("data").GetRawText());

        using var proposal = await Public().GetAtAsync($"{Portal}/{sent.Token}/documents/proposal");
        using var certificate = await Public().GetAtAsync($"{Portal}/{sent.Token}/documents/certificate");
        using var other = await Public().GetAtAsync($"{Portal}/{sent.Token}/documents/other");
        var pdf = Encoding.Latin1.GetString(await proposal.Content.ReadAsByteArrayAsync());
        using var internalDocument = await owner.GetAtAsync($"{Root}/{sent.Id}/documents/proposal");
        using var accepted = await owner.GetAtAsync($"{Root}/{sent.Id}");
        using var afterwards = await PublicAsync(HttpMethod.Put, $"{Portal}/{sent.Token}/selections", new { selections = new Dictionary<string, bool>() });
        using var shown = await Public().GetAtAsync($"{Portal}/{sent.Token}");

        Assert.Equal(HttpStatusCode.OK, proposal.StatusCode);
        Assert.Equal("application/pdf", proposal.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF", pdf, StringComparison.Ordinal);
        Assert.Contains("Support", pdf, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, certificate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.OK, internalDocument.StatusCode);
        var detail = (await accepted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("accepted", detail.GetProperty("status").GetString());
        Assert.Equal(250m, detail.GetProperty("totals").GetProperty("net").AsDecimal());
        Assert.Contains("signed", detail.GetProperty("audit_events").EnumerateArray().Select(e => e.GetProperty("event").GetString()));
        Assert.Equal("signed", detail.GetProperty("signature_envelopes")[0].GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, afterwards.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.True((await shown.ReadJsonAsync()).GetProperty("data").GetProperty("has_signed_document").GetBoolean());
    }

    [Fact]
    public async Task Signature_ByAnAdvancedProvider_IsCompletedByTheAuthenticatedCallback()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqTsp");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(owner, level: "aes");

        using var started = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature", new { signer_name = "Jane Buyer", consent = true });
        var step = (await started.ReadJsonAsync()).GetProperty("data");
        var reference = step.GetProperty("provider_reference").GetString()!;
        var payload = "{\"reference\":\"" + reference + "\",\"status\":\"completed\",\"level\":\"aes\",\"certificate_serial\":\"SN-7\"}";

        using var forged = await WebhookAsync(payload, "deadbeef");
        using var pending = await WebhookAsync("{\"reference\":\"" + reference + "\",\"status\":\"pending\"}", Sign("{\"reference\":\"" + reference + "\",\"status\":\"pending\"}"));
        using var unknown = await WebhookAsync(/*lang=json,strict*/ "{\"reference\":\"tsp_unknown\",\"status\":\"completed\"}", Sign(/*lang=json,strict*/ "{\"reference\":\"tsp_unknown\",\"status\":\"completed\"}"));
        using var garbage = await WebhookAsync("garbage", Sign("garbage"));
        using var accepted = await WebhookAsync(payload, Sign(payload));
        using var repeated = await WebhookAsync(payload, Sign(payload));
        using var detail = await owner.GetAtAsync($"{Root}/{sent.Id}");

        Assert.Equal(HttpStatusCode.OK, started.StatusCode);
        Assert.StartsWith("https://tsp.test/sign?reference=tsp_", step.GetProperty("redirect_url").GetString(), StringComparison.Ordinal);
        Assert.False(step.TryGetProperty("otp_sent", out var sentFlag) && sentFlag.ValueKind == JsonValueKind.True);
        Assert.Equal(HttpStatusCode.Forbidden, forged.StatusCode);
        Assert.Equal("cpq_signature_callback_rejected", (await forged.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, pending.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, garbage.StatusCode);
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
        Assert.Equal("accepted", (await accepted.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, repeated.StatusCode);
        Assert.Equal("accepted", (await detail.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Signature_WithoutADestinationForTheCode_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqNoDestination");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(owner, email: null);

        using var response = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature", new { signer_name = "Jane Buyer", consent = true });
        using var invalid = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/signature", new { signer_name = "Jane Buyer", consent = true, otp_channel = "pigeon", signer_email = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("signer_email"));
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("otp_channel"));
        Assert.True(errors.HasError("signer_email"));
    }

    [Fact]
    public async Task Reject_ClosesTheProposalWithTheReason_AndALaterRevisionIsPossible()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqReject");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(owner);

        using var noReason = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/reject", new { });
        using var tooShort = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/reject", new { reason = "no" });
        using var rejected = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/reject", new { reason = "Too expensive" });
        using var again = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/reject", new { reason = "Still no" });
        using var detail = await owner.GetAtAsync($"{Root}/{sent.Id}");
        using var revision = await owner.PostAsJsonAsync($"{Root}/{sent.Id}/revisions", new { });

        Assert.True((await noReason.ReadJsonAsync()).HasError("reason"));
        Assert.True((await tooShort.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("rejected", (await rejected.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal("rejected", (await detail.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Created, revision.StatusCode);
    }

    [Fact]
    public async Task Comments_AreStoredOnTheProposal_AndShownToBothSides()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqComments");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var sent = await SendAsync(owner);
        var lines = await LinesAsync(sent.Token);

        using var missing = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/comments", new { });
        using var badLine = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/comments", new { body = "Hi", line_id = "nope" });
        using var posted = await PublicAsync(HttpMethod.Post, $"{Portal}/{sent.Token}/comments", new { body = "Is support included?", line_id = lines["Support"], author_name = "Jane" });
        using var shown = await Public().GetAtAsync($"{Portal}/{sent.Token}");
        using var detail = await owner.GetAtAsync($"{Root}/{sent.Id}");

        Assert.True((await missing.ReadJsonAsync()).HasError("body"));
        Assert.True((await badLine.ReadJsonAsync()).HasError("line_id"));
        Assert.Equal(HttpStatusCode.Created, posted.StatusCode);
        Assert.False(string.IsNullOrEmpty((await posted.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()));
        var comment = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("comments")[0];
        Assert.Equal(("Is support included?", "customer"), (comment.GetProperty("body").GetString(), comment.GetProperty("author_type").GetString()));
        Assert.Equal("Jane", (await detail.ReadJsonAsync()).GetProperty("data").GetProperty("comments")[0].GetProperty("author_name").GetString());
    }

    [Fact]
    public async Task Webhook_WithoutABody_IsForbidden()
    {
        using var response = await WebhookAsync(string.Empty, Sign(string.Empty));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static string Sign(string payload) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(QuoteProposalFactory.WebhookSecret), Encoding.UTF8.GetBytes(payload)));

    private static object Draft(string level, string? email) =>
        new
        {
            customer_name = "Acme SA",
            customer_email = email,
            customer_phone = "+41790000000",
            signature_level = level,
            lines = new object[]
            {
                new { line_type = "product", description = "Server", quantity = 2m, unit_price = 100m, unit_cost = 60m, tax_rate = 0m },
                new { line_type = "product", description = "Support", quantity = 1m, unit_price = 50m, unit_cost = 20m, tax_rate = 0m, selection_mode = "optional", is_default_selected = false },
            },
        };

    private static async Task<Sent> SendAsync(HttpClient owner, bool pin = false, string level = "ses_otp", string? email = "buyer@acme.test")
    {
        var created = await owner.CreateAsync(Root, Draft(level, email));
        using var issued = await owner.PostAsJsonAsync($"{Root}/{created.Id()}/issue", new { use_pin = pin });
        var data = (await issued.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, issued.StatusCode);
        return new Sent(created.Id(), created.GetProperty("quote_number").GetString()!, data.GetProperty("portal_token").GetString()!, data.TryGetProperty("pin", out var pinValue) ? pinValue.GetString() : null);
    }

    private HttpClient Public() => factory.CreateHttpsClient(handleCookies: false);

    private async Task<HttpResponseMessage> PublicAsync(HttpMethod method, string path, object? body, string? session = null)
    {
        var client = Public();
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        if (session is not null)
        {
            request.Headers.Add(SessionHeader, session);
        }

        return await client.SendAsync(request);
    }

    private async Task<HttpResponseMessage> WebhookAsync(string payload, string signature)
    {
        var client = Public();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/public/signature-webhooks") { Content = new StringContent(payload, Encoding.UTF8, "application/json") };
        request.Headers.Add("X-Signature", signature);
        return await client.SendAsync(request);
    }

    private async Task<Dictionary<string, string>> LinesAsync(string token)
    {
        using var response = await Public().GetAtAsync($"{Portal}/{token}");
        var page = (await response.ReadJsonAsync()).GetProperty("data");
        return page.GetProperty("lines").EnumerateArray().ToDictionary(l => l.GetProperty("description").GetString()!, l => l.Id(), StringComparer.Ordinal);
    }

    private sealed record Sent(string Id, string Number, string Token, string? Pin)
    {
        public async Task<HttpResponseMessage> LockAsync(CpqProposalPortalTests tests)
        {
            for (var attempt = 0; attempt < 5; attempt++)
            {
                using var wrong = await tests.PublicAsync(HttpMethod.Post, $"{Portal}/{Token}/verify-pin", new { pin = "bad-pin" });
            }

            return await tests.PublicAsync(HttpMethod.Post, $"{Portal}/{Token}/verify-pin", new { pin = Pin });
        }
    }
}
