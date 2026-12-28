// <copyright file="FiscalRetailTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Commercial documents, corrispettivi and gift cards of fiscal retail over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class FiscalRetailTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/fiscal-retail";
    private const string Documents = Root + "/commercial-documents";
    private const string Cards = Root + "/pos/gift-cards";
    private const string Pos = "/api/v1/pos-terminal";

    /// <summary>Documents are numbered, corrected once and never for more than was sold.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Documents_AreIssued_Returned_Voided_AndTenantScoped()
    {
        var shop = await ShopAsync("FrDoc", quota: null);
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var reader = await factory.CreateBearerClientAsync(shop.Reader);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        using var anonymous = factory.CreateClient();

        using var unauthenticated = await anonymous.PostAsJsonAsync(Documents, Lines(3));
        using var forbidden = await reader.PostAsJsonAsync(Documents, Lines(3));
        using var invalid = await client.PostAsJsonAsync(Documents, new { });
        using var unknownSale = await client.PostAsJsonAsync(Documents, new { pos_sale_id = Guid.NewGuid() });
        var sale = await client.CreateAsync(Documents, Lines(3));
        var item = $"{Documents}/{sale.Id()}";
        var lineId = sale.GetProperty("lines")[0].GetProperty("id").GetGuid();
        using var hidden = await foreign.GetAtAsync(item);
        using var listed = await reader.GetAtAsync($"{Documents}?document_type=sale&gateway_status=simulated");
        using var badFilter = await reader.GetAtAsync($"{Documents}?document_type=other");
        using var notFailed = await client.PostAsJsonAsync($"{item}/retransmit", new { });
        using var tooMany = await client.PostAsJsonAsync($"{item}/return", new { lines = new[] { new { line_id = lineId, quantity = 4 } } });
        var part = await client.CreateAsync($"{item}/return", new { lines = new[] { new { line_id = lineId, quantity = 1 } } });
        var rest = await client.CreateAsync($"{item}/return", new { });
        using var nothingLeft = await client.PostAsJsonAsync($"{item}/return", new { });
        using var alreadyCorrected = await client.PostAsJsonAsync($"{item}/void", new { });
        using var notASale = await client.PostAsJsonAsync($"{Documents}/{part.Id()}/void", new { });
        using var missing = await client.PostAsJsonAsync($"{Documents}/{Guid.NewGuid()}/void", new { });
        var other = await client.CreateAsync(Documents, Lines(1));
        var voided = await client.CreateAsync($"{Documents}/{other.Id()}/void", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownSale.StatusCode);
        Assert.Equal("simulated", sale.GetProperty("gateway_status").GetString());
        Assert.Equal(36.60m, sale.GetProperty("total_gross").GetDecimal());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notFailed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(36.60m, part.GetProperty("total_gross").GetDecimal() + rest.GetProperty("total_gross").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothingLeft.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, alreadyCorrected.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notASale.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("void", voided.GetProperty("document_type").GetString());
    }

    /// <summary>A day is frozen once, then takes no more documents.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Corrispettivi_AreAddedUp_AndTheClosedDayTakesNoDocuments()
    {
        var shop = await ShopAsync("FrDay", quota: null);
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        var sale = await client.CreateAsync(Documents, Lines(2));
        var date = sale.GetProperty("issue_date").GetString()!;
        var day = $"{Root}/corrispettivi/daily/{date}";

        using var badDate = await client.GetAtAsync($"{Root}/corrispettivi/daily/yesterday");
        using var future = await client.PostAsJsonAsync($"{Root}/corrispettivi/daily/2999-01-01/close", new { });
        using var empty = await client.PostAsJsonAsync($"{Root}/corrispettivi/daily/2000-01-01/close", new { });
        using var open = await client.GetAtAsync(day);
        using var closed = await client.PostAsJsonAsync(day + "/close", new { });
        using var twice = await client.PostAsJsonAsync(day + "/close", new { });
        using var late = await client.PostAsJsonAsync(Documents, Lines(1));
        using var frozen = await client.GetAtAsync(day);
        using var register = await client.GetAtAsync($"{Root}/corrispettivi/register?year={date[..4]}&month={date[5..7]}");
        using var noPeriod = await client.GetAtAsync($"{Root}/corrispettivi/register");
        using var elsewhere = await foreign.GetAtAsync(day);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.False((await DataAsync(open)).GetProperty("closed").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
        Assert.True((await DataAsync(frozen)).GetProperty("closed").GetBoolean());
        Assert.Equal(24.40m, (await DataAsync(register)).GetProperty("totals").GetProperty("total_gross").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noPeriod.StatusCode);
        Assert.Equal(0, (await DataAsync(elsewhere)).GetProperty("rows").GetArrayLength());
    }

    /// <summary>The yearly document limit stops the issue.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Documents_StopAtTheYearlyLimit()
    {
        var shop = await ShopAsync("FrQuota", quota: 0.1m);
        using var client = await factory.CreateBearerClientAsync(shop.Owner);

        _ = await client.CreateAsync(Documents, Lines(1));
        using var over = await client.PostAsJsonAsync(Documents, Lines(1));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, over.StatusCode);
    }

    /// <summary>Gift cards are issued, spent once at the till and cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task GiftCards_AreIssued_SpentAtTheTill_AndCancelled()
    {
        var shop = await ShopAsync("FrCard", quota: null);
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        using var reader = await factory.CreateBearerClientAsync(shop.Reader);
        using var foreign = await factory.CreateBearerClientAsync(shop.Foreign);
        var session = await OpenTillAsync(client, shop);

        using var forbidden = await reader.PostAsJsonAsync(Cards, new { type = "gift_card", amount = 50 });
        using var invalid = await client.PostAsJsonAsync(Cards, new { type = "coupon", amount = 0 });
        var card = await client.CreateAsync(Cards, new { type = "gift_card", amount = 50, code = "gift-one" });
        using var taken = await client.PostAsJsonAsync(Cards, new { type = "voucher", amount = 5, code = "GIFT-ONE" });
        using var listed = await reader.GetAtAsync($"{Cards}?status=active&type=gift_card");
        using var found = await client.GetAtAsync($"{Cards}/lookup/gift-one");
        using var hidden = await foreign.GetAtAsync($"{Cards}/lookup/gift-one");
        using var atTill = await client.PostAsJsonAsync($"{Pos}/gift-cards/lookup", new { code = "GIFT-ONE" });
        _ = await client.CreateAsync($"{Pos}/orders/complete", CardSale(shop, session, "GIFT-ONE", 21.62m));
        using var spent = await client.GetAtAsync($"{Cards}/lookup/GIFT-ONE");
        var balance = (await DataAsync(spent)).GetProperty("balance").GetDecimal();
        using var cancelled = await client.PostAsJsonAsync($"{Cards}/{card.Id()}/cancel", new { });
        using var refused = await client.PostAsJsonAsync($"{Pos}/orders/complete", CardSale(shop, session, "GIFT-ONE", 21.62m));
        using var missing = await client.PostAsJsonAsync($"{Cards}/{Guid.NewGuid()}/cancel", new { });

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("GIFT-ONE", card.GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(1, (await DataAsync(listed)).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, atTill.StatusCode);
        Assert.Equal(28.38m, balance);
        Assert.Equal("cancelled", (await DataAsync(cancelled)).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>An Italian till issues the commercial document with the sale.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ItalianTill_IssuesTheCommercialDocument()
    {
        var shop = await ShopAsync("FrTill", quota: null);
        using var client = await factory.CreateBearerClientAsync(shop.Owner);
        var session = await OpenTillAsync(client, shop, "IT");
        var customer = await client.CreateAsync($"{Pos}/customers/quick", new { company_name = "Bar Rossi", vat_number = "IT12345678901" });

        var order = await client.CreateAsync($"{Pos}/orders/complete", new
        {
            client_offline_uuid = Guid.NewGuid(),
            pos_session_id = session,
            customer_id = customer.Id(),
            document_type = PosDocumentTypes.CommercialDocument,
            lines = new[] { new { product_id = shop.Product, quantity = 1 } },
            payments = new[] { new { tender_type = PosTenderTypes.CardEft, amount = 21.62m } },
        });
        var document = order.GetProperty("commercial_document_id").GetGuid();
        using var shown = await client.GetAtAsync($"{Documents}/{document}");
        var again = await client.PostAsJsonAsync(Documents, new { pos_sale_id = order.Id() });

        Assert.Equal(21.62m, (await DataAsync(shown)).GetProperty("total_gross").GetDecimal());
        Assert.Equal(document.ToString(), (await DataAsync(again)).Id());
        again.Dispose();
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("data");

    /// <summary>Lines of 10.00 plus 22% VAT: 12.20 a piece.</summary>
    /// <param name="quantity">The pieces.</param>
    /// <returns>The request body.</returns>
    private static object Lines(int quantity) => new
    {
        payment_method = "MP01",
        lines = new[] { new { description = "Coffee", quantity, unit_price = 10m, tax_rate = 22m } },
    };

    private static object CardSale(Shop shop, Guid session, string code, decimal amount) => new
    {
        client_offline_uuid = Guid.NewGuid(),
        pos_session_id = session,
        lines = new[] { new { product_id = shop.Product, quantity = 1 } },
        payments = new[] { new { tender_type = PosTenderTypes.GiftCard, amount, gift_card_code = code } },
    };

    private static async Task<Guid> OpenTillAsync(HttpClient client, Shop shop, string jurisdiction = "CH")
    {
        var terminal = await client.CreateAsync(Pos + "/terminals", new { terminal_code = "T1", name = "Counter", warehouse_id = shop.Warehouse, jurisdiction });
        var session = await client.CreateAsync(Pos + "/sessions", new { pos_terminal_id = terminal.Id(), opening_cash_float = 100 });
        return Guid.Parse(session.Id());
    }

    private async Task<Shop> ShopAsync(string label, decimal? quota)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var seeded = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            tenant.ChangeDocumentQuotaPoints(quota);
            var other = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var stranger = await TestData.AddUserAsync(ctx, $"{label}-foreign-{suffix}@api.test", activeTenantId: other.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            await TestData.AddMembershipAsync(ctx, other.Id, stranger.Id, TenantRoles.Owner);
            _ = await ctx.SaveChangesAsync();
            return (Tenant: tenant.Id, Owner: owner.Email!, Reader: reader.Email!, Foreign: stranger.Email!);
        });
        var year = DateTime.UtcNow.Year;
        _ = await factory.SeedPostingLedgerAsync(seeded.Tenant, year - 1, year + 1);
        await factory.SeedParityRateAsync(seeded.Tenant);
        var product = await factory.AddProductAsync(seeded.Tenant, "FR-" + suffix, "Coffee");
        var warehouse = await factory.AddStockAsync(seeded.Tenant, product, 10m);
        return new Shop(seeded.Owner, seeded.Reader, seeded.Foreign, product, warehouse);
    }

    private sealed record Shop(string Owner, string Reader, string Foreign, Guid Product, Guid Warehouse);
}
