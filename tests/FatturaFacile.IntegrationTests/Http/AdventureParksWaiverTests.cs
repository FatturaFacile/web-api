// <copyright file="AdventureParksWaiverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksWaiverTests(AdventureParksPublicFactory factory) : IClassFixture<AdventureParksPublicFactory>
{
    private const string Public = AdventureParksTestSupport.Root + "/public";

    private static readonly object Signer = new { full_name = "Mario Rossi", fiscal_code = "RSSMRA80A01H501U", phone = "+41790000000", email = "m@example.test", birth_date = "1980-01-01", height_cm = 178, weight_kg = 75 };

    [Theory]
    [InlineData("178", "75", "ADULT")]
    [InlineData("125", "28", "JUNIOR")]
    [InlineData("200", "120", "XL")]
    public async Task TheSizeRecommendation_NeedsNoSignIn(string height, string weight, string expected)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync($"{Public}/size-recommendation?height_cm={height}&weight_kg={weight}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("size").GetString());
    }

    [Fact]
    public async Task TheSizeRecommendation_RefusesMissingOrImplausibleMeasures()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var missing = await anonymous.GetAtAsync(Public + "/size-recommendation");
        using var implausible = await anonymous.GetAtAsync(Public + "/size-recommendation?height_cm=20&weight_kg=500");
        using var text = await anonymous.GetAtAsync(Public + "/size-recommendation?height_cm=tall&weight_kg=heavy");

        foreach (var response in new[] { missing, implausible, text })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            var errors = (await response.ReadJsonAsync()).GetProperty("errors");
            Assert.True(errors.TryGetProperty("height_cm", out _));
            Assert.True(errors.TryGetProperty("weight_kg", out _));
        }
    }

    [Fact]
    public async Task TheWaiverPage_ShowsTheBookingTheTextInTheRequestedLanguageAndTheSizeTable()
    {
        var (_, token, code, _) = await BookAsync("WaiverPage", ("ADULT", 1), ("JUNIOR", 1));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var italian = (await (await anonymous.GetAtAsync($"{Public}/waiver/{token}")).ReadJsonAsync()).GetProperty("data");
        var german = (await (await anonymous.GetAtAsync($"{Public}/waiver/{token}?locale=de")).ReadJsonAsync()).GetProperty("data");
        var french = (await (await anonymous.GetAtAsync($"{Public}/waiver/{token}?locale=FR")).ReadJsonAsync()).GetProperty("data");
        var english = (await (await anonymous.GetAtAsync($"{Public}/waiver/{token}?locale=en")).ReadJsonAsync()).GetProperty("data");
        var unsupported = (await (await anonymous.GetAtAsync($"{Public}/waiver/{token}?locale=es")).ReadJsonAsync()).GetProperty("data");
        var padded = (await (await anonymous.GetAtAsync($"{Public}/waiver/%20{token}%20")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(code, italian.GetProperty("ticket").GetProperty("booking_code").GetString());
        Assert.Equal(2, italian.GetProperty("ticket").GetProperty("headcount").GetInt32());
        Assert.False(italian.GetProperty("signed").GetBoolean());
        Assert.Equal(token, italian.GetProperty("qr_payload").GetString());
        Assert.Equal(("v1", "it"), (italian.GetProperty("waiver").GetProperty("version_id").GetString(), italian.GetProperty("waiver").GetProperty("locale").GetString()));
        Assert.Equal(["ADULT", "BABY", "JUNIOR", "XL"], italian.GetProperty("size_table").EnumerateArray().Select(r => r.GetProperty("size").GetString()).Order(StringComparer.Ordinal));
        Assert.NotEmpty(italian.GetProperty("waiver").GetProperty("template").GetProperty("body_html_paragraphs").EnumerateArray());
        Assert.NotEmpty(italian.GetProperty("waiver").GetProperty("template").GetProperty("rules").EnumerateArray());
        var titles = new[] { italian, german, french, english }.Select(page => page.GetProperty("waiver").GetProperty("template").GetProperty("title").GetString()).ToArray();
        Assert.Equal(4, titles.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(["de", "fr", "en", "it"], new[] { german, french, english, unsupported }.Select(page => page.GetProperty("waiver").GetProperty("locale").GetString()));
        Assert.Equal(token, padded.GetProperty("qr_payload").GetString());
    }

    [Fact]
    public async Task TheWaiverPage_FollowsTheLanguageHeaderWhenNoLocaleIsAsked()
    {
        var (_, token, _, _) = await BookAsync("WaiverHeader", ("ADULT", 1));
        using var german = factory.CreateHttpsClient(handleCookies: false);
        german.DefaultRequestHeaders.Add("X-Language-Code", "de");

        var page = (await (await german.GetAtAsync($"{Public}/waiver/{token}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal("de", page.GetProperty("waiver").GetProperty("locale").GetString());
    }

    [Fact]
    public async Task TheWaiverPage_PrefersTheOwnTextOfTheCompany_AndOtherCompaniesKeepTheStandardOne()
    {
        var (world, token, _, _) = await BookAsync("WaiverOwnText", ("ADULT", 1));
        var (_, otherToken, _, _) = await BookAsync("WaiverOtherText", ("ADULT", 1));
        await factory.InGlobalScopeAsync(async context =>
        {
            var own = new WaiverTemplate(AdventureParksDefaults.WaiverVersionId, "de") { Title = "Eigener Titel", Paragraphs = ["Eigener Absatz"], Rules = ["Eigene Regel"] };
            own.AssignTenant(world.Tenant);
            _ = context.Add(own);
            return await context.SaveChangesAsync();
        });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var mine = (await (await anonymous.GetAtAsync($"{Public}/waiver/{token}?locale=de")).ReadJsonAsync()).GetProperty("data").GetProperty("waiver").GetProperty("template");
        var theirs = (await (await anonymous.GetAtAsync($"{Public}/waiver/{otherToken}?locale=de")).ReadJsonAsync()).GetProperty("data").GetProperty("waiver").GetProperty("template");

        Assert.Equal("Eigener Titel", mine.GetProperty("title").GetString());
        Assert.Equal(["Eigener Absatz"], mine.GetProperty("body_html_paragraphs").EnumerateArray().Select(p => p.GetString()));
        Assert.NotEqual("Eigener Titel", theirs.GetProperty("title").GetString());
    }

    [Fact]
    public async Task AnUnknownLink_IsNotFound()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var page = await anonymous.GetAtAsync(Public + "/waiver/unknown-token");
        using var sign = await anonymous.PostAsJsonAsync(Public + "/waiver/unknown-token/sign", Body());

        Assert.Equal(HttpStatusCode.NotFound, page.StatusCode);
        Assert.Equal("ticket_not_found", await page.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, sign.StatusCode);
    }

    [Fact]
    public async Task Signing_RegistersTheGroupAndMovesTheTicketOn_AndATicketCanBeSignedOnlyOnce()
    {
        var (world, token, _, ticketId) = await BookAsync("WaiverSign", ("ADULT", 1), ("JUNIOR", 1));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        anonymous.DefaultRequestHeaders.UserAgent.ParseAdd("ParkVisitor/1.0");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var body = Body();

        using var signed = await anonymous.PostAsJsonAsync($"{Public}/waiver/{token}/sign", body);
        using var again = await anonymous.PostAsJsonAsync($"{Public}/waiver/{token}/sign", body);
        using var page = await anonymous.GetAtAsync($"{Public}/waiver/{token}");

        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        var data = (await signed.ReadJsonAsync()).GetProperty("data");
        Assert.True(data.GetProperty("signed").GetBoolean());
        Assert.Equal(token, data.GetProperty("qr_payload").GetString());
        var people = data.GetProperty("participants").EnumerateArray().ToList();
        Assert.Equal(["Mario Rossi", "Luca Rossi"], people.Select(p => p.GetProperty("full_name").GetString()));
        Assert.Equal(["ADULT", "JUNIOR"], people.Select(p => p.GetProperty("size").GetString()));
        Assert.Equal([false, true], people.Select(p => p.GetProperty("is_minor").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("waiver_already_signed", await again.ProblemCodeAsync());
        Assert.True((await page.ReadJsonAsync()).GetProperty("data").GetProperty("signed").GetBoolean());

        var ticket = (await (await manager.GetAtAsync($"{AdventureParksTestSupport.Root}/tickets/{ticketId}")).ReadJsonAsync()).GetProperty("data");
        Assert.Equal("WAIVER_SIGNED", ticket.GetProperty("status").GetString());
        Assert.True(ticket.GetProperty("waiver_signed").GetBoolean());
        Assert.Equal(2, ticket.GetProperty("participants").GetArrayLength());

        var ticketGuid = Guid.Parse(ticketId);
        var row = await factory.InGlobalScopeAsync(context => context.Set<SafetyWaiver>().IgnoreQueryFilters().SingleAsync(w => w.TicketId == ticketGuid));
        Assert.Equal(world.Tenant, row.TenantId);
        Assert.Equal(("Mario Rossi", "it", true, "v1"), (row.SignerFullName, row.Locale, row.AcceptedRules, row.WaiverVersionId));
        Assert.Equal("ParkVisitor/1.0", row.UserAgent);
        Assert.Equal("RSSMRA80A01H501U", row.SignerFiscalCode);
    }

    [Fact]
    public async Task Signing_KeepsEachCompanyToItsOwnTickets()
    {
        var (first, firstToken, _, _) = await BookAsync("WaiverTenantA", ("ADULT", 1));
        var (second, secondToken, _, _) = await BookAsync("WaiverTenantB", ("ADULT", 1));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var a = await anonymous.PostAsJsonAsync($"{Public}/waiver/{firstToken}/sign", Body(minors: 0));
        using var b = await anonymous.PostAsJsonAsync($"{Public}/waiver/{secondToken}/sign", Body(minors: 0, locale: "de"));
        var rows = await factory.InGlobalScopeAsync(context => context.Set<SafetyWaiver>().IgnoreQueryFilters().Where(w => w.TenantId == first.Tenant || w.TenantId == second.Tenant).ToListAsync());

        Assert.Equal(HttpStatusCode.OK, a.StatusCode);
        Assert.Equal(HttpStatusCode.OK, b.StatusCode);
        Assert.Equal(2, rows.Count);
        Assert.Equal(["de", "it"], rows.OrderBy(w => w.Locale, StringComparer.Ordinal).Select(w => w.Locale));
        Assert.Equal(new[] { first.Tenant, second.Tenant }.Order(), rows.Select(w => w.TenantId!.Value).Order());
    }

    [Fact]
    public async Task Signing_RefusesAWrongHeadcountAndBadData_WithoutChangingTheTicket()
    {
        var (world, token, _, ticketId) = await BookAsync("WaiverInvalid", ("ADULT", 2));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);

        using var mismatch = await anonymous.PostAsJsonAsync($"{Public}/waiver/{token}/sign", Body(minors: 0));
        using var empty = await anonymous.PostAsJsonAsync($"{Public}/waiver/{token}/sign", new { });
        using var broken = await anonymous.PostAsJsonAsync(
            $"{Public}/waiver/{token}/sign",
            new
            {
                signer = new { full_name = "x", email = "not-an-email", height_cm = 20, weight_kg = 500 },
                minors = new[] { new { full_name = string.Empty, birth_date = "2999-01-01" } },
                signature_data = "plain text",
                accepted_rules = false,
                locale = "xx",
            });
        using var typed = await anonymous.PostAsJsonAsync($"{Public}/waiver/{token}/sign", new { signer = "me", minors = "none", signature_data = 5, accepted_rules = "yes" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        var refusal = await mismatch.ReadJsonAsync();
        Assert.Equal("headcount_mismatch", refusal.GetProperty("code").GetString());
        Assert.Equal((2, 1), (refusal.GetProperty("context").GetProperty("expected").GetInt32(), refusal.GetProperty("context").GetProperty("given").GetInt32()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var required = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "signer", "signature_data", "accepted_rules" })
        {
            Assert.True(required.TryGetProperty(field, out _), field);
        }

        var errors = (await broken.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "signer.fiscal_code", "signer.phone", "signer.email", "signer.height_cm", "signer.weight_kg", "minors.0.full_name", "minors.0.birth_date", "minors.0.height_cm", "minors.0.weight_kg", "signature_data", "accepted_rules", "locale" })
        {
            Assert.True(errors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        var typeErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "signer", "minors", "signature_data", "accepted_rules" })
        {
            Assert.True(typeErrors.TryGetProperty(field, out _), field);
        }

        var ticket = (await (await manager.GetAtAsync($"{AdventureParksTestSupport.Root}/tickets/{ticketId}")).ReadJsonAsync()).GetProperty("data");
        Assert.Equal("BOOKED", ticket.GetProperty("status").GetString());
        Assert.Equal(0, ticket.GetProperty("participants").GetArrayLength());
    }

    [Fact]
    public async Task Signing_NeedsNoCsrfTokenEvenWithCookies()
    {
        var (_, token, _, _) = await BookAsync("WaiverCsrf", ("ADULT", 1));
        using var browser = factory.CreateHttpsClient();

        using var response = await browser.PostAsJsonAsync($"{Public}/waiver/{token}/sign", Body(minors: 0));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static object Body(int minors = 1, string locale = "it") => new
    {
        signer = Signer,
        minors = Enumerable.Range(0, minors).Select(_ => new { full_name = "Luca Rossi", birth_date = "2015-05-05", height_cm = 125, weight_kg = 28 }).ToArray(),
        signature_data = "data:image/png;base64,iVBORw0KGgo=",
        accepted_rules = true,
        locale,
    };

    private async Task<(AdventureParksWorld World, string Token, string Code, string Id)> BookAsync(string label, params (string Size, int Quantity)[] lines)
    {
        var world = await factory.SeedAdventureParksWorldAsync(label);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        foreach (var (size, quantity) in lines)
        {
            _ = await manager.StockHarnessesAsync(size, quantity, size[..2]);
        }

        var slot = await manager.CreateSlotAsync("09:30", "11:30");
        var ticket = await manager.BookAsync(slot.Id(), AdventureParksDeskSupport.Tomorrow(), lines);
        return (world, ticket.GetProperty("public_token").GetString()!, ticket.GetProperty("booking_code").GetString()!, ticket.Id());
    }
}
