// <copyright file="QuoteSignatureLinksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class QuoteSignatureLinksTests(CpqTestSupport.OpenFactory factory) : IClassFixture<CpqTestSupport.OpenFactory>
{
    private const string Quotes = CpqTestSupport.Quotes;

    [Fact]
    public async Task Store_CreatesAOneTimeTokenAndOnlyItsHashIsKept()
    {
        var world = await factory.SeedCatalogWorldAsync("Links");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = (await client.CreateQuoteAsync(contact)).Id();

        var link = await client.CreateLinkAsync(quote, "de", 48);
        using var list = await client.GetAtAsync($"{Quotes}/{quote}/signature-requests");
        var token = link.GetProperty("token").GetString()!;
        var request = link.GetProperty("request");
        var listed = Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        Assert.Equal(64, token.Length);
        Assert.Equal("/quote-signature/" + token, link.GetProperty("path").GetString());
        Assert.Equal("https://app.example.test/quote-signature/" + token, link.GetProperty("url").GetString());
        Assert.Equal(("de", "pending", quote), (request.GetProperty("locale").GetString(), request.GetProperty("status").GetString(), request.GetProperty("quote_id").GetString()));
        Assert.True(request.GetProperty("expires_at").GetDateTime() > DateTime.UtcNow.AddHours(47));
        Assert.Equal(request.Id(), listed.Id());
        Assert.False(listed.TryGetProperty("token", out _));
        Assert.False(listed.TryGetProperty("token_hash", out _));
        Assert.False(listed.TryGetProperty("signature_data", out _));
        Assert.Equal(0, listed.GetProperty("selected_optional_item_ids").GetArrayLength());
    }

    [Fact]
    public async Task Store_WithoutAValidityUsesSevenDays()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksDefault");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = (await client.CreateQuoteAsync(contact)).Id();

        var link = await client.CreateLinkAsync(quote);

        var expires = link.GetProperty("request").GetProperty("expires_at").GetDateTime();
        Assert.InRange(expires, DateTime.UtcNow.AddHours(167), DateTime.UtcNow.AddHours(169));
    }

    [Fact]
    public async Task Store_WithInvalidFieldsReportsEveryError()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Quotes}/{(await client.CreateQuoteAsync(contact)).Id()}/signature-links";

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var unsupported = await client.PostAsJsonAsync(path, new { locale = "es" });
        using var typed = await client.PostAsJsonAsync(path, new { locale = 5, validity_hours = "soon" });
        using var low = await client.PostAsJsonAsync(path, new { locale = "it", validity_hours = 0 });
        using var high = await client.PostAsJsonAsync(path, new { locale = "it", validity_hours = 2161 });

        foreach (var response in new[] { empty, unsupported, typed, low, high })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.True((await empty.ReadJsonAsync()).HasError("locale"));
        Assert.True((await unsupported.ReadJsonAsync()).HasError("locale"));
        Assert.True((await typed.ReadJsonAsync()).HasError("validity_hours"));
        Assert.True((await low.ReadJsonAsync()).HasError("validity_hours"));
        Assert.True((await high.ReadJsonAsync()).HasError("validity_hours"));
    }

    [Fact]
    public async Task Store_IsRefusedForAQuoteThatCannotBeSignedOrWasAlreadyAccepted()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksStatus");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rejected = (await client.CreateQuoteAsync(contact)).Id();
        var accepted = (await client.CreateQuoteAsync(contact)).Id();
        _ = await factory.ChangeQuoteAsync(rejected, q => q.Reject("no"));
        _ = await factory.ChangeQuoteAsync(accepted, q => q.Accept(DateTime.UtcNow));

        using var notSignable = await client.PostAsJsonAsync($"{Quotes}/{rejected}/signature-links", new { locale = "it" });
        using var locked = await client.PostAsJsonAsync($"{Quotes}/{accepted}/signature-links", new { locale = "it" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notSignable.StatusCode);
        Assert.True((await notSignable.ReadJsonAsync()).HasError("quote"));
        Assert.Equal(HttpStatusCode.Forbidden, locked.StatusCode);
    }

    [Fact]
    public async Task Store_IsRefusedWhileTheQuoteNeedsAnApprovalItHasNot()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksApproval");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(CpqTestSupport.Tiers, CpqTestSupport.TierBody(1, maxLine: 10m));
        var quote = await client.CreateDiscountedQuoteAsync(contact);

        using var refused = await client.PostAsJsonAsync($"{Quotes}/{quote}/signature-links", new { locale = "it" });
        _ = await factory.ApproveAsync(world.Tenant, quote, 1);
        using var allowed = await client.PostAsJsonAsync($"{Quotes}/{quote}/signature-links", new { locale = "it" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.True((await refused.ReadJsonAsync()).HasError("quote"));
        Assert.Equal(HttpStatusCode.Created, allowed.StatusCode);
    }

    [Fact]
    public async Task Revoke_ClosesAPendingLinkSoTheCustomerCannotOpenIt()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksRevoke");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var quote = (await client.CreateQuoteAsync(contact)).Id();
        var link = await client.CreateLinkAsync(quote);
        var id = link.GetProperty("request").Id();
        var token = link.GetProperty("token").GetString()!;

        using var revoke = await client.PostAsJsonAsync($"{Quotes}/{quote}/signature-requests/{id}/revoke", new { });
        using var again = await client.PostAsJsonAsync($"{Quotes}/{quote}/signature-requests/{id}/revoke", new { });
        using var page = await anonymous.GetAtAsync(CpqTestSupport.PublicPath(token));

        Assert.Equal(HttpStatusCode.OK, revoke.StatusCode);
        Assert.Equal("revoked", (await revoke.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, page.StatusCode);
        Assert.True((await page.ReadJsonAsync()).HasError("token"));
    }

    [Fact]
    public async Task Verify_IsTrueForTheQuoteAsSignedAndFalseOnceItChanged()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksVerify");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var quote = (await client.CreateQuoteAsync(contact)).Id();
        var link = await client.CreateLinkAsync(quote);
        var id = link.GetProperty("request").Id();
        var verify = $"{Quotes}/{quote}/signature-requests/{id}/verify";

        using var beforeSigning = await client.GetAtAsync(verify);
        using var signed = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(link.GetProperty("token").GetString()!) + "/sign", CpqTestSupport.SignBody());
        using var intact = await client.GetAtAsync(verify);
        _ = await factory.ChangeQuoteAsync(quote, q => q.SetTotals(1m, 0m, 1m, 0m, 1m));
        using var changed = await client.GetAtAsync(verify);
        var intactData = (await intact.ReadJsonAsync()).GetProperty("data");

        Assert.False((await beforeSigning.ReadJsonAsync()).GetProperty("data").GetProperty("valid").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.True(intactData.GetProperty("valid").GetBoolean());
        Assert.Equal(intactData.GetProperty("expected_hash").GetString(), intactData.GetProperty("actual_hash").GetString());
        Assert.False((await changed.ReadJsonAsync()).GetProperty("data").GetProperty("valid").GetBoolean());
    }

    [Fact]
    public async Task Signed_LinkShowsTheAuditTrailToTheCompany()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksAudit");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var quote = (await client.CreateQuoteAsync(contact)).Id();
        var link = await client.CreateLinkAsync(quote);
        using var signed = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(link.GetProperty("token").GetString()!) + "/sign", CpqTestSupport.SignBody());

        using var list = await client.GetAtAsync($"{Quotes}/{quote}/signature-requests");
        using var show = await client.GetAtAsync($"{Quotes}/{quote}");
        var row = Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        Assert.Equal("signed", row.GetProperty("status").GetString());
        Assert.Equal(("Jane Doe", "CEO", "PO-7", "typed"), (row.GetProperty("signer_name").GetString(), row.GetProperty("signer_role").GetString(), row.GetProperty("purchase_order_number").GetString(), row.GetProperty("signature_type").GetString()));
        Assert.Equal(64, row.GetProperty("payload_hash").GetString()!.Length);
        Assert.Equal(64, row.GetProperty("pdf_hash").GetString()!.Length);
        Assert.NotEqual(JsonValueKind.Null, row.GetProperty("signed_at").ValueKind);
        Assert.Equal("accepted", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Routes_OfAnUnknownQuoteOrRequestAreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksMissing");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = (await client.CreateQuoteAsync(contact)).Id();
        var unknown = Guid.CreateVersion7();

        using var store = await client.PostAsJsonAsync($"{Quotes}/{unknown}/signature-links", new { locale = "it" });
        using var list = await client.GetAtAsync($"{Quotes}/{unknown}/signature-requests");
        using var revoke = await client.PostAsJsonAsync($"{Quotes}/{quote}/signature-requests/{unknown}/revoke", new { });
        using var verify = await client.GetAtAsync($"{Quotes}/{quote}/signature-requests/{unknown}/verify");

        Assert.Equal(HttpStatusCode.NotFound, store.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, list.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, revoke.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, verify.StatusCode);
    }

    [Fact]
    public async Task OtherTenants_CannotCreateSeeRevokeOrVerifyTheLinks()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksOwner");
        var other = await factory.SeedCatalogWorldAsync("LinksOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();
        var id = (await owner.CreateLinkAsync(quote)).GetProperty("request").Id();

        using var store = await intruder.PostAsJsonAsync($"{Quotes}/{quote}/signature-links", new { locale = "it" });
        using var list = await intruder.GetAtAsync($"{Quotes}/{quote}/signature-requests");
        using var revoke = await intruder.PostAsJsonAsync($"{Quotes}/{quote}/signature-requests/{id}/revoke", new { });
        using var verify = await intruder.GetAtAsync($"{Quotes}/{quote}/signature-requests/{id}/verify");

        Assert.Equal(HttpStatusCode.NotFound, store.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, list.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, revoke.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, verify.StatusCode);
    }

    [Fact]
    public async Task Anonymous_IsUnauthorizedAndTheModuleGuardsTheRoutes()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksGuard");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();
        var id = (await owner.CreateLinkAsync(quote)).GetProperty("request").Id();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousList = await anonymous.GetAtAsync($"{Quotes}/{quote}/signature-requests");
        using var anonymousStore = await anonymous.PostAsJsonAsync($"{Quotes}/{quote}/signature-links", new { locale = "it" });
        using var deniedList = await denied.GetAtAsync($"{Quotes}/{quote}/signature-requests");
        using var readerList = await reader.GetAtAsync($"{Quotes}/{quote}/signature-requests");
        using var readerVerify = await reader.GetAtAsync($"{Quotes}/{quote}/signature-requests/{id}/verify");
        using var readerStore = await reader.PostAsJsonAsync($"{Quotes}/{quote}/signature-links", new { locale = "it" });
        using var readerRevoke = await reader.PostAsJsonAsync($"{Quotes}/{quote}/signature-requests/{id}/revoke", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerVerify.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRevoke.StatusCode);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("LinksIdem");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = (await client.CreateQuoteAsync(contact)).Id();
        var key = "link-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync($"{Quotes}/{quote}/signature-links", new { locale = "it" }, key);
        using var replay = await client.PostIdempotentAsync($"{Quotes}/{quote}/signature-links", new { locale = "it" }, key);
        using var list = await client.GetAtAsync($"{Quotes}/{quote}/signature-requests");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("token").GetString(),
            (await replay.ReadJsonAsync()).GetProperty("data").GetProperty("token").GetString());
        Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }
}
