// <copyright file="PortalAttachmentsAndBrandingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Attachments;
using FatturaFacile.Application.Portal.Branding;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Portal;

public sealed class PortalAttachmentsAndBrandingTests
{
    [Fact]
    public async Task DownloadAttachment_CoversAllAttachableTypesAndChecksScopeAndStorage()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other Corp", "other@example.test");
        var (token, _) = harness.SeedToken(contact);

        var quote = new Quote(contact.Id, "Q-1", new DateOnly(2026, 12, 1), "EUR");
        var invoice = new Invoice(contact.Id, "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 12, 1), "EUR");
        var report = new PortalServiceReport(contact.Id, "SR-1");
        var ticket = new PortalTicket(contact.Id, "T-1");
        var appointment = new PortalAppointment(contact.Id, "APT-1", "Visit", harness.Time.GetUtcNow().UtcDateTime);
        var foreignQuote = new Quote(other.Id, "Q-2", new DateOnly(2026, 12, 1), "EUR");

        harness.Quotes.Items.Add(quote);
        harness.Quotes.Items.Add(foreignQuote);
        harness.Invoices.Items.Add(invoice);
        harness.ServiceReports.Items.Add(report);
        harness.Tickets.Items.Add(ticket);
        harness.Appointments.Items.Add(appointment);

        var bytes = "hello-pdf"u8.ToArray();
        harness.AttachmentStore.Files["files/doc.pdf"] = bytes;

        var handler = new DownloadPortalAttachmentQueryHandler(
            harness.TokenService,
            harness.Attachments,
            harness.Quotes,
            harness.Invoices,
            harness.ServiceReports,
            harness.Tickets,
            harness.Appointments,
            harness.AttachmentStore);

        foreach (var (type, id) in new[]
        {
            ("App\\Models\\Quote", quote.Id),
            ("Invoice", invoice.Id),
            ("ServiceReport", report.Id),
            ("Ticket", ticket.Id),
            ("Appointment", appointment.Id),
        })
        {
            var att = new PortalAttachment(type, id, "doc.pdf", "files/doc.pdf", "application/pdf", bytes.Length);
            att.AssignTenant(tenant.Id);
            harness.Attachments.Items.Add(att);

            var file = await handler.Handle(new DownloadPortalAttachmentQuery(token, att.Id), CancellationToken.None);
            Assert.Equal(bytes, file.Content.ToArray());
            Assert.Equal("doc.pdf", file.FileName);
        }

        // Foreign owner -> 403
        var foreignAtt = new PortalAttachment("Quote", foreignQuote.Id, "doc.pdf", "files/doc.pdf", "application/pdf", bytes.Length);
        harness.Attachments.Items.Add(foreignAtt);
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new DownloadPortalAttachmentQuery(token, foreignAtt.Id), CancellationToken.None));

        // Unknown attachable type -> 403
        var unknownTypeAtt = new PortalAttachment("Unknown", Guid.NewGuid(), "doc.pdf", "files/doc.pdf", "application/pdf", bytes.Length);
        harness.Attachments.Items.Add(unknownTypeAtt);
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new DownloadPortalAttachmentQuery(token, unknownTypeAtt.Id), CancellationToken.None));

        // Scoped token mismatch -> 403
        var (scopedToken, _) = harness.SeedToken(contact, scopeType: "Invoice", scopeId: invoice.Id);
        var quoteAtt = harness.Attachments.Items[0];
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => handler.Handle(new DownloadPortalAttachmentQuery(scopedToken, quoteAtt.Id), CancellationToken.None));

        // Missing attachment -> 404
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DownloadPortalAttachmentQuery(token, Guid.NewGuid()), CancellationToken.None));

        // Missing file on disk -> 404
        var missingFileAtt = new PortalAttachment("Quote", quote.Id, "missing.pdf", "files/missing.pdf", "application/pdf", 10);
        harness.Attachments.Items.Add(missingFileAtt);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DownloadPortalAttachmentQuery(token, missingFileAtt.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Branding_ResolvesByCustomDomainOrSlug_AndThrows404WhenMissing()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant("Swiss Corp", "CH");
        var setting = new PortalSetting();
        setting.AssignTenant(tenant.Id);
        setting.SetAddress("swiss-corp", "portal.swiss.ch");
        setting.SetBranding("https://swiss.ch/logo.png", "https://swiss.ch/fav.ico", "#112233", "#445566");
        setting.SetSupport("help@swiss.ch", "https://swiss.ch/privacy");
        harness.Settings.Items.Add(setting);

        var handler = new GetPortalBrandingQueryHandler(harness.BrandingResolver);

        var byDomain = await handler.Handle(new GetPortalBrandingQuery("PORTAL.SWISS.CH", null), CancellationToken.None);
        Assert.Equal("Swiss Corp", byDomain.CompanyName);
        Assert.Equal("CH", byDomain.Region);

        var bySlug = await handler.Handle(new GetPortalBrandingQuery("other.host", "SWISS-CORP"), CancellationToken.None);
        Assert.Equal("swiss-corp", bySlug.PortalSlug);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPortalBrandingQuery("unknown.host", "unknown"), CancellationToken.None));
    }
}
