// <copyright file="PurchaseOrderStatusTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PurchaseOrderStatusTests
{
    [Theory]
    [InlineData("draft", "sent", true)]
    [InlineData("draft", "received", false)]
    [InlineData("pending_approval", "rejected", true)]
    [InlineData("rejected", "draft", true)]
    [InlineData("approved", "confirmed", true)]
    [InlineData("sent", "partially_received", true)]
    [InlineData("confirmed", "received", true)]
    [InlineData("partially_received", "received", true)]
    [InlineData("received", "closed", true)]
    [InlineData("closed", "approved", true)]
    [InlineData("cancelled", "draft", false)]
    [InlineData("received", "draft", false)]
    public void Machine_FollowsTheLaravelTransitions(string from, string to, bool expected) =>
        Assert.Equal(expected, PurchaseOrderStatus.Machine.Allows(from, to));

    [Fact]
    public void Machine_KnowsEveryStatus() =>
        Assert.Equal(10, PurchaseOrderStatus.Machine.Statuses.Count);

    [Theory]
    [InlineData("draft", true)]
    [InlineData("sent", true)]
    [InlineData("approved", false)]
    [InlineData(null, false)]
    public void IsEditable_AcceptsDraftAndSent(string? status, bool expected) =>
        Assert.Equal(expected, PurchaseOrderStatus.IsEditable(status));

    [Theory]
    [InlineData("draft", true)]
    [InlineData("approved", true)]
    [InlineData("sent", false)]
    [InlineData(null, false)]
    public void IsConfirmable_AcceptsDraftAndApproved(string? status, bool expected) =>
        Assert.Equal(expected, PurchaseOrderStatus.IsConfirmable(status));

    [Theory]
    [InlineData("approved", true)]
    [InlineData("sent", true)]
    [InlineData("confirmed", true)]
    [InlineData("partially_received", true)]
    [InlineData("draft", false)]
    [InlineData(null, false)]
    public void IsReceivable_AcceptsTheOpenStatuses(string? status, bool expected) =>
        Assert.Equal(expected, PurchaseOrderStatus.IsReceivable(status));
}
