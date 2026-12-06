// <copyright file="PriceListChannelsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class PriceListChannelsTests
{
    [Fact]
    public void All_ListsEveryChannel() =>
        Assert.Equal(["DEFAULT", "B2B", "RETAIL", "ECOMMERCE"], PriceListChannels.All);

    [Theory]
    [InlineData("DEFAULT", true)]
    [InlineData("B2B", true)]
    [InlineData("RETAIL", true)]
    [InlineData("ECOMMERCE", true)]
    [InlineData("retail", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_ChecksTheSupportedChannels(string? channel, bool expected) =>
        Assert.Equal(expected, PriceListChannels.IsValid(channel));
}
