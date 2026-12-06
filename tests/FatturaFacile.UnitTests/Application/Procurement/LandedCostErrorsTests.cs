// <copyright file="LandedCostErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.LandedCosts;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class LandedCostErrorsTests
{
    [Fact]
    public void Missing_IsANotFoundErrorWithItsCode()
    {
        var error = LandedCostErrors.Missing();

        Assert.Equal(LandedCostErrors.NotFound, error.Code);
    }

    [Fact]
    public void ReceiptMissing_IsANotFoundErrorWithItsCode()
    {
        var error = LandedCostErrors.ReceiptMissing();

        Assert.Equal(LandedCostErrors.ReceiptNotFound, error.Code);
    }
}
