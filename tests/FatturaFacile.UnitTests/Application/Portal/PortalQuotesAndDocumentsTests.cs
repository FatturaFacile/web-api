// <copyright file="PortalQuotesAndDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Portal.Documents;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Sales.QrBills;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Portal;

public sealed class PortalQuotesAndDocumentsTests
{
    [Fact]
    public async Task SessionInvoicePdfAndXml_RespectOwnershipAndAvailability()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");
        var (sessionToken, _) = harness.SeedToken(contact, PortalAccessToken.SessionTokenType);

        var invWithXml = new Invoice(contact.Id, "INV-10", InvoiceTypes.Standard, new DateOnly(2026, 12, 1), "EUR");
        invWithXml.AssignTenant(tenant.Id);
        harness.Invoices.Items.Add(invWithXml);

        var sdi = new SdiInvoiceMetadata(invWithXml.Id);
        sdi.AssignTenant(tenant.Id);
        sdi.RecordGenerated("FPR12", "IT01234567890_00001.xml", "<FatturaElettronica/>");
        harness.SdiInvoiceMetadata.Items.Add(sdi);

        var invNoXml = new Invoice(contact.Id, "INV-11", InvoiceTypes.Standard, new DateOnly(2026, 12, 2), "EUR");
        invNoXml.AssignTenant(tenant.Id);
        harness.Invoices.Items.Add(invNoXml);

        var foreignInv = new Invoice(other.Id, "INV-99", InvoiceTypes.Standard, new DateOnly(2026, 12, 3), "EUR");
        foreignInv.AssignTenant(tenant.Id);
        harness.Invoices.Items.Add(foreignInv);

