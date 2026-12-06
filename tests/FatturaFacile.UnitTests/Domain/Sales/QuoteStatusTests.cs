// <copyright file="QuoteStatusTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class QuoteStatusTests
{
    [Fact]
    public void Machine_ListsTheEightStatuses() =>
        Assert.Equal(
            ["draft", "pending_approval", "approved", "sent", "accepted", "rejected", "expired", "superseded"],
            QuoteStatus.Machine.Statuses);

    [Theory]
    [InlineData(QuoteStatus.Draft, QuoteStatus.PendingApproval, true)]
    [InlineData(QuoteStatus.Draft, QuoteStatus.Accepted, true)]
    [InlineData(QuoteStatus.Draft, QuoteStatus.Superseded, true)]
    [InlineData(QuoteStatus.PendingApproval, QuoteStatus.Approved, true)]
    [InlineData(QuoteStatus.PendingApproval, QuoteStatus.Rejected, true)]
    [InlineData(QuoteStatus.PendingApproval, QuoteStatus.Sent, false)]
    [InlineData(QuoteStatus.PendingApproval, QuoteStatus.Accepted, false)]
    [InlineData(QuoteStatus.Approved, QuoteStatus.Sent, true)]
    [InlineData(QuoteStatus.Approved, QuoteStatus.Draft, false)]
    [InlineData(QuoteStatus.Sent, QuoteStatus.Accepted, true)]
    [InlineData(QuoteStatus.Sent, QuoteStatus.Draft, false)]
    [InlineData(QuoteStatus.Accepted, QuoteStatus.Rejected, false)]
    [InlineData(QuoteStatus.Rejected, QuoteStatus.Draft, false)]
    [InlineData(QuoteStatus.Expired, QuoteStatus.Sent, false)]
    [InlineData(QuoteStatus.Superseded, QuoteStatus.Draft, false)]
    [InlineData(QuoteStatus.Invoiced, QuoteStatus.Accepted, false)]
    public void Machine_FollowsTheLaravelTransitionTable(string from, string to, bool expected) =>
        Assert.Equal(expected, QuoteStatus.Machine.Allows(from, to));

    [Theory]
    [InlineData(QuoteStatus.Accepted)]
    [InlineData(QuoteStatus.Rejected)]
    [InlineData(QuoteStatus.Expired)]
    [InlineData(QuoteStatus.Superseded)]
    public void Machine_FinalStatuses_HaveNoTarget(string status) =>
        Assert.True(QuoteStatus.Machine.IsFinal(status));

    [Fact]
    public void Lists_AreTheOpenExpirableAndManualStatuses()
    {
        Assert.Equal(["draft", "pending_approval", "approved", "sent"], QuoteStatus.Open);
        Assert.Equal(["draft", "approved", "sent"], QuoteStatus.Expirable);
        Assert.Equal(["draft", "sent", "accepted", "rejected", "expired"], QuoteStatus.Manual);
    }

    [Theory]
    [InlineData(QuoteStatus.Draft, true)]
    [InlineData(QuoteStatus.PendingApproval, true)]
    [InlineData(QuoteStatus.Sent, true)]
    [InlineData(QuoteStatus.Accepted, false)]
    [InlineData(QuoteStatus.Superseded, false)]
    [InlineData(null, false)]
    public void IsOpen_ChecksTheOpenStatuses(string? status, bool expected) =>
        Assert.Equal(expected, QuoteStatus.IsOpen(status));

    [Theory]
    [InlineData(QuoteStatus.Accepted, true)]
    [InlineData(QuoteStatus.Invoiced, true)]
    [InlineData(QuoteStatus.Sent, false)]
    [InlineData(null, false)]
    public void IsLocked_IsTrueForAcceptedAndInvoicedQuotes(string? status, bool expected) =>
        Assert.Equal(expected, QuoteStatus.IsLocked(status));
}
