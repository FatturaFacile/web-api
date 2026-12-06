// <copyright file="DeliveryNoteStatusTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class DeliveryNoteStatusTests
{
    [Theory]
    [InlineData("draft", "issued", true)]
    [InlineData("draft", "invoiced", true)]
    [InlineData("draft", "draft", true)]
    [InlineData("issued", "invoiced", true)]
    [InlineData("issued", "draft", false)]
    [InlineData("invoiced", "issued", false)]
    [InlineData("invoiced", "draft", false)]
    public void Machine_AllowsTheLifecycleMoves(string from, string to, bool allowed) =>
        Assert.Equal(allowed, DeliveryNoteStatus.Machine.Allows(from, to));

    [Fact]
    public void Machine_TreatsInvoicedAsFinal()
    {
        Assert.True(DeliveryNoteStatus.Machine.IsFinal(DeliveryNoteStatus.Invoiced));
        Assert.False(DeliveryNoteStatus.Machine.IsFinal(DeliveryNoteStatus.Draft));
        Assert.Equal(3, DeliveryNoteStatus.Machine.Statuses.Count);
    }
}
