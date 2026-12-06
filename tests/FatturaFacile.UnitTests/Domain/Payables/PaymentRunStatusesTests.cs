// <copyright file="PaymentRunStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class PaymentRunStatusesTests
{
    [Theory]
    [InlineData("draft", true)]
    [InlineData("pending_cfo_approval", true)]
    [InlineData("authorized", true)]
    [InlineData("rejected", false)]
    [InlineData("executed", false)]
    [InlineData("cancelled", false)]
    [InlineData(null, false)]
    public void IsActive_ListsTheStatusesThatReserveItems(string? status, bool expected) =>
        Assert.Equal(expected, PaymentRunStatuses.IsActive(status));

    [Theory]
    [InlineData("pending_cfo_approval", "pending_approval")]
    [InlineData("authorized", "approved")]
    [InlineData("draft", "draft")]
    [InlineData("executed", "executed")]
    public void ToClient_RenamesThePendingAndAuthorizedStatuses(string status, string expected) =>
        Assert.Equal(expected, PaymentRunStatuses.ToClient(status));

    [Theory]
    [InlineData("pending_approval", "pending_cfo_approval")]
    [InlineData("approved", "authorized")]
    [InlineData("draft", "draft")]
    [InlineData("cancelled", "cancelled")]
    public void FromClient_UndoesTheRename(string status, string expected) =>
        Assert.Equal(expected, PaymentRunStatuses.FromClient(status));
}
