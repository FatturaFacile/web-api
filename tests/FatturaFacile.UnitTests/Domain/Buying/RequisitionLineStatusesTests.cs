// <copyright file="RequisitionLineStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Domain.Buying;

public sealed class RequisitionLineStatusesTests
{
    [Theory]
    [InlineData(10, 0, RequisitionLineStatuses.Unconverted)]
    [InlineData(10, 4, RequisitionLineStatuses.PartiallyConverted)]
    [InlineData(10, 10, RequisitionLineStatuses.FullyConverted)]
    [InlineData(10, 12, RequisitionLineStatuses.FullyConverted)]
    public void Conversion_FollowsTheConvertedQuantity(int requested, int converted, string expected) =>
        Assert.Equal(expected, RequisitionLineStatuses.Conversion(requested, converted));

    [Fact]
    public void ItemTypes_ListsTheCatalogAndFreeTextTypes() =>
        Assert.Equal([RequisitionLineStatuses.CatalogItem, RequisitionLineStatuses.FreeText], RequisitionLineStatuses.ItemTypes);
}
