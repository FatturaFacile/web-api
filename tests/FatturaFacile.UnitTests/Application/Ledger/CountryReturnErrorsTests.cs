// <copyright file="CountryReturnErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CountryReturnErrorsTests
{
    [Fact]
    public void UnknownSiiType_CarriesTheCodeAndTheType()
    {
        var error = CountryReturnErrors.UnknownSiiType("cash");

        Assert.Equal(CountryReturnErrors.SiiTypeNotFound, error.Code);
        Assert.Equal("The SII book [cash] does not exist.", error.Message);
        Assert.Equal("cash", error.Parameters["type"]);
    }
}