        var pdfRenderer = CreateInvoicePdfRenderer(harness);
        var pdfHandler = new DownloadPortalInvoicePdfQueryHandler(harness.TokenService, harness.Invoices, pdfRenderer);
        var pdf = await pdfHandler.Handle(new DownloadPortalInvoicePdfQuery(sessionToken, invWithXml.Id), CancellationToken.None);
        Assert.Equal("application/pdf", pdf.ContentType);
        Assert.True(pdf.Content.Length > 0);
        Assert.Contains(harness.ActivityLogs.Items, l => string.Equals(l.Action, "invoice_downloaded", StringComparison.Ordinal) && l.SubjectId == invWithXml.Id);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => pdfHandler.Handle(new DownloadPortalInvoicePdfQuery(sessionToken, foreignInv.Id), CancellationToken.None));

        var xmlHandler = new DownloadPortalInvoiceXmlQueryHandler(harness.TokenService, harness.Invoices, harness.SdiInvoiceMetadata);
        var xml = await xmlHandler.Handle(new DownloadPortalInvoiceXmlQuery(sessionToken, invWithXml.Id), CancellationToken.None);
        Assert.Equal("application/xml", xml.ContentType);
        Assert.Equal("IT01234567890_00001.xml", xml.FileName);
        Assert.Contains(harness.ActivityLogs.Items, l => string.Equals(l.Action, "invoice_xml_downloaded", StringComparison.Ordinal) && l.SubjectId == invWithXml.Id);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => xmlHandler.Handle(new DownloadPortalInvoiceXmlQuery(sessionToken, invNoXml.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => xmlHandler.Handle(new DownloadPortalInvoiceXmlQuery(sessionToken, foreignInv.Id), CancellationToken.None));
    }

    [Fact]
    public async Task MagicLinkInvoices_ListAndPdf_EnforceScopeAndOwnership()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");

        var inv1 = new Invoice(contact.Id, "INV-M1", InvoiceTypes.Standard, new DateOnly(2026, 12, 1), "EUR");
        inv1.AssignTenant(tenant.Id);
        harness.Invoices.Items.Add(inv1);

        var inv2 = new Invoice(contact.Id, "INV-M2", InvoiceTypes.Standard, new DateOnly(2026, 12, 2), "EUR");
        inv2.AssignTenant(tenant.Id);
        harness.Invoices.Items.Add(inv2);

        var foreignInv = new Invoice(other.Id, "INV-M9", InvoiceTypes.Standard, new DateOnly(2026, 12, 3), "EUR");
        foreignInv.AssignTenant(tenant.Id);
        harness.Invoices.Items.Add(foreignInv);

        var (dashboardToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType);
        var (scopedInvToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: "App\\Models\\Invoice", scopeId: inv1.Id);
        var (wrongScopeToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: "App\\Models\\Quote", scopeId: Guid.NewGuid());

        var listHandler = new ListMagicLinkInvoicesQueryHandler(harness.TokenService, harness.Invoices, harness.InvoiceItems, harness.GridQuery);

        var all = await listHandler.Handle(new ListMagicLinkInvoicesQuery(dashboardToken, GridRequest.Default), CancellationToken.None);
        Assert.Equal(2, all.Page!.Items.Count);

        var scopedList = await listHandler.Handle(new ListMagicLinkInvoicesQuery(scopedInvToken, GridRequest.Default), CancellationToken.None);
        Assert.Equal("INV-M1", Assert.Single(scopedList.Page!.Items).InvoiceNumber);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => listHandler.Handle(new ListMagicLinkInvoicesQuery(wrongScopeToken, GridRequest.Default), CancellationToken.None));

        var pdfHandler = new DownloadMagicLinkInvoicePdfQueryHandler(harness.TokenService, harness.Invoices, CreateInvoicePdfRenderer(harness));
        var pdf = await pdfHandler.Handle(new DownloadMagicLinkInvoicePdfQuery(scopedInvToken, inv1.Id), CancellationToken.None);
        Assert.Equal("application/pdf", pdf.ContentType);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => pdfHandler.Handle(new DownloadMagicLinkInvoicePdfQuery(scopedInvToken, inv2.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => pdfHandler.Handle(new DownloadMagicLinkInvoicePdfQuery(dashboardToken, foreignInv.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => pdfHandler.Handle(new DownloadMagicLinkInvoicePdfQuery(wrongScopeToken, inv1.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Quotes_ListShowPdfApproveReject_EnforceRulesAndAudit()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");
        var (sessionToken, _) = harness.SeedToken(contact, PortalAccessToken.SessionTokenType);

        var sentQuote = new Quote(contact.Id, "Q-100", new DateOnly(2026, 12, 1), "EUR");
        sentQuote.AssignTenant(tenant.Id);
        sentQuote.ChangeStatus(QuoteStatus.Sent);
        sentQuote.SetTotals(100m, 0m, 100m, 22m, 122m);
        harness.Quotes.Items.Add(sentQuote);

        var quoteItem = new QuoteItem(sentQuote.Id, "Consulting", 1m, 100m, 22m);
        quoteItem.AssignTenant(tenant.Id);
        harness.QuoteItems.Items.Add(quoteItem);

        var rejectableQuote = new Quote(contact.Id, "Q-101", new DateOnly(2026, 12, 2), "EUR");
        rejectableQuote.AssignTenant(tenant.Id);
        rejectableQuote.ChangeStatus(QuoteStatus.Sent);
        harness.Quotes.Items.Add(rejectableQuote);

        var expiredQuote = new Quote(contact.Id, "Q-EXP", new DateOnly(2026, 11, 1), "EUR");
        expiredQuote.AssignTenant(tenant.Id);
        expiredQuote.Expire();
        harness.Quotes.Items.Add(expiredQuote);

        var draftQuote = new Quote(contact.Id, "Q-DRAFT", new DateOnly(2026, 12, 3), "EUR");
        draftQuote.AssignTenant(tenant.Id);
        harness.Quotes.Items.Add(draftQuote);

        var foreignQuote = new Quote(other.Id, "Q-FOREIGN", new DateOnly(2026, 12, 4), "EUR");
        foreignQuote.AssignTenant(tenant.Id);
        foreignQuote.ChangeStatus(QuoteStatus.Sent);
        harness.Quotes.Items.Add(foreignQuote);

        // List & Show
        var listHandler = new ListPortalQuotesQueryHandler(harness.TokenService, harness.Quotes, harness.QuoteItems, harness.GridQuery);
        var list = await listHandler.Handle(new ListPortalQuotesQuery(sessionToken, GridRequest.Default), CancellationToken.None);
        Assert.Equal(3, list.Page!.Items.Count);

        var showHandler = new GetPortalQuoteQueryHandler(harness.TokenService, harness.Quotes, harness.QuoteItems);
        var shown = await showHandler.Handle(new GetPortalQuoteQuery(sessionToken, sentQuote.Id), CancellationToken.None);
        Assert.Equal("Q-100", shown.QuoteNumber);
        Assert.Single(shown.Items!);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => showHandler.Handle(new GetPortalQuoteQuery(sessionToken, draftQuote.Id), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => showHandler.Handle(new GetPortalQuoteQuery(sessionToken, foreignQuote.Id), CancellationToken.None));

        // PDF
        var pdfHandler = new DownloadPortalQuotePdfQueryHandler(harness.TokenService, harness.Quotes, CreateQuotePdfRenderer(harness));
        var pdf = await pdfHandler.Handle(new DownloadPortalQuotePdfQuery(sessionToken, sentQuote.Id), CancellationToken.None);
        Assert.Equal("application/pdf", pdf.ContentType);
        Assert.Contains(harness.ActivityLogs.Items, l => string.Equals(l.Action, "quote_pdf_downloaded", StringComparison.Ordinal) && l.SubjectId == sentQuote.Id);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => pdfHandler.Handle(new DownloadPortalQuotePdfQuery(sessionToken, draftQuote.Id), CancellationToken.None));

        // Approve
        var approveValidator = new ApprovePortalQuoteCommandValidator();
        Assert.False((await approveValidator.ValidateAsync(new ApprovePortalQuoteCommand(sessionToken, sentQuote.Id, string.Empty))).IsValid);
        Assert.True((await approveValidator.ValidateAsync(new ApprovePortalQuoteCommand(sessionToken, sentQuote.Id, "Mario Rossi", null, "OK"))).IsValid);

        var approveHandler = new ApprovePortalQuoteCommandHandler(harness.TokenService, harness.Quotes, harness.QuoteItems, harness.Time, harness.UnitOfWork.Object);
        var approved = await approveHandler.Handle(new ApprovePortalQuoteCommand(sessionToken, sentQuote.Id, "Mario Rossi", "sig", "Looks good"), CancellationToken.None);
        Assert.True(approved.IsAccepted);
        Assert.Equal("Mario Rossi", approved.SignedBy);
        Assert.Contains("Customer Acceptance Note: Looks good", approved.Notes, StringComparison.Ordinal);

        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => approveHandler.Handle(new ApprovePortalQuoteCommand(sessionToken, sentQuote.Id, "Mario Rossi"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => approveHandler.Handle(new ApprovePortalQuoteCommand(sessionToken, expiredQuote.Id, "Mario Rossi"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => approveHandler.Handle(new ApprovePortalQuoteCommand(sessionToken, draftQuote.Id, "Mario Rossi"), CancellationToken.None));

        // Reject
        var rejectValidator = new RejectPortalQuoteCommandValidator();
        Assert.False((await rejectValidator.ValidateAsync(new RejectPortalQuoteCommand(sessionToken, rejectableQuote.Id, new string('a', 1001)))).IsValid);

        var rejectHandler = new RejectPortalQuoteCommandHandler(harness.TokenService, harness.Quotes, harness.QuoteItems, harness.UnitOfWork.Object);
        var rejected = await rejectHandler.Handle(new RejectPortalQuoteCommand(sessionToken, rejectableQuote.Id, "Too expensive"), CancellationToken.None);
        Assert.True(rejected.IsRejected);
        Assert.Contains("Too expensive", rejected.Notes, StringComparison.Ordinal);

        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rejectHandler.Handle(new RejectPortalQuoteCommand(sessionToken, sentQuote.Id, "Late"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rejectHandler.Handle(new RejectPortalQuoteCommand(sessionToken, expiredQuote.Id, "Late"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => rejectHandler.Handle(new RejectPortalQuoteCommand(sessionToken, foreignQuote.Id, "Nope"), CancellationToken.None));
    }

    private static PortalInvoicePdfRenderer CreateInvoicePdfRenderer(PortalTestHarness harness)
    {
        var loader = new PrintTemplateLoader(
            harness.PrintTemplates,
            new InMemoryRepository<ProtectedRegulatoryZone>(),
            new InMemoryRepository<PrintDocumentTemplateVersion>());
        var qrFactory = new InvoiceQrBillFactory(
            harness.Companies,
            harness.Contacts,
            harness.ContactAddresses,
            new Mock<IQrCodeEncoder>().Object,
            new Mock<ITranslator>().Object);
        var dataResolver = new PrintDataResolver(
            [new InvoicePrintDocumentData(harness.Invoices, harness.InvoiceItems, harness.Contacts, harness.ContactAddresses, harness.SdiInvoiceMetadata, qrFactory)],
            new Mock<ITranslator>().Object,
            new Mock<IPrintCompanyReader>().Object);
        var renderEngine = new PrintRenderEngine([new PrintPdfRenderer(new BarcodeService(new Mock<FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder>().Object))]);
        return new PortalInvoicePdfRenderer(harness.PrintTemplates, loader, dataResolver, renderEngine);
    }

    private static PortalQuotePdfRenderer CreateQuotePdfRenderer(PortalTestHarness harness)
    {
        var loader = new PrintTemplateLoader(
            harness.PrintTemplates,
            new InMemoryRepository<ProtectedRegulatoryZone>(),
            new InMemoryRepository<PrintDocumentTemplateVersion>());
        var dataResolver = new PrintDataResolver(
            [new QuotePrintDocumentData(harness.Quotes, harness.QuoteItems, harness.Contacts, harness.ContactAddresses)],
            new Mock<ITranslator>().Object,
            new Mock<IPrintCompanyReader>().Object);
        var renderEngine = new PrintRenderEngine([new PrintPdfRenderer(new BarcodeService(new Mock<FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder>().Object))]);
        return new PortalQuotePdfRenderer(harness.PrintTemplates, loader, dataResolver, renderEngine);
    }
}
