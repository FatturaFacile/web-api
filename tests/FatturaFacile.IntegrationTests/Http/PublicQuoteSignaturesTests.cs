// <copyright file="PublicQuoteSignaturesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PublicQuoteSignaturesTests(CpqTestSupport.OpenFactory factory) : IClassFixture<CpqTestSupport.OpenFactory>
{
    private const string Quotes = CpqTestSupport.Quotes;

    [Fact]
    public async Task Show_OpensTheQuoteForTheCustomerWithoutCostsOrMargin()
    {
        var (_, quote, token) = await NewLinkAsync("PublicShow", CpqTestSupport.QuoteWithOptionalLines);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync(CpqTestSupport.PublicPath(token));
        var page = (await response.ReadJsonAsync()).GetProperty("data");
        var items = page.GetProperty("quote").GetProperty("items");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("en", page.GetProperty("locale").GetString());
        Assert.Equal(JsonValueKind.String, page.GetProperty("expires_at").ValueKind);
        Assert.Equal(3, items.GetArrayLength());
        Assert.Equal("Red", items[0].GetProperty("specs")[0].GetString());
        Assert.Equal(0, items[1].GetProperty("specs").GetArrayLength());
        Assert.True(items[1].GetProperty("is_optional").GetBoolean());
        Assert.False(items[2].GetProperty("is_selected").GetBoolean());
        Assert.False(items[0].TryGetProperty("cost_price", out _));
        Assert.False(items[0].TryGetProperty("labor_cost", out _));
        Assert.True(page.GetProperty("quote").GetProperty("allow_optional_selection").GetBoolean());
        Assert.NotEmpty(quote);
    }

    [Fact]
    public async Task Pdf_IsServedInlineInTheLanguageOfTheLink()
    {
        var (_, _, token) = await NewLinkAsync("PublicPdf", CpqTestSupport.QuoteWithOptionalLines);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync(CpqTestSupport.PublicPath(token) + "/pdf");
        using var german = await anonymous.GetAtAsync(CpqTestSupport.PublicPath(token) + "/pdf?locale=de");
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var germanText = System.Text.Encoding.Latin1.GetString(await german.Content.ReadAsByteArrayAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("inline", response.Content.Headers.ContentDisposition?.DispositionType);
        Assert.StartsWith("%PDF", System.Text.Encoding.Latin1.GetString(bytes), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, german.StatusCode);
        Assert.StartsWith("%PDF", germanText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sign_WithATypedSignatureAcceptsTheQuoteAndTheLinkCannotBeUsedAgain()
    {
        var (owner, quote, token) = await NewLinkAsync("PublicSign", CpqTestSupport.QuoteWithOptionalLines);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var signed = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/sign", CpqTestSupport.SignBody());
        using var again = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/sign", CpqTestSupport.SignBody());
        using var show = await anonymous.GetAtAsync(CpqTestSupport.PublicPath(token));
        using var accepted = await owner.GetAtAsync($"{Quotes}/{quote}");
        var data = (await signed.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.Equal("signed", data.GetProperty("status").GetString());
        Assert.Equal("Jane Doe", data.GetProperty("signer_name").GetString());
        Assert.Equal(64, data.GetProperty("payload_hash").GetString()!.Length);
        Assert.Equal(64, data.GetProperty("pdf_hash").GetString()!.Length);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, show.StatusCode);
        var body = (await accepted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("accepted", body.GetProperty("status").GetString());
        Assert.Equal("Jane Doe", body.GetProperty("signed_by").GetString());
    }

    [Fact]
    public async Task Sign_WithADrawnSignatureKeepsTheImage()
    {
        var (owner, quote, token) = await NewLinkAsync("PublicDrawn");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var signed = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/sign", CpqTestSupport.SignBody("drawn", CpqTestSupport.PngBase64));
        using var accepted = await owner.GetAtAsync($"{Quotes}/{quote}");

        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.Equal("accepted", (await accepted.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Sign_AppliesTheOptionalLinesTheCustomerChose()
    {
        var (owner, quote, token) = await NewLinkAsync("PublicOptional", CpqTestSupport.QuoteWithOptionalLines);
        var before = (await (await owner.GetAtAsync($"{Quotes}/{quote}")).ReadJsonAsync()).GetProperty("data");
        var optionalB = before.GetProperty("items").EnumerateArray().Single(i => string.Equals(i.GetProperty("description").GetString(), "Extra B", StringComparison.Ordinal)).Id();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var signed = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/sign", CpqTestSupport.SignBody(selected: new[] { optionalB }));
        using var accepted = await owner.GetAtAsync($"{Quotes}/{quote}");
        var data = (await accepted.ReadJsonAsync()).GetProperty("data");
        var items = data.GetProperty("items").EnumerateArray().ToDictionary(i => i.GetProperty("description").GetString()!, i => i.GetProperty("is_selected").GetBoolean());

        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.Equal([optionalB], (await signed.ReadJsonAsync()).GetProperty("data").GetProperty("selected_optional_item_ids").EnumerateArray().Select(i => i.GetString()!));
        Assert.False(items["Extra A"]);
        Assert.True(items["Extra B"]);
        Assert.Equal(130m, data.GetProperty("total_net").AsDecimal());
    }

    [Fact]
    public async Task Sign_RefusesALineThatIsNotAnOptionalLineOfTheQuote()
    {
        var (owner, quote, token) = await NewLinkAsync("PublicUnknownLine", CpqTestSupport.QuoteWithOptionalLines);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var signed = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/sign", CpqTestSupport.SignBody(selected: new[] { Guid.NewGuid().ToString() }));
        using var show = await owner.GetAtAsync($"{Quotes}/{quote}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, signed.StatusCode);
        Assert.True((await signed.ReadJsonAsync()).HasError("selected_optional_item_ids"));
        Assert.Equal("draft", (await show.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Sign_WithInvalidFieldsReportsEveryError()
    {
        var (_, _, token) = await NewLinkAsync("PublicInvalid");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var path = CpqTestSupport.PublicPath(token) + "/sign";

        using var empty = await anonymous.PostAsJsonAsync(path, new { });
        using var badPng = await anonymous.PostAsJsonAsync(path, CpqTestSupport.SignBody("drawn", "bm90LWEtcG5n"));
        using var badType = await anonymous.PostAsJsonAsync(path, CpqTestSupport.SignBody("scribble"));
        using var badIds = await anonymous.PostAsJsonAsync(path, CpqTestSupport.SignBody(selected: new[] { "nope" }));
        using var notAccepted = await anonymous.PostAsJsonAsync(path, new { signer_name = "J", signer_role = "R", signature_type = "typed", signature_data = "J", accept_terms = false });
        using var typed = await anonymous.PostAsJsonAsync(path, new { signer_name = 5, signer_role = 5, signature_type = 5, signature_data = 5, accept_terms = "x" });
        var emptyBody = await empty.ReadJsonAsync();

        foreach (var field in new[] { "signer_name", "signer_role", "signature_type", "signature_data", "accept_terms" })
        {
            Assert.True(emptyBody.HasError(field), field);
        }

        Assert.True((await badPng.ReadJsonAsync()).HasError("signature_data"));
        Assert.True((await badType.ReadJsonAsync()).HasError("signature_type"));
        Assert.True((await badIds.ReadJsonAsync()).HasError("selected_optional_item_ids.0"));
        Assert.True((await notAccepted.ReadJsonAsync()).HasError("accept_terms"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
    }

    [Fact]
    public async Task RequestChanges_ClosesTheLinkAndTheCustomerCannotSignAnymore()
    {
        var (owner, quote, token) = await NewLinkAsync("PublicChanges");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/request-changes", new { });
        using var tooLong = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/request-changes", new { message = new string('m', 2001) });
        using var changes = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/request-changes", new { message = "Please lower the price" });
        using var sign = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/sign", CpqTestSupport.SignBody());
        using var list = await owner.GetAtAsync($"{Quotes}/{quote}/signature-requests");
        var row = Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        Assert.True((await empty.ReadJsonAsync()).HasError("message"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("message"));
        Assert.Equal(HttpStatusCode.OK, changes.StatusCode);
        Assert.Equal("changes_requested", (await changes.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sign.StatusCode);
        Assert.Equal("Please lower the price", row.GetProperty("change_request").GetString());
    }

    [Fact]
    public async Task UnknownAndExpiredLinks_AreRefusedOnEveryRoute()
    {
        var world = await factory.SeedCatalogWorldAsync("PublicExpired");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();
        _ = await factory.AddLinkAsync(world.Tenant, quote, "expired-token", DateTime.UtcNow.AddHours(-1));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        foreach (var token in new[] { "unknown-token", "expired-token" })
        {
            using var show = await anonymous.GetAtAsync(CpqTestSupport.PublicPath(token));
            using var pdf = await anonymous.GetAtAsync(CpqTestSupport.PublicPath(token) + "/pdf");
            using var sign = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/sign", CpqTestSupport.SignBody());
            using var changes = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/request-changes", new { message = "x" });

            foreach (var response in new[] { show, pdf, sign, changes })
            {
                Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
                Assert.True((await response.ReadJsonAsync()).HasError("token"));
            }
        }
    }

    [Fact]
    public async Task Sign_IsRefusedWhenTheQuoteIsPastItsValidity()
    {
        var world = await factory.SeedCatalogWorldAsync("PublicValidity");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();
        _ = await factory.ChangeQuoteAsync(quote, q => q.SetValidUntil(new DateOnly(2020, 1, 1)));
        var token = (await owner.CreateLinkAsync(quote)).GetProperty("token").GetString()!;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var sign = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/sign", CpqTestSupport.SignBody());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, sign.StatusCode);
        Assert.True((await sign.ReadJsonAsync()).HasError("quote"));
    }

    [Fact]
    public async Task Sign_IsRefusedWhenTheQuoteBecameUnsignableAfterTheLinkWasCreated()
    {
        var world = await factory.SeedCatalogWorldAsync("PublicUnsignable");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();
        var token = (await owner.CreateLinkAsync(quote)).GetProperty("token").GetString()!;
        _ = await factory.ChangeQuoteAsync(quote, q => q.Reject("changed mind"));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var sign = await anonymous.PostAsJsonAsync(CpqTestSupport.PublicPath(token) + "/sign", CpqTestSupport.SignBody());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, sign.StatusCode);
        Assert.True((await sign.ReadJsonAsync()).HasError("quote"));
    }

    [Fact]
    public async Task ATokenOfAnotherCompany_NeverOpensTheQuoteOfThisOne()
    {
        var world = await factory.SeedCatalogWorldAsync("PublicTenantA");
        var other = await factory.SeedCatalogWorldAsync("PublicTenantB");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Other");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();
        var foreignQuote = (await foreign.CreateQuoteAsync(foreignContact, description: "Foreign")).Id();
        var token = (await owner.CreateLinkAsync(quote)).GetProperty("token").GetString()!;
        var foreignToken = (await foreign.CreateLinkAsync(foreignQuote)).GetProperty("token").GetString()!;
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var first = await anonymous.GetAtAsync(CpqTestSupport.PublicPath(token));
        using var second = await anonymous.GetAtAsync(CpqTestSupport.PublicPath(foreignToken));
        var firstLine = (await first.ReadJsonAsync()).GetProperty("data").GetProperty("quote").GetProperty("items")[0].GetProperty("description").GetString();
        var secondLine = (await second.ReadJsonAsync()).GetProperty("data").GetProperty("quote").GetProperty("items")[0].GetProperty("description").GetString();

        Assert.Equal("Widget", firstLine);
        Assert.Equal("Foreign", secondLine);
    }

    private async Task<(HttpClient Owner, string Quote, string Token)> NewLinkAsync(string label, Func<Guid, object>? quoteBody = null)
    {
        var world = await factory.SeedCatalogWorldAsync(label);
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = quoteBody is null
            ? (await owner.CreateQuoteAsync(contact)).Id()
            : (await owner.CreateAsync(Quotes, quoteBody(contact))).Id();
        var link = await owner.CreateLinkAsync(quote, "en");
        return (owner, quote, link.GetProperty("token").GetString()!);
    }
}
