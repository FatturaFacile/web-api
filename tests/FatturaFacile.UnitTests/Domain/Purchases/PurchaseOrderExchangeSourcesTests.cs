// <copyright file="PurchaseOrderExchangeSourcesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PurchaseOrderExchangeSourcesTests
{
    [Fact]
    public void All_ListsTheFourSourcesInOrder() => Assert.Equal(["manual", "ecb", "snb", "bank"], PurchaseOrderExchangeSources.All);

    [Theory]
    [InlineData("manual")]
    [InlineData("ecb")]
    [InlineData("snb")]
    [InlineData("bank")]
    public void IsValid_AcceptsEveryKnownSource(string value) => Assert.True(PurchaseOrderExchangeSources.IsValid(value));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("reuters")]
    [InlineData("ECB")]
    public void IsValid_RejectsNullAndUnknownValues(string? value) => Assert.False(PurchaseOrderExchangeSources.IsValid(value));
}
