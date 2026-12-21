// <copyright file="PortalServiceReportsAndTicketsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal;
using FatturaFacile.Application.Portal.ServiceReports;
using FatturaFacile.Application.Portal.Tickets;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Portal;

public sealed class PortalServiceReportsAndTicketsTests
{
    [Fact]
    public async Task ServiceReports_ListAndPdf_EnforceScopeVisibilityAndOwnership()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");

        var visibleReport = new PortalServiceReport(contact.Id, "SR-2026-1");
        visibleReport.AssignTenant(tenant.Id);
        visibleReport.SetDetails(new DateOnly(2026, 12, 10), "Via Roma 1", "Replaced filter", 3.5m);
        visibleReport.Sign(new DateTime(2026, 12, 10, 15, 0, 0, DateTimeKind.Utc));
        harness.ServiceReports.Items.Add(visibleReport);

        var line = new PortalServiceReportLine(visibleReport.Id, "HEPA Filter", 2m, "pcs", 45m, 90m, 1);
        line.AssignTenant(tenant.Id);
        harness.ServiceReportLines.Items.Add(line);

        var att = new PortalAttachment(nameof(PortalServiceReport), visibleReport.Id, "photo.jpg", "reports/photo.jpg", "image/jpeg", 123);
        att.AssignTenant(tenant.Id);
        harness.Attachments.Items.Add(att);

        var hiddenReport = new PortalServiceReport(contact.Id, "SR-2026-HIDDEN");
        hiddenReport.AssignTenant(tenant.Id);
        hiddenReport.SetPortalVisibility(false);
        harness.ServiceReports.Items.Add(hiddenReport);

        var foreignReport = new PortalServiceReport(other.Id, "SR-2026-FOREIGN");
        foreignReport.AssignTenant(tenant.Id);
        harness.ServiceReports.Items.Add(foreignReport);

        var (dashboardToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType);
        var (scopedReportToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: "App\\Models\\ServiceReport", scopeId: visibleReport.Id);
        var (wrongScopeToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: "App\\Models\\Quote", scopeId: Guid.NewGuid());

        var listHandler = new ListPortalServiceReportsQueryHandler(
            harness.TokenService,
            harness.ServiceReports,
            harness.ServiceReportLines,
            harness.Attachments,
            harness.GridQuery);

        var listResult = await listHandler.Handle(new ListPortalServiceReportsQuery(dashboardToken, GridRequest.Default), CancellationToken.None);
        var dto = Assert.Single(listResult.Page!.Items);
        Assert.Equal("SR-2026-1", dto.ReportNumber);
        Assert.True(dto.IsSigned);
        Assert.Single(dto.Lines);
        Assert.Single(dto.Attachments);

