// <copyright file="SupplierPortalAccountTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the account of a supplier: second factor, colleagues, home figures, invoices and shared files.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierPortalAccountTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Staff = "/api/v1/supplier-portal";
    private const string Self = "/api/v1/supplier-self-service";

    /// <summary>The authenticator app becomes a second step of the sign-in.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Totp_IsAskedAtSignIn()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpTotp");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-T1");
        using var owner = await SignInAsync(world, supplier, "OWNER");

        var setup = await PostOkAsync(owner.Client, $"{Self}/auth/2fa/setup", new { method = "totp" });
        var secret = setup.GetProperty("secret").GetString()!;
        using var wrong = await owner.Client.PostJsonAsync($"{Self}/auth/2fa/enable", new { method = "totp", code = "abcdef" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        var step = SupplierTotp.Step(DateTime.UtcNow);
        var enabled = await PostOkAsync(owner.Client, $"{Self}/auth/2fa/enable", new { method = "totp", code = SupplierTotp.Code(secret, step) });
        Assert.True(enabled.GetProperty("two_factor_enabled").GetBoolean());

        using var portal = factory.CreateHttpsClient();
        var first = await CodeSignInAsync(portal, owner.Email);
        Assert.Equal("SECOND_FACTOR_REQUIRED", first.GetProperty("status").GetString());
        var token = first.GetProperty("second_factor_token").GetString();
        using var refused = await portal.PostJsonAsync($"{Self}/auth/second-factor", new { second_factor_token = token, code = "abcdef" });
        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);
        var session = await PostOkAsync(portal, $"{Self}/auth/second-factor", new { second_factor_token = token, code = SupplierTotp.Code(secret, step + 1) });
        Assert.Equal("AUTHENTICATED", session.GetProperty("status").GetString());
        using var reused = await portal.PostJsonAsync($"{Self}/auth/second-factor", new { second_factor_token = token, code = SupplierTotp.Code(secret, step + 1) });
        Assert.Equal(HttpStatusCode.Unauthorized, reused.StatusCode);
    }

    /// <summary>The mailed second factor is enabled, asked at sign-in and disabled with a mailed code.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EmailFactor_IsEnabledAndDisabled()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpMail2");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-T2");
        using var owner = await SignInAsync(world, supplier, "OWNER");

        var setup = await PostOkAsync(owner.Client, $"{Self}/auth/2fa/setup", new { method = "email" });
        Assert.True(setup.GetProperty("sent").GetBoolean());
        _ = await PostOkAsync(owner.Client, $"{Self}/auth/2fa/enable", new { method = "email", code = LastCode(owner.Email) });

        using var portal = factory.CreateHttpsClient();
        var first = await CodeSignInAsync(portal, owner.Email);
        var session = await PostOkAsync(portal, $"{Self}/auth/second-factor", new { second_factor_token = first.GetProperty("second_factor_token").GetString(), code = LastCode(owner.Email) });
        Assert.Equal("AUTHENTICATED", session.GetProperty("status").GetString());

        using var sent = await owner.Client.PostJsonAsync($"{Self}/auth/2fa/send-code", new { });
        Assert.Equal(HttpStatusCode.OK, sent.StatusCode);
        var disabled = await PostOkAsync(owner.Client, $"{Self}/auth/2fa/disable", new { code = LastCode(owner.Email) });
        Assert.False(disabled.GetProperty("two_factor_enabled").GetBoolean());
    }

    /// <summary>Owners manage the colleagues; other roles and other suppliers cannot.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Colleagues_AreManagedByOwners()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpOrg");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-O1");
        var other = await factory.AddSupplierAsync(world.Tenant, "SP-O2");
        using var owner = await SignInAsync(world, supplier, "OWNER");
        using var clerk = await SignInAsync(world, supplier, "ACCOUNTING");
        using var stranger = await SignInAsync(world, other, "OWNER");

        using var denied = await clerk.Client.GetAsync($"{Self}/org/users");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        var rows = await DataAsync(owner.Client, $"{Self}/org/users");
        Assert.Equal(2, rows.GetArrayLength());
        var clerkId = rows.EnumerateArray().First(r => string.Equals(r.GetProperty("email").GetString(), clerk.Email, StringComparison.Ordinal)).GetProperty("id").GetGuid();
        var ownerId = rows.EnumerateArray().First(r => string.Equals(r.GetProperty("email").GetString(), owner.Email, StringComparison.Ordinal)).GetProperty("id").GetGuid();

        var invited = await PostCreatedAsync(owner.Client, $"{Self}/org/users", new { name = "Lea", email = $"lea-{Guid.NewGuid():N}@supplier.test", org_role = "LOGISTICS" });
        Assert.Equal("INVITED", invited.GetProperty("status").GetString());
        using var foreign = await stranger.Client.PostJsonAsync($"{Self}/org/users/{clerkId}/suspend", new { });
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        using var self = await owner.Client.PostJsonAsync($"{Self}/org/users/{ownerId}/suspend", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        using var demoted = await owner.Client.PutJsonAsync($"{Self}/org/users/{ownerId}", new { org_role = "ADMIN" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, demoted.StatusCode);
        using var changed = await owner.Client.PutJsonAsync($"{Self}/org/users/{clerkId}", new { org_role = "QUALITY", locale = "de-CH" });
        Assert.Equal("QUALITY", (await changed.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("org_role").GetString());

        _ = await PostOkAsync(owner.Client, $"{Self}/org/users/{clerkId}/suspend", new { });
        using var ended = await clerk.Client.GetAsync($"{Self}/auth/session");
        Assert.Equal(HttpStatusCode.Unauthorized, ended.StatusCode);
        var back = await PostOkAsync(owner.Client, $"{Self}/org/users/{clerkId}/reactivate", new { });
        Assert.Equal("ACTIVE", back.GetProperty("status").GetString());
    }

    /// <summary>An uploaded invoice shows up in the list, the detail and the home figures of its supplier only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Invoice_IsUploadedAndCounted()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpInv");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-I1");
        var other = await factory.AddSupplierAsync(world.Tenant, "SP-I2");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var owner = await SignInAsync(world, supplier, "ACCOUNTING");
        using var stranger = await SignInAsync(world, other, "ACCOUNTING");

        using var created = await UploadAsync(owner.Client, "INV-1", order, "%PDF-1.4"u8.ToArray());
        var invoice = (await created.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data");
        var id = invoice.GetProperty("id").GetGuid();
        Assert.Equal(4, invoice.GetProperty("timeline").GetArrayLength());
        Assert.Equal(order, invoice.GetProperty("matching").GetProperty("purchase_order_id").GetGuid());
        using var twice = await UploadAsync(owner.Client, "INV-1", order, "%PDF-1.4"u8.ToArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        using var notAPdf = await UploadAsync(owner.Client, "INV-2", order, "hello"u8.ToArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAPdf.StatusCode);
        using var foreignOrder = await UploadAsync(stranger.Client, "INV-3", order, "%PDF-1.4"u8.ToArray());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignOrder.StatusCode);

        Assert.Equal(1, (await DataAsync(owner.Client, $"{Self}/invoices")).GetArrayLength());
        Assert.Equal(0, (await DataAsync(stranger.Client, $"{Self}/invoices")).GetArrayLength());
        using var hidden = await stranger.Client.GetAsync($"{Self}/invoices/{id}");
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        var dashboard = await DataAsync(owner.Client, $"{Self}/dashboard");
        Assert.Equal(1, dashboard.GetProperty("invoices").GetProperty("total").GetInt32());
        Assert.Equal(1, dashboard.GetProperty("orders_to_confirm").GetInt32());
        Assert.Equal(0, dashboard.GetProperty("asns_in_transit").GetInt32());
    }

    /// <summary>A file attached to an order is shared again for one of its lines.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AttachedFile_IsSharedForALine()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpShare");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-S1");
        var order = await factory.AddProcurementOrderAsync(world.Tenant, supplier, PurchaseOrderStatus.Sent);
        using var staff = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var owner = await SignInAsync(world, supplier, "OWNER");
        var workspace = await DataAsync(owner.Client, $"{Self}/purchase-orders/{order}/workspace");
        var line = workspace.GetProperty("lines")[0].GetProperty("id").GetGuid();

        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent("%PDF-1.4"u8.ToArray());
        using var kind = new StringContent("drawing");
        form.Add(file, "file", "part.pdf");
        form.Add(kind, "kind");
        using var uploaded = await staff.PostAsync(new Uri($"{Staff}/purchase-orders/{order}/attachments", UriKind.Relative), form);
        var attachment = (await uploaded.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").GetProperty("id").GetGuid();

        var shared = await PostCreatedAsync(staff, $"{Staff}/purchase-orders/{order}/attachments/share", new { attachment_id = attachment, kind = "specification", purchase_order_line_id = line });

        Assert.Equal("part.pdf", shared.GetProperty("file_name").GetString());
        Assert.Equal(2, (await DataAsync(staff, $"{Staff}/purchase-orders/{order}/attachments")).GetArrayLength());
        using var unknown = await staff.PostJsonAsync($"{Staff}/purchase-orders/{order}/attachments/share", new { attachment_id = Guid.NewGuid(), kind = "other" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }

    private static async Task<JsonElement> PostOkAsync(HttpClient client, string uri, object body)
    {
        using var response = await client.PostJsonAsync(uri, body);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").Clone();
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string number, Guid order, byte[] content)
    {
        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent(content);
        using var invoiceNumber = new StringContent(number);
        using var date = new StringContent(DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
        using var total = new StringContent("122.00");
        using var purchaseOrder = new StringContent(order.ToString());
        form.Add(file, "file", "invoice.pdf");
        form.Add(invoiceNumber, "invoice_number");
        form.Add(date, "date");
        form.Add(total, "total_amount");
        form.Add(purchaseOrder, "purchase_order_id");
        return await client.PostAsync(new Uri($"{Self}/invoices", UriKind.Relative), form);
    }

    private string LastCode(string email) =>
        factory.Mailer.Otps.Last(o => string.Equals(o.RecipientEmail, email, StringComparison.Ordinal)).Code;

    private async Task<JsonElement> CodeSignInAsync(HttpClient portal, string email)
    {
        using var requested = await portal.PostJsonAsync($"{Self}/auth/login-request", new { email });
        return await PostOkAsync(portal, $"{Self}/auth/verify", new { email, code = LastCode(email) });
    }

    private async Task<SignedIn> SignInAsync(CatalogWorld world, Guid supplier, string role)
    {
        using var staff = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var email = $"portal-{Guid.NewGuid():N}@supplier.test";
        _ = await PostCreatedAsync(staff, $"{Staff}/suppliers/{supplier}/portal-users", new { name = "Pia " + role, email, org_role = role });
        var portal = factory.CreateHttpsClient();
        var session = await CodeSignInAsync(portal, email);
        portal.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.GetProperty("token").GetString());
        return new SignedIn(portal, email);
    }

    private sealed record SignedIn(HttpClient Client, string Email) : IDisposable
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP007:Don't dispose injected", Justification = "The signed-in user owns the client that was created for it.")]
        public void Dispose() => Client.Dispose();
    }
}
