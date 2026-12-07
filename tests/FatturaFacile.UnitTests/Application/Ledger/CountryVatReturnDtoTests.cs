// <copyright file="CountryVatReturnDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CountryVatReturnDtoTests
{
    [Fact]
    public void Return_KeepsItsValues()
    {
        var vatReturn = new CountryVatReturnDto("DE", "ustva", "2026-03-01", "2026-03-31", "EUR", [], 10m, 4m, 1m, 5m, 0m, ["note"]);

        Assert.Equal(("DE", "ustva", "2026-03-01", "2026-03-31", "EUR"), (vatReturn.Country, vatReturn.Form, vatReturn.From, vatReturn.To, vatReturn.Currency));
        Assert.Equal((10m, 4m, 1m, 5m, 0m), (vatReturn.OutputVat, vatReturn.InputVat, vatReturn.CreditBroughtForward, vatReturn.Payable, vatReturn.Credit));
        Assert.Equal("note", Assert.Single(vatReturn.Warnings));
    }
}
