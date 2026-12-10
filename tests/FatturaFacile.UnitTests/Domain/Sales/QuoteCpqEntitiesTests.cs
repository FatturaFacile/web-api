// <copyright file="QuoteCpqEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class QuoteCpqEntitiesTests
{
    [Fact]
    public void Tier_ValidatesTheLevelTheNameAndTheLimits()
    {
        var tier = new QuoteApprovalTier(1, " Manager ", "sales_manager");

        tier.SetLimits(10m, 20m, -5m);
        tier.Describe(2, "Director", "admin");
        tier.SetActive(active: false);
        tier.AssignTenant(Guid.NewGuid());

        Assert.Equal(2, tier.Level);
        Assert.Equal("Director", tier.Name);
        Assert.Equal("admin", tier.ApproverRole);
        Assert.Equal((10m, 20m, -5m), (tier.MaxLineDiscountPercent, tier.MaxGlobalDiscountPercent, tier.MinMarginPercent));
        Assert.False(tier.IsActive);
        Assert.NotNull(tier.TenantId);
        Assert.Throws<ArgumentOutOfRangeException>(() => new QuoteApprovalTier(0, "A", "r"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new QuoteApprovalTier(21, "A", "r"));
        Assert.ThrowsAny<ArgumentException>(() => new QuoteApprovalTier(1, " ", "r"));
        Assert.Throws<ArgumentOutOfRangeException>(() => tier.SetLimits(101m, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => tier.SetLimits(-1m, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => tier.SetLimits(null, null, -100.5m));
        Assert.Throws<ArgumentOutOfRangeException>(() => tier.Describe(0, "A", "r"));
    }

    [Fact]
    public void Tier_AcceptsNoLimitsAtAll()
    {
        var tier = new QuoteApprovalTier(3, "Board", "owner");

        tier.SetLimits(null, null, null);

        Assert.Null(tier.MaxLineDiscountPercent);
        Assert.Null(tier.MaxGlobalDiscountPercent);
        Assert.Null(tier.MinMarginPercent);
        Assert.True(tier.IsActive);
    }

    [Fact]
    public void ApprovalRequest_RecordsTheDecision()
    {
        var approver = Guid.NewGuid();
        var approved = new QuoteApprovalRequest(Guid.NewGuid(), 1, "sales_manager");
        var rejected = new QuoteApprovalRequest(Guid.NewGuid(), 2, "admin");

        approved.AssignTenant(Guid.NewGuid());
        approved.Open(approver, "[]");
        approved.Approve(approver, SalesFixtures.Now);
        rejected.Reject(approver, SalesFixtures.Now, "Too low");

        Assert.Equal(QuoteApprovalStatuses.Approved, approved.Status);
        Assert.Equal(approver, approved.ApprovedBy);
        Assert.Equal(approver, approved.RequestedBy);
        Assert.Equal("[]", approved.Triggers);
        Assert.Equal(SalesFixtures.Now, approved.DecidedAt);
        Assert.NotNull(approved.TenantId);
        Assert.Equal(QuoteApprovalStatuses.Rejected, rejected.Status);
        Assert.Equal(approver, rejected.RejectedBy);
        Assert.Equal("Too low", rejected.RejectionReason);
    }

    [Fact]
    public void SignatureRequest_IsRevokedOnlyWhilePending()
    {
        var pending = new QuoteSignatureRequest(Guid.NewGuid(), "hash", "it", SalesFixtures.Now.AddDays(1));
        var changed = new QuoteSignatureRequest(Guid.NewGuid(), "hash2", "en", SalesFixtures.Now.AddDays(1));
        changed.MarkChangesRequested("Please change", "10.0.0.1", "agent");

        pending.AssignTenant(Guid.NewGuid());
        pending.Revoke(SalesFixtures.Now);
        pending.Revoke(SalesFixtures.Now.AddHours(1));
        changed.Revoke(SalesFixtures.Now);
        pending.SetPdfHash("pdf");

        Assert.Equal(QuoteSignatureStatuses.Revoked, pending.Status);
        Assert.Equal(SalesFixtures.Now, pending.RevokedAt);
        Assert.False(pending.IsPending);
        Assert.Equal("pdf", pending.PdfHash);
        Assert.NotNull(pending.TenantId);
        Assert.Equal(QuoteSignatureStatuses.ChangesRequested, changed.Status);
        Assert.Null(changed.RevokedAt);
        Assert.Equal("Please change", changed.ChangeRequest);
        Assert.Equal("10.0.0.1", changed.IpAddress);
        Assert.Equal("agent", changed.UserAgent);
    }

    [Fact]
    public void Quote_SignedWithATypedSignatureKeepsNoImage()
    {
        var harness = new SalesHarness();
        var quote = harness.AddQuote();

        quote.Sign("Jane", signatureData: null, SalesFixtures.Now);

        Assert.Equal(QuoteStatus.Accepted, quote.Status);
        Assert.Null(quote.SignatureData);
        Assert.Equal("Jane", quote.SignedBy);
        Assert.True(quote.IsSigned);
    }
}
