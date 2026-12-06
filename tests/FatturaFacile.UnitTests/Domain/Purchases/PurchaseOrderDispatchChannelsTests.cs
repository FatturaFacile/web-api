// <copyright file="PurchaseOrderDispatchChannelsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PurchaseOrderDispatchChannelsTests
{
    [Theory]
    [InlineData("pdf")]
    [InlineData("email")]
    [InlineData("edi")]
    [InlineData("peppol")]
    public void IsValid_AcceptsTheKnownChannels(string channel) => Assert.True(PurchaseOrderDispatchChannels.IsValid(channel));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("fax")]
    [InlineData("PDF")]
    public void IsValid_RefusesAnythingElse(string? channel) => Assert.False(PurchaseOrderDispatchChannels.IsValid(channel));

    [Theory]
    [InlineData(null, "email")]
    [InlineData("pdf", "email")]
    [InlineData("fax", "email")]
    [InlineData("email", "email")]
    [InlineData("edi", "edi")]
    [InlineData("peppol", "peppol")]
    public void ForReminder_UsesTheDispatchChannelExceptAPdf(string? dispatchChannel, string expected) =>
        Assert.Equal(expected, PurchaseOrderDispatchChannels.ForReminder(dispatchChannel));

    [Fact]
    public void All_ListsTheFourChannels() => Assert.Equal(["pdf", "email", "edi", "peppol"], PurchaseOrderDispatchChannels.All);
}
