// <copyright file="PortalMagicLinkQuotesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Portal.Documents;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Portal;

public sealed class PortalMagicLinkQuotesTests
{
    [Fact]
    public async Task MagicLinkQuote_ShowPdfApproveReject_WorkEndToEndAndEnforceScope()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var other = harness.SeedContact(tenant.Id, "Other");

        var draftQuote = new Quote(contact.Id, "Q-M-DRAFT", new DateOnly(2026, 12, 1), "CHF");
        draftQuote.AssignTenant(tenant.Id);
        harness.Quotes.Items.Add(draftQuote);

        var sentQuote = new Quote(contact.Id, "Q-M-100", new DateOnly(2026, 12, 5), "CHF");
        sentQuote.AssignTenant(tenant.Id);
        sentQuote.ChangeStatus(QuoteStatus.Sent);
        harness.Quotes.Items.Add(sentQuote);

        var sentItem = new QuoteItem(sentQuote.Id, "Consulting", 2m, 150m, 8.1m);
        sentItem.AssignTenant(tenant.Id);
        harness.QuoteItems.Items.Add(sentItem);

        var rejectableQuote = new Quote(contact.Id, "Q-M-101", new DateOnly(2026, 12, 6), "CHF");
        rejectableQuote.AssignTenant(tenant.Id);
        rejectableQuote.ChangeStatus(QuoteStatus.Sent);
        harness.Quotes.Items.Add(rejectableQuote);

        var foreignQuote = new Quote(other.Id, "Q-M-999", new DateOnly(2026, 12, 7), "CHF");
        foreignQuote.AssignTenant(tenant.Id);
        foreignQuote.ChangeStatus(QuoteStatus.Sent);
        harness.Quotes.Items.Add(foreignQuote);

        var (dashboardToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType);
        var (scopedSentToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: "App\\Models\\Quote", scopeId: sentQuote.Id);
        var (scopedRejectToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: nameof(Quote), scopeId: rejectableQuote.Id);
        var (scopedDraftToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: nameof(Quote), scopeId: draftQuote.Id);
        var (scopedForeignToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: nameof(Quote), scopeId: foreignQuote.Id);
        var (wrongScopeToken, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType, scopeType: "App\\Models\\Invoice", scopeId: Guid.NewGuid());

        // Show (unscoped -> latest non-draft = rejectableQuote; scoped -> sentQuote)
        var showHandler = new GetMagicLinkQuoteQueryHandler(harness.TokenService, harness.Quotes, harness.QuoteItems);
        var latestShown = await showHandler.Handle(new GetMagicLinkQuoteQuery(dashboardToken), CancellationToken.None);
        Assert.Equal("Q-M-101", latestShown.QuoteNumber);

        var scopedShown = await showHandler.Handle(new GetMagicLinkQuoteQuery(scopedSentToken), CancellationToken.None);
        Assert.Equal("Q-M-100", scopedShown.QuoteNumber);
        Assert.Single(scopedShown.Items!);
        Assert.Contains(harness.ActivityLogs.Items, l => string.Equals(l.Action, "quote_viewed", StringComparison.Ordinal) && l.SubjectId == sentQuote.Id);

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => showHandler.Handle(new GetMagicLinkQuoteQuery(wrongScopeToken), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => showHandler.Handle(new GetMagicLinkQuoteQuery(scopedDraftToken), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => showHandler.Handle(new GetMagicLinkQuoteQuery(scopedForeignToken), CancellationToken.None));

        // PDF
        var pdfHandler = new DownloadMagicLinkQuotePdfQueryHandler(harness.TokenService, harness.Quotes, CreateQuotePdfRenderer(harness));
        var pdf = await pdfHandler.Handle(new DownloadMagicLinkQuotePdfQuery(scopedSentToken), CancellationToken.None);
        Assert.Equal("application/pdf", pdf.ContentType);
        Assert.True(pdf.Content.Length > 0);
        Assert.Contains(harness.ActivityLogs.Items, l => string.Equals(l.Action, "quote_pdf_downloaded", StringComparison.Ordinal) && l.SubjectId == sentQuote.Id);
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => pdfHandler.Handle(new DownloadMagicLinkQuotePdfQuery(wrongScopeToken), CancellationToken.None));

