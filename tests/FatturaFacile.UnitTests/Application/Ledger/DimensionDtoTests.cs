// <copyright file="DimensionDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Dimensions;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DimensionDtoTests
{
    [Fact]
    public void From_NullDimension_Throws() =>
        Assert.Throws<ArgumentNullException>(() => DimensionDto.From(null!));

    [Fact]
    public void From_CopiesTheFieldsOfACostCenter()
    {
        var center = new CostCenter("CC-1", "Marketing");

        var dto = DimensionDto.From(center);

        Assert.Equal(new DimensionDto(center.Id, "CC-1", "Marketing", IsActive: true), dto);
    }

    [Fact]
    public void From_CopiesTheFieldsOfAnInactiveProfitCenter()
    {
        var center = new ProfitCenter("PC-1", "Retail");
        center.Apply(code: null, name: null, isActive: false);

        var dto = DimensionDto.From(center);

        Assert.Equal(new DimensionDto(center.Id, "PC-1", "Retail", IsActive: false), dto);
    }
}
