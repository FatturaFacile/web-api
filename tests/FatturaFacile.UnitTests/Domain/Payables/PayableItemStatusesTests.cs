// <copyright file="PayableItemStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class PayableItemStatusesTests
{
    [Theory]
    [InlineData("disputed", true)]
    [InlineData("blocked", true)]
    [InlineData("open", false)]
    [InlineData("paid", false)]
    [InlineData(null, false)]
    public void IsHold_RecognisesTheHoldStatuses(string? status, bool expected) =>
        Assert.Equal(expected, PayableItemStatuses.IsHold(status));

    [Theory]
    [InlineData("in_proposal", true)]
    [InlineData("authorized", true)]
    [InlineData("open", false)]
    [InlineData("blocked", false)]
    [InlineData(null, false)]
    public void IsReserved_RecognisesTheStatusesOfARun(string? status, bool expected) =>
        Assert.Equal(expected, PayableItemStatuses.IsReserved(status));

    [Theory]
    [InlineData("in_proposal", "in_batch")]
    [InlineData("open", "open")]
    [InlineData("authorized", "authorized")]
    public void ToClient_RenamesTheProposalOnly(string status, string expected) =>
        Assert.Equal(expected, PayableItemStatuses.ToClient(status));

    [Theory]
    [InlineData("in_batch", "in_proposal")]
    [InlineData("open", "open")]
    [InlineData("paid", "paid")]
    public void FromClient_UndoesTheRename(string status, string expected) =>
        Assert.Equal(expected, PayableItemStatuses.FromClient(status));
}
