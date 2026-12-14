// <copyright file="CpqQuoteEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Quoting;

namespace FatturaFacile.UnitTests.Domain.Quoting;

public sealed class CpqQuoteEntitiesTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Statuses_ClassifyTheLifecycle()
    {
        Assert.True(CpqQuoteStatuses.IsValid("draft"));
        Assert.False(CpqQuoteStatuses.IsValid("nope"));
        Assert.False(CpqQuoteStatuses.IsValid(null));
        Assert.False(CpqQuoteStatuses.IsFrozen(CpqQuoteStatuses.Draft));
        Assert.False(CpqQuoteStatuses.IsFrozen(CpqQuoteStatuses.PendingApproval));
        Assert.All(new[] { "sent", "viewed", "negotiating", "accepted", "rejected", "expired", "superseded", "converted" }, status => Assert.True(CpqQuoteStatuses.IsFrozen(status)));
        Assert.All(new[] { "sent", "viewed", "negotiating" }, status => Assert.True(CpqQuoteStatuses.IsOpenForCustomer(status)));
        Assert.False(CpqQuoteStatuses.IsOpenForCustomer(CpqQuoteStatuses.Accepted));
        Assert.All(new[] { "sent", "viewed", "negotiating", "rejected", "expired" }, status => Assert.True(CpqQuoteStatuses.AllowsNewRevision(status)));
        Assert.False(CpqQuoteStatuses.AllowsNewRevision(CpqQuoteStatuses.Draft));
        Assert.False(CpqQuoteStatuses.AllowsNewRevision(CpqQuoteStatuses.Converted));
    }

    [Fact]
    public void LineTypes_SelectionModes_Levels_AndTargets_KnowTheirValues()
    {
        Assert.True(CpqLineTypes.IsValid("product"));
        Assert.False(CpqLineTypes.IsValid("x"));
        Assert.True(CpqLineTypes.IsPriced(CpqLineTypes.ServiceFixed));
        Assert.False(CpqLineTypes.IsPriced(CpqLineTypes.TextNote));
        Assert.False(CpqLineTypes.IsPriced(CpqLineTypes.Subtotal));
        Assert.True(CpqLineTypes.IsBillable(CpqLineTypes.ServiceTimeAndMaterial));
        Assert.False(CpqLineTypes.IsBillable(CpqLineTypes.Subtotal));
        Assert.True(CpqSelectionModes.IsValid("optional"));
        Assert.False(CpqSelectionModes.IsValid(null));
        Assert.True(CpqSignatureLevels.IsValid("qes"));
        Assert.False(CpqSignatureLevels.IsValid("x"));
        Assert.True(CpqConversionTargets.IsValid("invoice"));
        Assert.False(CpqConversionTargets.IsValid(null));
    }

    [Fact]
    public void NewQuote_IsARevisionOneDraft_WithItsOwnChain()
    {
        var quote = new CpqQuote("OFF-2026-00007.01", "OFF", 2026, 7);
        var tenant = Guid.NewGuid();

        quote.AssignTenant(tenant);
        quote.StartChain();

        Assert.Equal(("OFF-2026-00007.01", 2026, 7, 1, "draft"), (quote.QuoteNumber, quote.NumberYear, quote.NumberSequence, quote.Revision, quote.Status));
        Assert.Equal(tenant, quote.TenantId);
        Assert.Equal(quote.Id, quote.RootQuoteId);
        Assert.Null(quote.ParentQuoteId);
        Assert.False(quote.IsFrozen);
        Assert.Equal(("IT", "it-IT", "EUR", 1m, "ses_otp"), (quote.Jurisdiction, quote.Locale, quote.Currency, quote.ExchangeRate, quote.SignatureLevel));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CpqQuote(new string('n', 41), "OFF", 2026, 1));
    }

    [Fact]
    public void SetHeader_ReplacesTheEditableFields_AndToHeaderReadsThemBack()
    {
        var quote = new CpqQuote("OFF-1", "OFF", 2026, 1);
        var contact = Guid.NewGuid();
        var header = new CpqQuoteHeader
        {
            Jurisdiction = "CH",
            Locale = "de-CH",
            ContactId = contact,
            CustomerName = "Muster AG",
            CustomerEmail = "info@muster.ch",
            Currency = "CHF",
            ExchangeRate = 0.95m,
            ValidUntil = new DateOnly(2026, 8, 1),
            PaymentTerms = "30 days",
            HeaderDiscountPercent = 5m,
            MinMarginPercent = 20m,
            AutoConvert = true,
            AutoConvertTarget = CpqConversionTargets.Invoice,
            SignatureLevel = CpqSignatureLevels.Qes,
            BillingAddress = /*lang=json,strict*/ "{\"city\":\"Zurich\"}",
        };

        quote.SetHeader(header);

        Assert.Equal(header, quote.ToHeader());
        Assert.Equal(contact, quote.ContactId);
        Assert.Throws<ArgumentNullException>(() => quote.SetHeader(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => quote.SetHeader(header with { Incoterms = new string('i', 13) }));
    }

    [Fact]
    public void SetTotals_FlagsAMarginBelowTheMinimum()
    {
        var quote = new CpqQuote("OFF-1", "OFF", 2026, 1);
        quote.SetHeader(quote.ToHeader() with { MinMarginPercent = 30m });

        quote.SetTotals(100m, 22m, 122m, 80m, 20m);
        Assert.Equal((100m, 22m, 122m, 80m, 20m, true), (quote.TotalNet, quote.TotalTax, quote.TotalGross, quote.TotalCost, quote.MarginPercent, quote.RequiresApproval));

        quote.SetTotals(100m, 22m, 122m, 50m, 50m);
        Assert.False(quote.RequiresApproval);
        quote.SetTotals(0m, 0m, 0m, 0m, null);
        Assert.False(quote.RequiresApproval);
    }

    [Fact]
    public void RequestApproval_ParksTheDraft_WhichStaysEditable()
    {
        var quote = new CpqQuote("OFF-1", "OFF", 2026, 1);

        quote.RequestApproval();

        Assert.Equal((CpqQuoteStatuses.PendingApproval, true, false), (quote.Status, quote.RequiresApproval, quote.IsFrozen));
        quote.SetHeader(quote.ToHeader() with { CustomerName = "Still editable" });
        Assert.Equal("Still editable", quote.CustomerName);
    }

    [Fact]
    public void Issue_FreezesTheRevision_AndRefusesFurtherEdits()
    {
        var quote = new CpqQuote("OFF-1", "OFF", 2026, 1);
        quote.RequestApproval();

        quote.Issue("{}", new string('a', 64), new DateOnly(2026, 7, 1), new string('b', 64), "pin-hash", Now.AddDays(10), Now);

        Assert.Equal((CpqQuoteStatuses.Sent, false, true, Now), (quote.Status, quote.RequiresApproval, quote.IsFrozen, quote.IssuedAt));
        Assert.Equal((new string('b', 64), "pin-hash", new DateOnly(2026, 7, 1)), (quote.PublicTokenHash, quote.PublicPinHash, quote.ValidUntil));
        var immutable = Assert.Throws<BusinessRuleViolationException>(() => quote.SetHeader(new CpqQuoteHeader()));
        Assert.Equal(CpqQuote.ImmutableCode, immutable.Code);
        Assert.Throws<BusinessRuleViolationException>(quote.RequestApproval);
        Assert.Throws<BusinessRuleViolationException>(() => quote.Issue("{}", "h", new DateOnly(2026, 7, 1), "t", pinHash: null, Now, Now));
    }

    [Fact]
    public void Lifecycle_SupersedesViewsAcceptsRejectsAndConverts()
    {
        var sent = SentQuote();
        sent.MarkViewed(Now);
        sent.MarkViewed(Now.AddHours(1));
        Assert.Equal((CpqQuoteStatuses.Viewed, Now), (sent.Status, sent.ViewedAt));

        sent.Accept(Now.AddDays(1), /*lang=json,strict*/ "{\"x\":true}");
        Assert.Equal((CpqQuoteStatuses.Accepted, Now.AddDays(1), /*lang=json,strict*/ "{\"x\":true}"), (sent.Status, sent.AcceptedAt, sent.CustomerSelections));
        sent.MarkViewed(Now.AddDays(2));
        Assert.Equal(CpqQuoteStatuses.Accepted, sent.Status);

        var order = Guid.NewGuid();
        sent.MarkConvertedToOrder(order);
        Assert.Equal((CpqQuoteStatuses.Converted, order), (sent.Status, sent.ConvertedSalesOrderId));

        var invoiced = SentQuote();
        var invoice = Guid.NewGuid();
        invoiced.MarkConvertedToInvoice(invoice);
        Assert.Equal((CpqQuoteStatuses.Converted, invoice), (invoiced.Status, invoiced.ConvertedInvoiceId));

        var rejected = SentQuote();
        rejected.Reject(Now, "too expensive");
        Assert.Equal((CpqQuoteStatuses.Rejected, Now, "too expensive"), (rejected.Status, rejected.RejectedAt, rejected.RejectionReason));

        var replaced = SentQuote();
        replaced.Supersede();
        Assert.Equal(CpqQuoteStatuses.Superseded, replaced.Status);
        Assert.Null(replaced.PublicTokenHash);
        Assert.Null(replaced.PublicPinHash);
    }

    [Fact]
    public void Documents_AndRevisions_AreRecorded()
    {
        var quote = SentQuote();

        quote.StoreSignedDocument("quotes/a/proposal.pdf", new string('c', 64));
        quote.StoreAuditCertificate("quotes/a/audit-certificate.pdf", new string('d', 64));
        var root = Guid.NewGuid();
        var parent = Guid.NewGuid();
        var next = new CpqQuote("OFF-1.02", "OFF", 2026, 1);
        next.StartRevision(root, parent, 2);

        Assert.Equal(("quotes/a/proposal.pdf", new string('c', 64), "quotes/a/audit-certificate.pdf", new string('d', 64)), (quote.SignedDocumentPath, quote.SignedDocumentHash, quote.AuditCertificatePath, quote.AuditCertificateHash));
        Assert.Equal((root, parent, 2), (next.RootQuoteId, next.ParentQuoteId, next.Revision));
        Assert.ThrowsAny<ArgumentException>(() => quote.StoreSignedDocument(" ", "h"));
    }

    [Fact]
    public void SectionAndLine_KeepTheirContentLineageAndPlace()
    {
        var quote = new CpqQuote("OFF-1", "OFF", 2026, 1);
        var section = new CpqQuoteSection(quote.Id, " Hardware ");
        var origin = Guid.NewGuid();
        section.SetOrigin(origin);
        section.SetContent("Servers", pageBreakBefore: true, 7.5m);
        section.MoveTo(3);
        var line = new CpqQuoteLine(quote.Id, CpqLineTypes.Product, " Server ");
        line.SetValues(new CpqQuoteLineValues { SelectionMode = CpqSelectionModes.Optional, IsDefaultSelected = false, Quantity = 2m, UnitPrice = 10m, TaxRate = 22m, Sku = "SKU", Uom = "EA", TierPrices = "[]" });
        line.Place(section.Id, 4);
        line.SetOrigin(origin);
        line.MoveTo(null, 1);

        Assert.Equal(("Hardware", "Servers", true, 7.5m, 3, origin), (section.Title, section.Description, section.PageBreakBefore, section.DiscountPercent, section.SortOrder, section.OriginId));
        Assert.Equal(("Server", CpqSelectionModes.Optional, false, 2m, 10m, 22m, 1), (line.Description, line.SelectionMode, line.IsDefaultSelected, line.Quantity, line.UnitPrice, line.TaxRate, line.SortOrder));
        Assert.Null(line.SectionId);
        Assert.Throws<ArgumentOutOfRangeException>(() => new CpqQuoteLine(quote.Id, "nope", "x"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CpqQuoteLine(quote.Id, CpqLineTypes.Product, new string('d', 501)));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetValues(new CpqQuoteLineValues { SelectionMode = "nope" }));
        Assert.Throws<ArgumentNullException>(() => line.SetValues(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CpqQuoteSection(quote.Id, new string('t', 191)));
    }

    [Fact]
    public void AuditEvent_CommentAndEnvelope_HoldTheirData()
    {
        var quote = new CpqQuote("OFF-1", "OFF", 2026, 1);
        var tenant = Guid.NewGuid();
        var audit = new CpqAuditEvent(quote.Id, 2, "sent", "user", "10.0.0.1", "[]", "prev", "hash", Now);
        audit.AssignTenant(tenant);
        var comment = new CpqComment(quote.Id, "customer", "Hello");
        var line = Guid.NewGuid();
        comment.SetContext("Jane", line);
        comment.AssignTenant(tenant);
        var envelope = new CpqSignatureEnvelope(quote.Id, CpqSignatureLevels.SesOtp, "native", "Jane");
        envelope.AssignTenant(tenant);
        envelope.SetSigner("CEO", "jane@example.com", "+41790000000");
        envelope.SetOtp("sms", "otp-hash", Now.AddMinutes(10));
        envelope.RegisterFailedOtpAttempt();
        envelope.RegisterFailedOtpAttempt();
        envelope.SetProviderReference("ref-1");

        Assert.Equal((2, "sent", "user", "10.0.0.1", "[]", "prev", "hash", Now, tenant), (audit.Sequence, audit.EventName, audit.Actor, audit.IpAddress, audit.Payload, audit.PreviousHash, audit.EventHash, audit.OccurredAt, audit.TenantId));
        Assert.Equal(("Jane", line, "Hello", "customer"), (comment.AuthorName, comment.LineId, comment.Body, comment.AuthorType));
        Assert.Equal((CpqSignatureEnvelope.Pending, "CEO", "sms", 2, "ref-1"), (envelope.Status, envelope.SignerRole, envelope.OtpChannel, envelope.OtpAttempts, envelope.ProviderReference));

        envelope.SetOtp("email", "other", Now.AddMinutes(20));
        Assert.Equal(0, envelope.OtpAttempts);

        envelope.Sign(new string('e', 64), consentGiven: true, "10.0.0.2", "agent", Now, "{}");
        Assert.Equal((CpqSignatureEnvelope.Completed, new string('e', 64), true, "10.0.0.2", "agent", Now, "{}"), (envelope.Status, envelope.DocumentHash, envelope.ConsentGiven, envelope.SignerIp, envelope.SignerUserAgent, envelope.SignedAt, envelope.VerificationMetadata));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CpqSignatureEnvelope(quote.Id, "nope", "native", "Jane"));
    }

    private static CpqQuote SentQuote()
    {
        var quote = new CpqQuote("OFF-" + Guid.NewGuid().ToString("N")[..8], "OFF", 2026, 1);
        quote.Issue("{}", new string('a', 64), new DateOnly(2026, 7, 1), new string('b', 64), "pin", Now.AddDays(10), Now);
        return quote;
    }
}
