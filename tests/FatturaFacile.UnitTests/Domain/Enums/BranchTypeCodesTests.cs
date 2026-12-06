// <copyright file="BranchTypeCodesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;

namespace FatturaFacile.UnitTests.Domain.Enums;

public sealed class BranchTypeCodesTests
{
    [Theory]
    [InlineData(BranchType.Headquarters, BranchTypeCodes.Headquarters)]
    [InlineData(BranchType.RegisteredBranch, BranchTypeCodes.RegisteredBranch)]
    [InlineData(BranchType.RetailStore, BranchTypeCodes.RetailStore)]
    [InlineData(BranchType.WarehouseHub, BranchTypeCodes.WarehouseHub)]
    public void ToCode_And_FromCode_RoundTrip(BranchType type, string code)
    {
        Assert.Equal(code, BranchTypeCodes.ToCode(type));
        Assert.Equal(type, BranchTypeCodes.FromCode(code));
    }

    [Fact]
    public void ToCode_UndefinedType_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BranchTypeCodes.ToCode((BranchType)99));

    [Theory]
    [InlineData("")]
    [InlineData("headquarters_sedelegale")]
    [InlineData("Unknown")]
    public void FromCode_UnknownCode_Throws(string code) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BranchTypeCodes.FromCode(code));
}
