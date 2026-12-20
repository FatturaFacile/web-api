// <copyright file="CustomerPortalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CustomerPortalTests(CustomerPortalTests.PortalApiFactory factory)
    : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Root = "/api/v1/portal";

    [Fact]
    public async Task AccessAppointmentsAndAttachments_WorkEndToEndAndEnforceScope()
    {
        var attachmentDir = Path.Combine(Path.GetTempPath(), "fatturafacile-portal-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(attachmentDir);
        var filePath = Path.Combine(attachmentDir, "quote.pdf");
        await File.WriteAllBytesAsync(filePath, "%PDF-1.4\n"u8.ToArray());

        var seed = await SeedPortalWorldAsync(requireOtp: false, attachmentPath: "quote.pdf", attachmentRoot: attachmentDir);
        using var client = factory.CreateHttpsClient();

        // 1. GET /portal/access/{token}
        using var accessRes = await client.GetAsync($"{Root}/access/{seed.DashboardToken}");
        Assert.Equal(HttpStatusCode.OK, accessRes.StatusCode);
        var accessData = await accessRes.DataAsync();
        Assert.Equal(seed.ContactId.ToString(), accessData.GetProperty("customer").GetProperty("id").GetString());
        Assert.Equal(1, accessData.GetProperty("summary").GetProperty("upcoming_appointments").GetInt32());

        using var missingAccess = await client.GetAsync($"{Root}/access/unknown-token");
        Assert.Equal(HttpStatusCode.NotFound, missingAccess.StatusCode);

        using var expiredAccess = await client.GetAsync($"{Root}/access/{seed.ExpiredToken}");
        Assert.Equal(HttpStatusCode.Gone, expiredAccess.StatusCode);

        // 2. GET /portal/appointments/{token}
        using var aptRes = await client.GetAsync($"{Root}/appointments/{seed.DashboardToken}");
        Assert.Equal(HttpStatusCode.OK, aptRes.StatusCode);
        var aptData = await aptRes.DataAsync();
        Assert.Equal(1, aptData.GetArrayLength());
        Assert.Equal("APT-100", aptData[0].GetProperty("appointment_number").GetString());

        using var wrongScopeApt = await client.GetAsync($"{Root}/appointments/{seed.ScopedQuoteToken}");
        Assert.Equal(HttpStatusCode.Forbidden, wrongScopeApt.StatusCode);

        // 3. GET /portal/attachments/{token}/{attachment}
        factory.AttachmentDirectory = attachmentDir;
        using var attRes = await client.GetAsync($"{Root}/attachments/{seed.DashboardToken}/{seed.AttachmentId}");
        Assert.Equal(HttpStatusCode.OK, attRes.StatusCode);
        Assert.Equal("application/pdf", attRes.Content.Headers.ContentType?.MediaType);

        using var wrongScopeAtt = await client.GetAsync($"{Root}/attachments/{seed.ScopedQuoteToken}/{seed.AttachmentId}");
        Assert.Equal(HttpStatusCode.Forbidden, wrongScopeAtt.StatusCode);
    }

    [Fact]
    public async Task BrandingAndAuthLifecycle_WorkWithAndWithoutOtp()
    {
        var seed = await SeedPortalWorldAsync(requireOtp: true);
        using var client = factory.CreateHttpsClient();

        // 7. GET /portal/branding
        using var brandingRes = await client.GetAsync($"{Root}/branding?slug={Uri.EscapeDataString(seed.Slug)}");
        Assert.Equal(HttpStatusCode.OK, brandingRes.StatusCode);
        var brandingData = await brandingRes.DataAsync();
        Assert.Equal(seed.Slug, brandingData.GetProperty("portal_slug").GetString());

        using var missingBranding = await client.GetAsync($"{Root}/branding?slug=no-such-portal");
        Assert.Equal(HttpStatusCode.NotFound, missingBranding.StatusCode);

        // 5. POST /portal/auth/request-link
        using var invalidReq = await client.PostAsJsonAsync($"{Root}/auth/request-link?slug={Uri.EscapeDataString(seed.Slug)}", new { email = "bad" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidReq.StatusCode);

        factory.Mailer.Clear();
        using var reqRes = await client.PostAsJsonAsync($"{Root}/auth/request-link?slug={Uri.EscapeDataString(seed.Slug)}", new { email = seed.Email });
        Assert.Equal(HttpStatusCode.Accepted, reqRes.StatusCode);
        var mail = Assert.Single(factory.Mailer.MagicLinks);
        var loginToken = mail.VerifyUrl.Split("token=", StringSplitOptions.None)[1].Split('&')[0];

        // 6. POST /portal/auth/verify -> otp_required then authenticated
        using var challengeRes = await client.PostAsJsonAsync($"{Root}/auth/verify", new { token = loginToken });
        Assert.Equal(HttpStatusCode.OK, challengeRes.StatusCode);
        var challengeData = await challengeRes.DataAsync();
        Assert.Equal("otp_required", challengeData.GetProperty("status").GetString());
        var otp = Assert.Single(factory.Mailer.Otps).Code;

        using var verifyRes = await client.PostAsJsonAsync($"{Root}/auth/verify", new { token = loginToken, otp, accept_privacy = true });
        Assert.Equal(HttpStatusCode.OK, verifyRes.StatusCode);
        var verifyData = await verifyRes.DataAsync();
        Assert.Equal("authenticated", verifyData.GetProperty("status").GetString());
        var sessionToken = verifyData.GetProperty("token").GetString()!;

        // 4. POST /portal/auth/logout
        using var unauthLogout = await client.PostAsync($"{Root}/auth/logout", null);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthLogout.StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sessionToken);
        using var logoutRes = await client.PostAsync($"{Root}/auth/logout", null);
        Assert.Equal(HttpStatusCode.OK, logoutRes.StatusCode);

        // Session is now revoked -> 401
        using var afterLogout = await client.GetAsync($"{Root}/invoices");
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    [Fact]
    public async Task SessionDocumentsAndCheckout_WorkEndToEnd()
    {
        var seed = await SeedPortalWorldAsync(requireOtp: false);
        using var client = factory.CreateHttpsClient();

        // Unauthenticated requests -> 401
        using var unauthDdt = await client.GetAsync($"{Root}/delivery-notes");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthDdt.StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", seed.SessionToken);

        // 8. GET /portal/delivery-notes
        using var ddtListRes = await client.GetAsync($"{Root}/delivery-notes");
        Assert.Equal(HttpStatusCode.OK, ddtListRes.StatusCode);
        var ddtData = await ddtListRes.DataAsync();
        Assert.Equal(1, ddtData.GetArrayLength());
        Assert.Equal("DDT-2026-1", ddtData[0].GetProperty("ddt_number").GetString());

        // 9. GET /portal/delivery-notes/{id}/pdf
        using var ddtPdfRes = await client.GetAsync($"{Root}/delivery-notes/{seed.DeliveryNoteId}/pdf");
        Assert.Equal(HttpStatusCode.OK, ddtPdfRes.StatusCode);
        Assert.Equal("application/pdf", ddtPdfRes.Content.Headers.ContentType?.MediaType);

        // 10. GET /portal/invoices
        using var invListRes = await client.GetAsync($"{Root}/invoices?payment_status=unpaid");
        Assert.Equal(HttpStatusCode.OK, invListRes.StatusCode);
        var invListData = await invListRes.DataAsync();
        Assert.Equal(1, invListData.GetArrayLength());

        // 11. GET /portal/invoices/{id}
        using var invShowRes = await client.GetAsync($"{Root}/invoices/{seed.InvoiceId}");
        Assert.Equal(HttpStatusCode.OK, invShowRes.StatusCode);
        var invShowData = await invShowRes.DataAsync();
        Assert.Equal("INV-2026-1", invShowData.GetProperty("invoice_number").GetString());

        // 12. POST /portal/invoices/{id}/checkout
        using var badCheckout = await client.PostAsJsonAsync($"{Root}/invoices/{seed.InvoiceId}/checkout", new { payment_method = "crypto" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCheckout.StatusCode);

        using var checkoutRes = await client.PostAsJsonAsync($"{Root}/invoices/{seed.InvoiceId}/checkout", new { payment_method = "card" });
        Assert.Equal(HttpStatusCode.Created, checkoutRes.StatusCode);
        var checkoutData = await checkoutRes.DataAsync();
        Assert.Equal("local", checkoutData.GetProperty("provider").GetString());
        Assert.Equal("card", checkoutData.GetProperty("payment_method").GetString());
    }

    private static string NewToken() => Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32));

    private async Task<SeedResult> SeedPortalWorldAsync(bool requireOtp, string? attachmentPath = null, string? attachmentRoot = null)
    {
        if (attachmentRoot is not null)
        {
            factory.AttachmentDirectory = attachmentRoot;
        }

        return await factory.InGlobalScopeAsync(async db =>
        {
            var tenant = new Tenant("Portal Corp", "Portal Corp SA", "CH", "CHF");
            db.Tenants.Add(tenant);

            var slug = $"portal-{Guid.NewGuid():N}"[..24];
            var setting = new PortalSetting();
            setting.AssignTenant(tenant.Id);
            setting.SetAddress(slug, null);
            setting.SetBehavior(requireOtp, false);
            db.PortalSettings.Add(setting);

            var contact = new Contact(ContactTypes.Customer, "CH");
            contact.AssignTenant(tenant.Id);
            var email = $"customer-{Guid.NewGuid():N}@example.test";
            contact.SetLegalProfile(LegalTypes.Company, "Customer AG", null, null);
            contact.SetChannels(email, null);
            db.Contacts.Add(contact);

            var apt = new PortalAppointment(contact.Id, "APT-100", "On-site check", DateTime.UtcNow.AddDays(2));
            apt.AssignTenant(tenant.Id);
            db.PortalAppointments.Add(apt);

            var ddt = new DeliveryNote(contact.Id, "DDT-2026-1", new DateOnly(2026, 12, 10));
            ddt.AssignTenant(tenant.Id);
            ddt.SetCarrier("DHL", null, null, "TRK999");
            db.DeliveryNotes.Add(ddt);

            var inv = new Invoice(contact.Id, "INV-2026-1", InvoiceTypes.Standard, new DateOnly(2026, 12, 10), "CHF");
            inv.AssignTenant(tenant.Id);
            inv.SetTotals(100m, 0m, 100m, 8.1m, 108.10m);
            db.Invoices.Add(inv);

            var item = new InvoiceItem(inv.Id, "Service", 1m, 100m, 8.1m);
            item.AssignTenant(tenant.Id);
            item.SetAmounts(0m, 100m);
            db.InvoiceItems.Add(item);

            var att = new PortalAttachment("Invoice", inv.Id, "quote.pdf", attachmentPath ?? "quote.pdf", "application/pdf", 9);
            att.AssignTenant(tenant.Id);
            db.PortalAttachments.Add(att);

            var dashboardPlain = NewToken();
            var dashboard = new PortalAccessToken(contact.Id, PortalTokenService.HashToken(dashboardPlain), PortalAccessToken.DashboardType, DateTime.UtcNow.AddDays(7), false);
            dashboard.AssignTenant(tenant.Id);
            db.PortalAccessTokens.Add(dashboard);

            var expiredPlain = NewToken();
            var expired = new PortalAccessToken(contact.Id, PortalTokenService.HashToken(expiredPlain), PortalAccessToken.DashboardType, DateTime.UtcNow.AddDays(-1), false);
            expired.AssignTenant(tenant.Id);
            db.PortalAccessTokens.Add(expired);

            var scopedPlain = NewToken();
            var scoped = new PortalAccessToken(contact.Id, PortalTokenService.HashToken(scopedPlain), PortalAccessToken.DashboardType, DateTime.UtcNow.AddDays(7), false);
            scoped.AssignTenant(tenant.Id);
            scoped.LimitTo("Quote", Guid.NewGuid());
            db.PortalAccessTokens.Add(scoped);

            var sessionPlain = NewToken();
            var session = new PortalAccessToken(contact.Id, PortalTokenService.HashToken(sessionPlain), PortalAccessToken.SessionTokenType, DateTime.UtcNow.AddHours(8), false);
            session.AssignTenant(tenant.Id);
            db.PortalAccessTokens.Add(session);

            _ = await db.SaveChangesAsync();

            return new SeedResult(
                tenant.Id,
                contact.Id,
                slug,
                email,
                dashboardPlain,
                expiredPlain,
                scopedPlain,
                sessionPlain,
                att.Id,
                ddt.Id,
                inv.Id);
        });
    }

    private sealed record SeedResult(
        Guid TenantId,
        Guid ContactId,
        string Slug,
        string Email,
        string DashboardToken,
        string ExpiredToken,
        string ScopedQuoteToken,
        string SessionToken,
        Guid AttachmentId,
        Guid DeliveryNoteId,
        Guid InvoiceId);

    public sealed class PortalApiFactory : ApiFactory
    {
        public CapturingPortalMailer Mailer { get; } = new();

        public string AttachmentDirectory { get; set; } = Path.Combine(Path.GetTempPath(), "fatturafacile-portal-default");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            _ = builder.ConfigureServices(services =>
            {
                _ = services.RemoveAll<IPortalMailer>();
                _ = services.AddSingleton<IPortalMailer>(Mailer);
                _ = services.RemoveAll<IPortalAttachmentStore>();
                _ = services.AddSingleton<IPortalAttachmentStore>(new DynamicAttachmentStore(this));
            });
        }
    }

    public sealed class CapturingPortalMailer : IPortalMailer
    {
        private readonly List<PortalMagicLinkMail> _magicLinks = [];
        private readonly List<PortalOtpMail> _otps = [];

        public IReadOnlyList<PortalMagicLinkMail> MagicLinks => _magicLinks;

        public IReadOnlyList<PortalOtpMail> Otps => _otps;

        public void Clear()
        {
            _magicLinks.Clear();
            _otps.Clear();
        }

        public Task SendMagicLinkAsync(PortalMagicLinkMail mail, CancellationToken cancellationToken)
        {
            _magicLinks.Add(mail);
            return Task.CompletedTask;
        }

        public Task SendOtpAsync(PortalOtpMail mail, CancellationToken cancellationToken)
        {
            _otps.Add(mail);
            return Task.CompletedTask;
        }
    }

    private sealed class DynamicAttachmentStore(PortalApiFactory owner) : IPortalAttachmentStore
    {
        public async Task<byte[]?> ReadAsync(string storagePath, CancellationToken cancellationToken)
        {
            var full = Path.Combine(owner.AttachmentDirectory, storagePath);
            return File.Exists(full) ? await File.ReadAllBytesAsync(full, cancellationToken) : null;
        }
    }
}
