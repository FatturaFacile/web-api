// <copyright file="IntegrationsPaymentLinksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The payment gateway, payment links, payment webhook and OpenAPI routes, with a Stripe that calls nothing.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntegrationsPaymentLinksTests(PaymentsFactory factory) : IClassFixture<PaymentsFactory>
{
    private const string Gateway = "/api/v1/integrations/payment-gateway";

    private const string Links = "/api/v1/payment-links";

    private const string Secret = "whsec_test";

    /// <summary>Credentials are stored protected and never returned; a reader cannot change them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Gateway_KeepsCredentialsProtected()
    {
        var world = await factory.SeedCatalogWorldAsync("PayGate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var saved = await owner.PutJsonAsync(Gateway, Stripe());
        using var shown = await owner.GetAtAsync(Gateway);
        using var unknown = await owner.PutJsonAsync(Gateway, new { provider = "paypal" });
        using var refused = await reader.PutJsonAsync(Gateway, Stripe());
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.PaymentGatewaySettings.IgnoreQueryFilters().SingleAsync(s => s.TenantId == world.Tenant));

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var body = await shown.Content.ReadAsStringAsync();
        Assert.DoesNotContain(Secret, body, StringComparison.Ordinal);
        Assert.Contains("\"has_credentials\":true", body, StringComparison.Ordinal);
        Assert.Contains("/api/v1/webhooks/payment-links/" + world.Tenant.ToString("D"), body, StringComparison.Ordinal);
        Assert.DoesNotContain(Secret, stored.ProtectedCredentials, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
    }

    /// <summary>The amount comes from the invoice, one link stays open, and a signed event books the payment once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Link_IsPaidOnceByASignedEvent()
    {
        var world = await factory.SeedCatalogWorldAsync("PayOnce");
        var invoice = await AddInvoiceAsync(world.Tenant, "PAY-1");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        factory.Stripe.SessionId = "cs_once";
        _ = await owner.PutJsonAsync(Gateway, Stripe());

        var link = await owner.CreateAsync(Links, new { invoice_id = invoice, amount = 1 });
        using var second = await owner.PostJsonAsync(Links, new { invoice_id = invoice });
        var body = StripeEvent("evt_once", "cs_once", 10810);
        using var forged = await PostStripeAsync(anonymous, world.Tenant, body, "whsec_wrong", DateTimeOffset.UtcNow);
        using var stale = await PostStripeAsync(anonymous, world.Tenant, body, Secret, DateTimeOffset.UtcNow.AddHours(-1));
        using var unsigned = await anonymous.PostJsonAsync(Webhook(world.Tenant), new { });
        using var first = await PostStripeAsync(anonymous, world.Tenant, body, Secret, DateTimeOffset.UtcNow);
        using var replay = await PostStripeAsync(anonymous, world.Tenant, body, Secret, DateTimeOffset.UtcNow);
        using var shownResponse = await owner.GetAtAsync($"{Links}/{link.GetProperty("id").GetGuid()}");
        var shown = await shownResponse.DataAsync();
        using var listed = await owner.GetAtAsync($"{Links}?invoice_id={invoice}");
        using var cancel = await owner.PostJsonAsync($"{Links}/{link.GetProperty("id").GetGuid()}/cancel", new { });
        var payments = await factory.InGlobalScopeAsync(ctx => ctx.Set<InvoicePayment>().IgnoreQueryFilters().Where(p => p.InvoiceId == invoice).ToListAsync());

        Assert.Equal(108.10m, link.GetProperty("amount").AsDecimal());
        Assert.Equal("open", link.GetProperty("status").GetString());
        Assert.Contains("unit_amount%5D=10810", factory.Stripe.Forms[^1], StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, forged.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, stale.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal(108.10m, Assert.Single(payments).Amount);
        Assert.Equal("paid", shown.GetProperty("status").GetString());
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancel.StatusCode);
    }

    /// <summary>Another amount, and a payment after a cancellation, wait for a person and book nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Link_WaitsForAPersonWhenThePaymentDoesNotMatch()
    {
        var world = await factory.SeedCatalogWorldAsync("PayReview");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        _ = await owner.PutJsonAsync(Gateway, new { provider = "local", credentials = new { webhook_secret = Secret } });
        var wrong = await owner.CreateAsync(Links, new { invoice_id = await AddInvoiceAsync(world.Tenant, "PAY-2") });
        var cancelled = await owner.CreateAsync(Links, new { invoice_id = await AddInvoiceAsync(world.Tenant, "PAY-3") });
        _ = await owner.PostJsonAsync($"{Links}/{cancelled.GetProperty("id").GetGuid()}/cancel", new { });

        using var other = await PostLocalAsync(anonymous, world.Tenant, wrong.GetProperty("provider_reference").GetString()!, "1.00");
        using var late = await PostLocalAsync(anonymous, world.Tenant, cancelled.GetProperty("provider_reference").GetString()!, "108.10");
        var links = await factory.InGlobalScopeAsync(ctx => ctx.PortalPaymentLinks.IgnoreQueryFilters().Where(l => l.TenantId == world.Tenant).ToListAsync());
        var payments = await factory.InGlobalScopeAsync(ctx => ctx.Set<InvoicePayment>().IgnoreQueryFilters().CountAsync(p => p.TenantId == world.Tenant));

        Assert.Equal(HttpStatusCode.OK, other.StatusCode);
        Assert.Equal(HttpStatusCode.OK, late.StatusCode);
        Assert.All(links, l => Assert.Equal("review", l.Status));
        Assert.Equal(0, payments);
    }

    /// <summary>A refused provider call leaves a failed link; links and secrets stay inside their tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Links_StayInsideTheTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("PayMine");
        var other = await factory.SeedCatalogWorldAsync("PayOther");
        var invoice = await AddInvoiceAsync(world.Tenant, "PAY-4");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        _ = await owner.PutJsonAsync(Gateway, new { provider = "local", credentials = new { webhook_secret = Secret } });
        _ = await stranger.PutJsonAsync(Gateway, new { provider = "local", credentials = new { webhook_secret = "other" } });
        var link = await owner.CreateAsync(Links, new { invoice_id = invoice });
        var id = link.GetProperty("id").GetGuid();

        using var show = await stranger.GetAtAsync($"{Links}/{id}");
        using var cancel = await stranger.PostJsonAsync($"{Links}/{id}/cancel", new { });
        using var create = await stranger.PostJsonAsync(Links, new { invoice_id = invoice });
        using var readOnly = await reader.PostJsonAsync(Links, new { invoice_id = invoice });
        using var crossSignature = await PostLocalAsync(anonymous, other.Tenant, link.GetProperty("provider_reference").GetString()!, "108.10");
        using var nobody = await PostLocalAsync(anonymous, Guid.NewGuid(), "x", "1.00");

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, create.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, crossSignature.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, nobody.StatusCode);

        factory.Stripe.Refuse = true;
        _ = await owner.PutJsonAsync(Gateway, Stripe());
        using var refused = await owner.PostJsonAsync(Links, new { invoice_id = await AddInvoiceAsync(world.Tenant, "PAY-5") });
        factory.Stripe.Refuse = false;
        Assert.True((await refused.ReadJsonAsync()).HasError("gateway"));
        Assert.True(await factory.InGlobalScopeAsync(ctx => ctx.PortalPaymentLinks.IgnoreQueryFilters().AnyAsync(l => l.TenantId == world.Tenant && l.Status == "failed")));
    }

    /// <summary>The specification is served to owners as JSON and YAML with an entity tag.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OpenApi_IsServedWithAnEntityTag()
    {
        var world = await factory.SeedCatalogWorldAsync("PaySpec");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var json = await owner.GetAtAsync("/api/v1/openapi.json");
        using var yaml = await owner.GetAtAsync("/api/v1/openapi.yaml");
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/openapi.json");
        request.Headers.IfNoneMatch.Add(json.Headers.ETag!);
        using var unchanged = await owner.SendAsync(request);
        using var refused = await anonymous.GetAtAsync("/api/v1/openapi.json");

        using var document = JsonDocument.Parse(await json.Content.ReadAsStringAsync());
        Assert.StartsWith("3.1", document.RootElement.GetProperty("openapi").GetString(), StringComparison.Ordinal);
        Assert.StartsWith("openapi:", await yaml.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotModified, unchanged.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);
    }

    private static object Stripe() => new { provider = "stripe", credentials = new { secret_key = "sk_test_1", webhook_secret = Secret } };

    private static string Webhook(Guid tenant) => $"/api/v1/webhooks/payment-links/{tenant:D}";

    private static string StripeEvent(string eventId, string session, long cents) =>
        JsonSerializer.Serialize(new { id = eventId, type = "checkout.session.completed", data = new { @object = new { id = session, amount_total = cents, currency = "chf", payment_status = "paid" } } });

    private static async Task<HttpResponseMessage> PostStripeAsync(HttpClient client, Guid tenant, string body, string secret, DateTimeOffset at)
    {
        var time = at.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        var signature = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(time + "." + body)));
        using var request = new HttpRequestMessage(HttpMethod.Post, Webhook(tenant)) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        request.Headers.Add(PaymentSignatureHeaders.Stripe, $"t={time},v1={signature}");
        return await client.SendAsync(request);
    }

    private static async Task<HttpResponseMessage> PostLocalAsync(HttpClient client, Guid tenant, string reference, string amount)
    {
        var body = JsonSerializer.Serialize(new { reference, amount, currency = "CHF" });
        using var request = new HttpRequestMessage(HttpMethod.Post, Webhook(tenant)) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        request.Headers.Add(LocalPaymentLinkGateway.SignatureHeader, LocalPaymentLinkGateway.Sign(body, Secret));
        return await client.SendAsync(request);
    }

    private Task<Guid> AddInvoiceAsync(Guid tenant, string number) => factory.InGlobalScopeAsync(async db =>
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.AssignTenant(tenant);
        contact.SetLegalProfile(LegalTypes.Company, "Customer AG", null, null);
        db.Contacts.Add(contact);
        var invoice = new Invoice(contact.Id, number, InvoiceTypes.Standard, new DateOnly(2026, 12, 10), "CHF");
        invoice.AssignTenant(tenant);
        invoice.SetTotals(100m, 0m, 100m, 8.1m, 108.10m);
        db.Invoices.Add(invoice);
        _ = await db.SaveChangesAsync();
        return invoice.Id;
    });
}