        // Approve
        var approveValidator = new ApproveMagicLinkQuoteCommandValidator();
        Assert.False((await approveValidator.ValidateAsync(new ApproveMagicLinkQuoteCommand(scopedSentToken, string.Empty))).IsValid);
        Assert.False((await approveValidator.ValidateAsync(new ApproveMagicLinkQuoteCommand(scopedSentToken, "Mario", null, new string('x', 1001)))).IsValid);
        Assert.True((await approveValidator.ValidateAsync(new ApproveMagicLinkQuoteCommand(scopedSentToken, "Mario Rossi", null, "OK"))).IsValid);

        var approveHandler = new ApproveMagicLinkQuoteCommandHandler(harness.TokenService, harness.Quotes, harness.QuoteItems, harness.Time, harness.UnitOfWork.Object);
        var approved = await approveHandler.Handle(new ApproveMagicLinkQuoteCommand(scopedSentToken, "Mario Rossi", "sig", "Approved via link"), CancellationToken.None);
        Assert.True(approved.IsAccepted);
        Assert.Equal("Mario Rossi", approved.SignedBy);
        Assert.Contains("Customer Acceptance Note: Approved via link", approved.Notes, StringComparison.Ordinal);

        // Already accepted -> 422
        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => approveHandler.Handle(new ApproveMagicLinkQuoteCommand(scopedSentToken, "Mario Rossi"), CancellationToken.None));

        // Reject
        var rejectValidator = new RejectMagicLinkQuoteCommandValidator();
        Assert.False((await rejectValidator.ValidateAsync(new RejectMagicLinkQuoteCommand(scopedRejectToken, new string('a', 1001)))).IsValid);
        Assert.True((await rejectValidator.ValidateAsync(new RejectMagicLinkQuoteCommand(scopedRejectToken, "Too expensive"))).IsValid);

        var rejectHandler = new RejectMagicLinkQuoteCommandHandler(harness.TokenService, harness.Quotes, harness.QuoteItems, harness.UnitOfWork.Object);
        var rejected = await rejectHandler.Handle(new RejectMagicLinkQuoteCommand(scopedRejectToken, "Too expensive"), CancellationToken.None);
        Assert.True(rejected.IsRejected);
        Assert.Contains("Too expensive", rejected.Notes, StringComparison.Ordinal);

        // Accepted quote cannot be rejected -> 422
        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rejectHandler.Handle(new RejectMagicLinkQuoteCommand(scopedSentToken, "Late"), CancellationToken.None));
        // Already rejected quote cannot be rejected again -> 422
        _ = await Assert.ThrowsAsync<FieldRuleViolationException>(() => rejectHandler.Handle(new RejectMagicLinkQuoteCommand(scopedRejectToken, "Again"), CancellationToken.None));
    }

    [Fact]
    public async Task MagicLinkQuote_WhenCustomerHasNoQuotes_ThrowsNotFound()
    {
        var harness = new PortalTestHarness();
        var tenant = harness.SeedTenant();
        var contact = harness.SeedContact(tenant.Id);
        var (token, _) = harness.SeedToken(contact, PortalAccessToken.DashboardType);

        var handler = new GetMagicLinkQuoteQueryHandler(harness.TokenService, harness.Quotes, harness.QuoteItems);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetMagicLinkQuoteQuery(token), CancellationToken.None));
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
        var renderEngine = new PrintRenderEngine([new PrintPdfRenderer(new BarcodeService(new Mock<IQrCodeEncoder>().Object))]);
        return new PortalQuotePdfRenderer(harness.PrintTemplates, loader, dataResolver, renderEngine);
    }
}
