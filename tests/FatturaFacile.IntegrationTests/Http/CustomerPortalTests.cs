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
using FatturaFacile.Domain.Sdi;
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
        Assert.Equal(["INV-2026-2", "INV-2026-1"], invListData.EnumerateArray().Select(i => i.GetProperty("invoice_number").GetString()!));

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

    [Fact]
    public async Task DashboardOrdersQuotesAndInvoiceDownloads_WorkEndToEnd()
    {
        var seed = await SeedPortalWorldAsync(requireOtp: false);
        using var client = factory.CreateHttpsClient();

        // Magic-link invoices list & PDF
        using var magicInvList = await client.GetAsync($"{Root}/invoices/{seed.DashboardToken}");
        Assert.Equal(HttpStatusCode.OK, magicInvList.StatusCode);
        var magicInvData = await magicInvList.DataAsync();
        Assert.Equal(2, magicInvData.GetArrayLength());

        using var wrongScopeInvList = await client.GetAsync($"{Root}/invoices/{seed.ScopedQuoteToken}");
        Assert.Equal(HttpStatusCode.Forbidden, wrongScopeInvList.StatusCode);

        using var magicInvPdf = await client.GetAsync($"{Root}/invoices/{seed.DashboardToken}/{seed.InvoiceId}/pdf?inline=true");
        Assert.Equal(HttpStatusCode.OK, magicInvPdf.StatusCode);
        Assert.Equal("application/pdf", magicInvPdf.Content.Headers.ContentType?.MediaType);
        Assert.Equal("inline", magicInvPdf.Content.Headers.ContentDisposition?.DispositionType);

        using var wrongScopeInvPdf = await client.GetAsync($"{Root}/invoices/{seed.ScopedQuoteToken}/{seed.InvoiceId}/pdf");
        Assert.Equal(HttpStatusCode.Forbidden, wrongScopeInvPdf.StatusCode);

        // Unauthenticated /me returns 401
        using var unauthMe = await client.GetAsync($"{Root}/me");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthMe.StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", seed.SessionToken);

        // GET /portal/me
        using var meRes = await client.GetAsync($"{Root}/me");
        Assert.Equal(HttpStatusCode.OK, meRes.StatusCode);
        var meData = await meRes.DataAsync();
        Assert.Equal(seed.ContactId.ToString(), meData.GetProperty("customer").GetProperty("id").GetString());
        Assert.Equal(2, meData.GetProperty("open_invoices").GetInt32());
        Assert.True(meData.GetProperty("pending_quotes").GetArrayLength() >= 1);
        Assert.True(meData.GetProperty("recent_shipments").GetArrayLength() >= 1);

        // GET /portal/invoices/{id}/pdf & /xml
        using var invPdf = await client.GetAsync($"{Root}/invoices/{seed.InvoiceId}/pdf");
        Assert.Equal(HttpStatusCode.OK, invPdf.StatusCode);
        Assert.Equal("application/pdf", invPdf.Content.Headers.ContentType?.MediaType);

        using var invXml = await client.GetAsync($"{Root}/invoices/{seed.InvoiceId}/xml");
        Assert.Equal(HttpStatusCode.OK, invXml.StatusCode);
        Assert.Equal("application/xml", invXml.Content.Headers.ContentType?.MediaType);

        using var missingXml = await client.GetAsync($"{Root}/invoices/{seed.InvoiceWithoutXmlId}/xml");
        Assert.Equal(HttpStatusCode.NotFound, missingXml.StatusCode);

        // GET /portal/orders & /portal/orders/{id}
        using var ordersRes = await client.GetAsync($"{Root}/orders");
        Assert.Equal(HttpStatusCode.OK, ordersRes.StatusCode);
        var ordersData = await ordersRes.DataAsync();
        var orderItem = Assert.Single(ordersData.EnumerateArray());
        Assert.Equal("SO-2026-1", orderItem.GetProperty("order_number").GetString());

        using var orderShow = await client.GetAsync($"{Root}/orders/{seed.OrderId}");
        Assert.Equal(HttpStatusCode.OK, orderShow.StatusCode);
        var orderData = await orderShow.DataAsync();
        Assert.Equal(1, orderData.GetProperty("items").GetArrayLength());
        Assert.Equal(1, orderData.GetProperty("shipments").GetArrayLength());

        using var missingOrder = await client.GetAsync($"{Root}/orders/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missingOrder.StatusCode);

        // GET /portal/quotes, /quotes/{id}, /quotes/{id}/pdf
        using var quotesRes = await client.GetAsync($"{Root}/quotes");
        Assert.Equal(HttpStatusCode.OK, quotesRes.StatusCode);
        var quotesData = await quotesRes.DataAsync();
        Assert.Equal(2, quotesData.GetArrayLength());

        using var quoteShow = await client.GetAsync($"{Root}/quotes/{seed.QuoteId}");
        Assert.Equal(HttpStatusCode.OK, quoteShow.StatusCode);
        Assert.Equal("Q-2026-1", (await quoteShow.DataAsync()).GetProperty("quote_number").GetString());

        using var quotePdf = await client.GetAsync($"{Root}/quotes/{seed.QuoteId}/pdf");
        Assert.Equal(HttpStatusCode.OK, quotePdf.StatusCode);
        Assert.Equal("application/pdf", quotePdf.Content.Headers.ContentType?.MediaType);

        // POST /portal/quotes/{id}/approve
        using var badApprove = await client.PostAsJsonAsync($"{Root}/quotes/{seed.QuoteId}/approve", new { signer_name = string.Empty });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badApprove.StatusCode);

        using var approveRes = await client.PostAsJsonAsync($"{Root}/quotes/{seed.QuoteId}/approve", new { signer_name = "Alice", notes = "Approved" });
        Assert.Equal(HttpStatusCode.OK, approveRes.StatusCode);
        var approvedData = await approveRes.DataAsync();
        Assert.True(approvedData.GetProperty("is_accepted").GetBoolean());
        Assert.Equal("Alice", approvedData.GetProperty("signed_by").GetString());

        using var doubleApprove = await client.PostAsJsonAsync($"{Root}/quotes/{seed.QuoteId}/approve", new { signer_name = "Alice" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, doubleApprove.StatusCode);

        // POST /portal/quotes/{id}/reject
        using var rejectAccepted = await client.PostAsJsonAsync($"{Root}/quotes/{seed.QuoteId}/reject", new { reason = "Too late" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectAccepted.StatusCode);

        using var rejectRes = await client.PostAsJsonAsync($"{Root}/quotes/{seed.RejectableQuoteId}/reject", new { reason = "Budget cut" });
        Assert.Equal(HttpStatusCode.OK, rejectRes.StatusCode);
        var rejectedData = await rejectRes.DataAsync();
        Assert.True(rejectedData.GetProperty("is_rejected").GetBoolean());
    }

    [Fact]
    public async Task MagicLinkQuotesAndServiceReports_WorkEndToEnd()
    {
        var seed = await SeedPortalWorldAsync(requireOtp: false);
        using var client = factory.CreateHttpsClient();

        // GET /portal/quotes/{token}
        using var showQuoteRes = await client.GetAsync($"{Root}/quotes/{seed.ScopedTargetQuoteToken}");
        Assert.Equal(HttpStatusCode.OK, showQuoteRes.StatusCode);
        var shownQuote = await showQuoteRes.DataAsync();
        Assert.Equal("Q-2026-1", shownQuote.GetProperty("quote_number").GetString());

        using var wrongScopeQuote = await client.GetAsync($"{Root}/quotes/{seed.ScopedInvoiceToken}");
        Assert.Equal(HttpStatusCode.Forbidden, wrongScopeQuote.StatusCode);

        using var expiredQuote = await client.GetAsync($"{Root}/quotes/{seed.ExpiredToken}");
        Assert.Equal(HttpStatusCode.Gone, expiredQuote.StatusCode);

        // GET /portal/quotes/{token}/pdf
        using var quotePdfRes = await client.GetAsync($"{Root}/quotes/{seed.ScopedTargetQuoteToken}/pdf?inline=true");
        Assert.Equal(HttpStatusCode.OK, quotePdfRes.StatusCode);
        Assert.Equal("application/pdf", quotePdfRes.Content.Headers.ContentType?.MediaType);
        Assert.Equal("inline", quotePdfRes.Content.Headers.ContentDisposition?.DispositionType);

        // POST /portal/quotes/{token}/approve
        using var badApprove = await client.PostAsJsonAsync($"{Root}/quotes/{seed.ScopedTargetQuoteToken}/approve", new { signer_name = string.Empty });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badApprove.StatusCode);

        using var approveRes = await client.PostAsJsonAsync($"{Root}/quotes/{seed.ScopedTargetQuoteToken}/approve", new { signer_name = "Bob", notes = "Signed" });
        Assert.Equal(HttpStatusCode.OK, approveRes.StatusCode);
        var approved = await approveRes.DataAsync();
        Assert.True(approved.GetProperty("is_accepted").GetBoolean());
        Assert.Equal("Bob", approved.GetProperty("signed_by").GetString());

        // POST /portal/quotes/{token}/reject
        using var rejectAccepted = await client.PostAsJsonAsync($"{Root}/quotes/{seed.ScopedTargetQuoteToken}/reject", new { reason = "Too late" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectAccepted.StatusCode);

        using var rejectRes = await client.PostAsJsonAsync($"{Root}/quotes/{seed.ScopedRejectQuoteToken}/reject", new { reason = "No budget" });
        Assert.Equal(HttpStatusCode.OK, rejectRes.StatusCode);
        var rejected = await rejectRes.DataAsync();
        Assert.True(rejected.GetProperty("is_rejected").GetBoolean());

        // GET /portal/service-reports/{token}
        using var srListRes = await client.GetAsync($"{Root}/service-reports/{seed.DashboardToken}");
        Assert.Equal(HttpStatusCode.OK, srListRes.StatusCode);
        var srList = await srListRes.DataAsync();
        Assert.Equal(1, srList.GetArrayLength());
        Assert.Equal("SR-2026-1", srList[0].GetProperty("report_number").GetString());
        Assert.True(srList[0].GetProperty("is_signed").GetBoolean());
        Assert.Equal(1, srList[0].GetProperty("lines").GetArrayLength());

        using var wrongScopeSr = await client.GetAsync($"{Root}/service-reports/{seed.ScopedQuoteToken}");
        Assert.Equal(HttpStatusCode.Forbidden, wrongScopeSr.StatusCode);

        // GET /portal/service-reports/{token}/{id}/pdf
        using var srPdfRes = await client.GetAsync($"{Root}/service-reports/{seed.DashboardToken}/{seed.ServiceReportId}/pdf");
        Assert.Equal(HttpStatusCode.OK, srPdfRes.StatusCode);
        Assert.Equal("application/pdf", srPdfRes.Content.Headers.ContentType?.MediaType);

        using var missingSrPdf = await client.GetAsync($"{Root}/service-reports/{seed.DashboardToken}/{Guid.NewGuid()}/pdf");
        Assert.Equal(HttpStatusCode.NotFound, missingSrPdf.StatusCode);
    }

    [Fact]
    public async Task PortalTickets_SessionAndMagicLink_WorkEndToEnd()
    {
        var attachmentDir = Path.Combine(Path.GetTempPath(), "fatturafacile-portal-tickets", Guid.NewGuid().ToString("N"));
        var seed = await SeedPortalWorldAsync(requireOtp: false, attachmentRoot: attachmentDir);
        using var client = factory.CreateHttpsClient();

        // Unauthenticated session ticket calls -> 401
        using var unauthTickets = await client.GetAsync($"{Root}/tickets");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthTickets.StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", seed.SessionToken);

        // POST /portal/tickets (validation error)
        using var badCreate = await client.PostAsJsonAsync($"{Root}/tickets", new { kind = "invalid", subject = string.Empty, description = string.Empty });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCreate.StatusCode);

        // POST /portal/tickets (foreign invoice -> 422)
        using var foreignTarget = await client.PostAsJsonAsync($"{Root}/tickets", new
        {
            kind = "invoice_dispute",
            subject = "Foreign",
            description = "Should fail",
            invoice_id = Guid.NewGuid(),
        });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignTarget.StatusCode);

        // POST /portal/tickets (multipart with attachment)
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent("defective_goods"), "kind");
        form.Add(new StringContent("Broken unit"), "subject");
        form.Add(new StringContent("Arrived damaged"), "description");
        form.Add(new StringContent(seed.InvoiceId.ToString()), "invoice_id");
        var fileContent = new ByteArrayContent("%PDF-1.4\n"u8.ToArray());
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        form.Add(fileContent, "attachments", "damage.pdf");

        using var createRes = await client.PostAsync($"{Root}/tickets", form);
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);
        var createdTicket = await createRes.DataAsync();
        var createdTicketId = createdTicket.GetProperty("id").GetGuid();
        Assert.Equal("high", createdTicket.GetProperty("priority").GetString());
        Assert.Equal(1, createdTicket.GetProperty("messages").GetArrayLength());
        Assert.Equal(1, createdTicket.GetProperty("attachments").GetArrayLength());

        // GET /portal/tickets
        using var sessionListRes = await client.GetAsync($"{Root}/tickets");
        Assert.Equal(HttpStatusCode.OK, sessionListRes.StatusCode);
        var sessionList = await sessionListRes.DataAsync();
        Assert.True(sessionList.GetArrayLength() >= 2);

        // GET /portal/tickets/{token}
        using var magicListRes = await client.GetAsync($"{Root}/tickets/{seed.DashboardToken}");
        Assert.Equal(HttpStatusCode.OK, magicListRes.StatusCode);
        var magicList = await magicListRes.DataAsync();
        Assert.True(magicList.GetArrayLength() >= 2);

        using var wrongScopeTickets = await client.GetAsync($"{Root}/tickets/{seed.ScopedQuoteToken}");
        Assert.Equal(HttpStatusCode.Forbidden, wrongScopeTickets.StatusCode);

        // POST /portal/tickets/{token}/reply/{ticketId}
        using var badReply = await client.PostAsJsonAsync($"{Root}/tickets/{seed.DashboardToken}/reply/{createdTicketId}", new { message = string.Empty });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badReply.StatusCode);

        using var replyRes = await client.PostAsJsonAsync($"{Root}/tickets/{seed.DashboardToken}/reply/{createdTicketId}", new
        {
            message = "Adding serial number",
            author_name = "Customer Rep",
        });
        Assert.Equal(HttpStatusCode.Created, replyRes.StatusCode);
        var replyData = await replyRes.DataAsync();
        Assert.Equal("Adding serial number", replyData.GetProperty("message").GetString());
        Assert.Equal("Customer Rep", replyData.GetProperty("author_name").GetString());

        using var missingReply = await client.PostAsJsonAsync($"{Root}/tickets/{seed.DashboardToken}/reply/{Guid.NewGuid()}", new { message = "Hello" });
        Assert.Equal(HttpStatusCode.NotFound, missingReply.StatusCode);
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

            var sdi = new SdiInvoiceMetadata(inv.Id);
            sdi.AssignTenant(tenant.Id);
            sdi.RecordGenerated("FPR12", "CH_INV_2026_1.xml", "<FatturaElettronica/>");
            db.Set<SdiInvoiceMetadata>().Add(sdi);

            var invNoXml = new Invoice(contact.Id, "INV-2026-2", InvoiceTypes.Standard, new DateOnly(2026, 12, 11), "CHF");
            invNoXml.AssignTenant(tenant.Id);
            invNoXml.SetTotals(50m, 0m, 50m, 0m, 50m);
            db.Invoices.Add(invNoXml);

            var order = new SalesOrder(contact.Id, "SO-2026-1", new DateOnly(2026, 12, 9), "CHF");
            order.AssignTenant(tenant.Id);
            order.ChangeStatus(SalesOrderStatus.Confirmed);
            order.SetTotals(100m, 0m, 100m, 8.1m, 108.10m);
            db.SalesOrders.Add(order);

            var orderItem = new SalesOrderItem(order.Id, "Order line", 1m, 100m, 8.1m);
            orderItem.AssignTenant(tenant.Id);
            db.SalesOrderItems.Add(orderItem);

            ddt.LinkOrder(order.Id);

            var quote = new Quote(contact.Id, "Q-2026-1", new DateOnly(2026, 12, 8), "CHF");
            quote.AssignTenant(tenant.Id);
            quote.ChangeStatus(QuoteStatus.Sent);
            quote.SetTotals(100m, 0m, 100m, 8.1m, 108.10m);
            db.Quotes.Add(quote);

            var quoteItem = new QuoteItem(quote.Id, "Quote line", 1m, 100m, 8.1m);
            quoteItem.AssignTenant(tenant.Id);
            db.QuoteItems.Add(quoteItem);

            var rejectableQuote = new Quote(contact.Id, "Q-2026-2", new DateOnly(2026, 12, 7), "CHF");
            rejectableQuote.AssignTenant(tenant.Id);
            rejectableQuote.ChangeStatus(QuoteStatus.Sent);
            db.Quotes.Add(rejectableQuote);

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

            var scopedTargetQuotePlain = NewToken();
            var scopedTargetQuote = new PortalAccessToken(contact.Id, PortalTokenService.HashToken(scopedTargetQuotePlain), PortalAccessToken.DashboardType, DateTime.UtcNow.AddDays(7), false);
            scopedTargetQuote.AssignTenant(tenant.Id);
            scopedTargetQuote.LimitTo("App\\Models\\Quote", quote.Id);
            db.PortalAccessTokens.Add(scopedTargetQuote);

            var scopedRejectQuotePlain = NewToken();
            var scopedRejectQuote = new PortalAccessToken(contact.Id, PortalTokenService.HashToken(scopedRejectQuotePlain), PortalAccessToken.DashboardType, DateTime.UtcNow.AddDays(7), false);
            scopedRejectQuote.AssignTenant(tenant.Id);
            scopedRejectQuote.LimitTo("App\\Models\\Quote", rejectableQuote.Id);
            db.PortalAccessTokens.Add(scopedRejectQuote);

            var scopedInvoicePlain = NewToken();
            var scopedInvoice = new PortalAccessToken(contact.Id, PortalTokenService.HashToken(scopedInvoicePlain), PortalAccessToken.DashboardType, DateTime.UtcNow.AddDays(7), false);
            scopedInvoice.AssignTenant(tenant.Id);
            scopedInvoice.LimitTo("App\\Models\\Invoice", inv.Id);
            db.PortalAccessTokens.Add(scopedInvoice);

            var serviceReport = new PortalServiceReport(contact.Id, "SR-2026-1");
            serviceReport.AssignTenant(tenant.Id);
            serviceReport.SetDetails(new DateOnly(2026, 12, 10), "Bahnhofstrasse 1", "All clear", 2.5m);
            serviceReport.Sign(DateTime.UtcNow);
            db.PortalServiceReports.Add(serviceReport);

            var serviceReportLine = new PortalServiceReportLine(serviceReport.Id, "Maintenance", 2.5m, "h", 120m, 300m, 1);
            serviceReportLine.AssignTenant(tenant.Id);
            db.PortalServiceReportLines.Add(serviceReportLine);

            var seedTicket = new PortalTicket(contact.Id, "Existing ticket");
            seedTicket.AssignTenant(tenant.Id);
            seedTicket.SetDetails("TKT-2026-SEED", "Seeded description", "medium", "inquiry");
            db.PortalTickets.Add(seedTicket);

            var seedTicketMsg = new PortalTicketMessage(seedTicket.Id, "customer", "Customer AG", "Seeded description", isInternal: false);
            seedTicketMsg.AssignTenant(tenant.Id);
            db.PortalTicketMessages.Add(seedTicketMsg);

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
                scopedTargetQuotePlain,
                scopedRejectQuotePlain,
                scopedInvoicePlain,
                att.Id,
                ddt.Id,
                inv.Id,
                invNoXml.Id,
                order.Id,
                quote.Id,
                rejectableQuote.Id,
                serviceReport.Id);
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
        string ScopedTargetQuoteToken,
        string ScopedRejectQuoteToken,
        string ScopedInvoiceToken,
        Guid AttachmentId,
        Guid DeliveryNoteId,
        Guid InvoiceId,
        Guid InvoiceWithoutXmlId,
        Guid OrderId,
        Guid QuoteId,
        Guid RejectableQuoteId,
        Guid ServiceReportId);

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

        public async Task SaveAsync(string storagePath, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
        {
            var full = Path.Combine(owner.AttachmentDirectory, storagePath);
            var dir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(dir))
            {
                _ = Directory.CreateDirectory(dir);
            }

            await File.WriteAllBytesAsync(full, content.ToArray(), cancellationToken);
        }
    }
}
