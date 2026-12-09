// <copyright file="InvoiceFollowUpRoutesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP tests of the QR-bill, customs origin, cross-border readiness and reminder routes of the sales invoices.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class InvoiceFollowUpRoutesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicesTestSupport.Root;

    [Fact]
    public async Task QrBill_IsProducedByTheThreeRoutes()
    {
        var (world, client, id) = await ArrangeAsync("InvQr", "IT");
        using var owner = client;

        using var unavailable = await owner.GetAtAsync($"{Root}/{id}/qr-bill");
        _ = await factory.UseSwissPaymentsAsync(world.Tenant);
        using var shown = await owner.GetAtAsync($"{Root}/{id}/qr-bill");
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        using var generated = await owner.PostAsJsonAsync($"{Root}/{id}/generate-qr-bill", new { });
        using var downloaded = await owner.GetAtAsync($"{Root}/{id}/download-qr-bill");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unavailable.StatusCode);
        Assert.Equal("qr_bill_missing_creditor_iban", (await unavailable.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal("QRR", data.GetProperty("reference_type").GetString());
        Assert.Equal(InvoiceExtrasTestSupport.QrIban, data.GetProperty("iban").GetString());
        Assert.Equal(122m, data.GetProperty("amount").GetDecimal());
        Assert.StartsWith("SPC\n", data.GetProperty("payload").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("data:image/png;base64,", data.GetProperty("png").GetString(), StringComparison.Ordinal);
        Assert.Equal(["Cliente InvQr", "Via Milano 2", "20100 Milano"], data.GetProperty("debtor_lines").EnumerateArray().Select(l => l.GetString()));
        Assert.Equal(HttpStatusCode.OK, generated.StatusCode);
        Assert.Equal("true", Assert.Single(generated.Headers.GetValues("X-Deprecated")));
        Assert.Equal(HttpStatusCode.OK, downloaded.StatusCode);
        Assert.Equal("image/svg+xml", downloaded.Content.Headers.ContentType!.MediaType);
        Assert.Contains("successor-version", Assert.Single(downloaded.Headers.GetValues("Link")), StringComparison.Ordinal);
        Assert.StartsWith("<svg", await downloaded.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task CustomsOrigin_PreviewsThenStoresTheDeclaration()
    {
        var (world, client, _) = await ArrangeAsync("InvOrigin", "NO");
        using var owner = client;
        _ = await factory.UseSwissPaymentsAsync(world.Tenant);
        var agreement = await factory.AddAgreementAsync("CH-NO-ORIGIN", "CH", "NO");
        var id = (await owner.CreateInvoiceAsync(InvoiceExtrasTestSupport.GoodsBody(world.Customer))).Id();
        var path = $"{Root}/{id}/evaluate-customs-origin";

        using var preview = await owner.PostAsync(new Uri(path, UriKind.Relative), content: null);
        var previewed = (await preview.ReadJsonAsync()).GetProperty("data");
        var untouched = await owner.GetInvoiceAsync(id);
        using var applied = await owner.PostAsJsonAsync(path, new { apply = true, locale = "en", customs_auth_number = "AUTH-1" });
        var stored = await owner.GetInvoiceAsync(id);
        using var readiness = await owner.GetAtAsync($"{Root}/{id}/cross-border-readiness");
        var ready = (await readiness.ReadJsonAsync()).GetProperty("data");
        using var invalid = await owner.PostAsJsonAsync(path, new { locale = "es" });
        using var type = await owner.PostAsJsonAsync(path, new { apply = "maybe" });

        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal(agreement, previewed.GetProperty("free_trade_agreement_id").GetGuid());
        Assert.False(previewed.GetProperty("applied").GetBoolean());
        Assert.Equal(JsonValueKind.Null, untouched.GetProperty("origin_declaration_text").ValueKind);
        Assert.Equal("Exporter AUTH-1 of Switzerland origin", (await applied.ReadJsonAsync()).GetProperty("data").GetProperty("declaration_text").GetString());
        Assert.Equal("Exporter AUTH-1 of Switzerland origin", stored.GetProperty("origin_declaration_text").GetString());
        Assert.True(stored.GetProperty("duty_exemption_eligible").GetBoolean());
        Assert.True(ready.GetProperty("cross_border").GetBoolean());
        Assert.False(ready.GetProperty("ready").GetBoolean());
        Assert.Equal(["incoterm_missing", "net_weight_missing"], ready.GetProperty("issues").EnumerateArray().Select(i => i.GetProperty("code").GetString()));
        Assert.True((await invalid.ReadJsonAsync()).HasError("locale"));
        Assert.True((await type.ReadJsonAsync()).HasError("apply"));
    }

    [Fact]
    public async Task CustomsOrigin_CannotBeStoredOnATransmittedOrPaidInvoice()
    {
        var (world, client, id) = await ArrangeAsync("InvOriginLocked", "IT");
        using var owner = client;
        var paid = (await owner.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer))).Id();
        _ = await owner.PayOkAsync(paid, 122m);
        using var sent = await owner.PostAsJsonAsync($"{Root}/{id}/send-sdi", new { });

        using var transmitted = await owner.PostAsJsonAsync($"{Root}/{id}/evaluate-customs-origin", new { apply = true });
        using var settled = await owner.PostAsJsonAsync($"{Root}/{paid}/evaluate-customs-origin", new { apply = true });
        using var preview = await owner.PostAsJsonAsync($"{Root}/{paid}/evaluate-customs-origin", new { });
        using var export = await owner.GetAtAsync($"{Root}/{id}/cross-border-readiness");

        Assert.Equal(HttpStatusCode.Accepted, sent.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, transmitted.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, settled.StatusCode);
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal("ch_export_art_23_ltva", (await export.ReadJsonAsync()).GetProperty("data").GetProperty("regime").GetProperty("regime").GetString());
    }

    [Fact]
    public async Task Reminders_EscalateUpToTheLastLevel()
    {
        var (world, client, id) = await ArrangeAsync("InvRemind", "IT");
        using var owner = client;
        var path = $"{Root}/{id}/reminders";

        using var empty = await owner.GetAtAsync(path);
        var levels = new List<(int Level, string? Fee, bool Slip)>();
        for (var attempt = 0; attempt < 4; attempt++)
        {
            using var response = await owner.PostAsJsonAsync(path, new { });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var data = (await response.ReadJsonAsync()).GetProperty("data");
            levels.Add((data.GetProperty("level").GetInt32(), data.GetProperty("dunning_fee").GetString(), data.GetProperty("qr_bill_attached").GetBoolean()));
        }

        using var list = await owner.GetAtAsync(path);
        var rows = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        _ = await factory.UseSwissPaymentsAsync(world.Tenant);
        using var first = await owner.PostIdempotentAsync(path, new { }, "remind-" + id);
        using var replay = await owner.PostIdempotentAsync(path, new { }, "remind-" + id);
        using var after = await owner.GetAtAsync(path);

        Assert.Empty((await empty.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal([(1, "0.00", false), (2, "20.00", false), (3, "50.00", false), (3, "50.00", false)], levels);
        Assert.Equal(4, rows.Count);
        Assert.Equal("queued", rows[0].GetProperty("status").GetString());
        Assert.Equal("122.00", rows[0].GetProperty("amount_due").GetString());
        var attached = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.True(attached.GetProperty("qr_bill_attached").GetBoolean());
        Assert.Equal(27, attached.GetProperty("qr_reference").GetString()!.Length);
        Assert.Equal(attached.Id(), (await replay.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(5, (await after.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Reminders_NeedAPayableInvoiceAndAnAddress()
    {
        var (world, client, id) = await ArrangeAsync("InvRemindRules", "IT");
        using var owner = client;
        var proforma = (await owner.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer, "proforma"))).Id();

        using var notPayable = await owner.PostAsJsonAsync($"{Root}/{proforma}/reminders", new { });
        _ = await factory.ReachCustomerAsync(world.Customer, "IT", email: null);
        using var noAddress = await owner.PostAsJsonAsync($"{Root}/{id}/reminders", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notPayable.StatusCode);
        Assert.True((await notPayable.ReadJsonAsync()).HasError("invoice"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAddress.StatusCode);
        Assert.True((await noAddress.ReadJsonAsync()).HasError("invoice"));
    }

    [Fact]
    public async Task Routes_AreGuarded()
    {
        var (world, client, id) = await ArrangeAsync("InvFollowGuard", "IT");
        using var owner = client;
        var other = await factory.SeedSdiWorldAsync("InvFollowGuardOther");
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var cookie = factory.CreateHttpsClient();
        _ = await cookie.LoginWithCookieAsync(ApiFactory.AdminEmail);

        foreach (var route in new[] { "qr-bill", "download-qr-bill", "cross-border-readiness", "reminders" })
        {
            using var unauthenticated = await anonymous.GetAtAsync($"{Root}/{id}/{route}");
            using var forbidden = await denied.GetAtAsync($"{Root}/{id}/{route}");
            using var foreign = await stranger.GetAtAsync($"{Root}/{id}/{route}");

            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        }

        foreach (var route in new[] { "generate-qr-bill", "evaluate-customs-origin", "reminders" })
        {
            using var readOnly = await reader.PostAsJsonAsync($"{Root}/{id}/{route}", new { });
            using var foreign = await stranger.PostAsJsonAsync($"{Root}/{id}/{route}", new { });
            using var csrf = await cookie.PostAsJsonAsync($"{Root}/{id}/{route}", new { });

            Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
            Assert.Equal(419, (int)csrf.StatusCode);
        }
    }

    private async Task<(SdiWorld World, HttpClient Client, string InvoiceId)> ArrangeAsync(string label, string country)
    {
        var world = await factory.SeedSdiWorldAsync(label, SdiChannels.Manual);
        _ = await factory.ReachCustomerAsync(world.Customer, country, "buyer@example.test");
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(InvoicesTestSupport.Body(world.Customer));
        return (world, client, invoice.Id());
    }
}
