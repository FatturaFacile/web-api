// <copyright file="CountryVatReturnBoxDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CountryVatReturnBoxDtoTests
{
    [Fact]
    public void Box_KeepsItsValues()
    {
        var box = new CountryVatReturnBoxDto("81", "Taxable", 19m, 100m, 19m);

        Assert.Equal(("81", "Taxable", 19m, 100m, 19m), (box.Code, box.Description, box.Rate, box.Base, box.Amount));
    }
}
