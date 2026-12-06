// <copyright file="PurchaseOrderTypesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PurchaseOrderTypesTests
{
    [Fact]
    public void All_ListsTheThreeTypesInOrder() => Assert.Equal(["standard", "blanket_release", "subcontract"], PurchaseOrderTypes.All);

    [Theory]
    [InlineData("standard")]
    [InlineData("blanket_release")]
    [InlineData("subcontract")]
    public void IsValid_AcceptsEveryKnownType(string value) => Assert.True(PurchaseOrderTypes.IsValid(value));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("unknown")]
    [InlineData("Standard")]
    public void IsValid_RejectsNullAndUnknownValues(string? value) => Assert.False(PurchaseOrderTypes.IsValid(value));
}