        var scopedList = await listHandler.Handle(new ListPortalServiceReportsQuery(scopedReportToken, GridRequest.Default), CancellationToken.None);
        Assert.Single(scopedList.Page!.Items);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => listHandler.Handle(new ListPortalServiceReportsQuery(wrongScopeToken, GridRequest.Default), CancellationToken.None));

        var pdfHandler = new DownloadPortalServiceReportPdfQueryHandler(
            harness.TokenService,
            harness.ServiceReports,
            harness.ServiceReportLines);

        var pdf = await pdfHandler.Handle(new DownloadPortalServiceReportPdfQuery(dashboardToken, visibleReport.Id), CancellationToken.None);
        Assert.Equal("application/pdf", pdf.ContentType);
        Assert.True(pdf.Content.Length > 0);
        Assert.Contains(harness.ActivityLogs.Items, l => string.Equals(l.Action, "service_report_downloaded", StringComparison.Ordinal) && l.SubjectId == visibleReport.Id);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => pdfHandler.Handle(new DownloadPortalServiceReportPdfQuery(dashboardToken, hiddenReport.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => pdfHandler.Handle(new DownloadPortalServiceReportPdfQuery(dashboardToken, foreignReport.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => pdfHandler.Handle(new DownloadPortalServiceReportPdfQuery(wrongScopeToken, visibleReport.Id), CancellationToken.None));
    }

    [Fact]
    public async Task SessionTickets_CreateListAndValidateOwnedLinksAndAttachments()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");
        var (sessionToken, _) = harness.SeedToken(contact, PortalAccessToken.SessionTokenType);

        var ownedInvoice = new Invoice(contact.Id, "INV-T1", InvoiceTypes.Standard, new DateOnly(2026, 12, 1), "EUR");
        ownedInvoice.AssignTenant(tenant.Id);
        harness.Invoices.Items.Add(ownedInvoice);

        var foreignInvoice = new Invoice(other.Id, "INV-T9", InvoiceTypes.Standard, new DateOnly(2026, 12, 1), "EUR");
        foreignInvoice.AssignTenant(tenant.Id);
        harness.Invoices.Items.Add(foreignInvoice);

        var foreignOrder = new SalesOrder(other.Id, "ORD-T9", new DateOnly(2026, 12, 1), "EUR");
        foreignOrder.AssignTenant(tenant.Id);
        harness.SalesOrders.Items.Add(foreignOrder);

        var foreignDdt = new DeliveryNote(other.Id, "DDT-T9", new DateOnly(2026, 12, 1));
        foreignDdt.AssignTenant(tenant.Id);
        harness.DeliveryNotes.Items.Add(foreignDdt);

        var validator = new CreatePortalSessionTicketCommandValidator();
        Assert.False((await validator.ValidateAsync(new CreatePortalSessionTicketCommand(sessionToken, "bad_kind", "Subj", "Desc"))).IsValid);
        Assert.False((await validator.ValidateAsync(new CreatePortalSessionTicketCommand(sessionToken, "inquiry", string.Empty, "Desc"))).IsValid);
        Assert.False((await validator.ValidateAsync(new CreatePortalSessionTicketCommand(
            sessionToken,
            "inquiry",
            "Subj",
            "Desc",
            Attachments: [new PortalTicketAttachmentInput("script.exe", "application/octet-stream", new byte[] { 1, 2 })]))).IsValid);

        var createHandler = new CreatePortalSessionTicketCommandHandler(
            harness.TokenService,
            harness.Contacts,
            harness.Invoices,
            harness.SalesOrders,
            harness.DeliveryNotes,
            harness.Tickets,
            harness.TicketMessages,
            harness.Attachments,
            harness.AttachmentStore,
            harness.Time,
            harness.UnitOfWork.Object);

        // Foreign links -> 422
        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => createHandler.Handle(
            new CreatePortalSessionTicketCommand(sessionToken, "invoice_dispute", "Wrong amount", "Details", InvoiceId: foreignInvoice.Id),
            CancellationToken.None));
        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => createHandler.Handle(
            new CreatePortalSessionTicketCommand(sessionToken, "inquiry", "Order", "Details", OrderId: foreignOrder.Id),
            CancellationToken.None));
        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => createHandler.Handle(
            new CreatePortalSessionTicketCommand(sessionToken, "defective_goods", "Damaged", "Details", DdtId: foreignDdt.Id),
            CancellationToken.None));

        var created = await createHandler.Handle(
            new CreatePortalSessionTicketCommand(
                sessionToken,
                "defective_goods",
                "Damaged item",
                "Box arrived crushed",
                InvoiceId: ownedInvoice.Id,
                Attachments: [new PortalTicketAttachmentInput("photo.png", "image/png", "%PNG"u8.ToArray())]),
            CancellationToken.None);

        Assert.Equal("high", created.Priority);
        Assert.Equal("Damaged item", created.Subject);
        Assert.Single(created.Messages);
        Assert.Single(created.Attachments);
        Assert.Single(harness.AttachmentStore.Files);
        Assert.Contains(harness.ActivityLogs.Items, l => string.Equals(l.Action, "ticket_created", StringComparison.Ordinal) && l.SubjectId == created.Id);

        // Internal message must not be exposed
        var internalMsg = new PortalTicketMessage(created.Id, "staff", "Agent", "Internal note", isInternal: true);
        internalMsg.AssignTenant(tenant.Id);
        harness.TicketMessages.Items.Add(internalMsg);

        var listHandler = new ListPortalSessionTicketsQueryHandler(harness.TokenService, harness.Tickets, harness.TicketMessages, harness.Attachments);
        var listed = await listHandler.Handle(new ListPortalSessionTicketsQuery(sessionToken), CancellationToken.None);
        var listedTicket = Assert.Single(listed);
        Assert.Single(listedTicket.Messages);
    }

    [Fact]
    public async Task MagicLinkTickets_ListAndReply_EnforceScopeValidationAndOwnership()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");

        var ticket = new PortalTicket(contact.Id, "Need help");
        ticket.AssignTenant(tenant.Id);
        ticket.SetDetails("TKT-2026-0001", "Initial issue", "medium", "inquiry");
        harness.Tickets.Items.Add(ticket);

        var foreignTicket = new PortalTicket(other.Id, "Other ticket");
        foreignTicket.AssignTenant(tenant.Id);
        harness.Tickets.Items.Add(foreignTicket);

        var (dashboardToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType);
        var (scopedTicketToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: "App\\Models\\Ticket", scopeId: ticket.Id);
        var (wrongScopeToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: "App\\Models\\Quote", scopeId: Guid.NewGuid());

        var listHandler = new ListMagicLinkTicketsQueryHandler(harness.TokenService, harness.Tickets, harness.TicketMessages, harness.Attachments);
        var page = await listHandler.Handle(new ListMagicLinkTicketsQuery(dashboardToken, Page: 1), CancellationToken.None);
        Assert.Equal(1, page.Total);
        Assert.Single(page.Items);

        var scopedPage = await listHandler.Handle(new ListMagicLinkTicketsQuery(scopedTicketToken, Page: 1), CancellationToken.None);
        Assert.Single(scopedPage.Items);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => listHandler.Handle(new ListMagicLinkTicketsQuery(wrongScopeToken, Page: 1), CancellationToken.None));

        var replyValidator = new ReplyMagicLinkTicketCommandValidator();
        Assert.False((await replyValidator.ValidateAsync(new ReplyMagicLinkTicketCommand(dashboardToken, ticket.Id, string.Empty))).IsValid);
        Assert.False((await replyValidator.ValidateAsync(new ReplyMagicLinkTicketCommand(
            dashboardToken,
            ticket.Id,
            "Hello",
            Attachments: [new PortalTicketAttachmentInput("bad.exe", "application/octet-stream", new byte[] { 1 })]))).IsValid);

        var replyHandler = new ReplyMagicLinkTicketCommandHandler(
            harness.TokenService,
            harness.Contacts,
            harness.Tickets,
            harness.TicketMessages,
            harness.Attachments,
            harness.AttachmentStore,
            harness.UnitOfWork.Object);

        var reply = await replyHandler.Handle(
            new ReplyMagicLinkTicketCommand(
                scopedTicketToken,
                ticket.Id,
                "Here is the receipt",
                AuthorName: null,
                Attachments: [new PortalTicketAttachmentInput("receipt.pdf", "application/pdf", "%PDF-1.4"u8.ToArray())]),
            CancellationToken.None);

        Assert.Equal("Here is the receipt", reply.Message);
        Assert.Equal("Client Corp", reply.AuthorName);
        Assert.Contains(harness.ActivityLogs.Items, l => string.Equals(l.Action, "ticket_replied", StringComparison.Ordinal) && l.SubjectId == ticket.Id);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => replyHandler.Handle(
            new ReplyMagicLinkTicketCommand(dashboardToken, foreignTicket.Id, "Sneaky"),
            CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => replyHandler.Handle(
            new ReplyMagicLinkTicketCommand(wrongScopeToken, ticket.Id, "Wrong scope"),
            CancellationToken.None));
    }
}
