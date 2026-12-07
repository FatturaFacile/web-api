// <copyright file="SiiTypesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SiiTypesTests
{
    [Fact]
    public void All_ListsTheIssuedAndTheReceivedBook() =>
        Assert.Equal(["issued", "received"], SiiTypes.All);

    [Theory]
    [InlineData(SiiTypes.Issued, VatRegisterTypes.Sales)]
    [InlineData(SiiTypes.Received, VatRegisterTypes.Purchases)]
    public void RegisterOf_PointsAtTheMatchingVatRegister(string type, string register) =>
        Assert.Equal(register, SiiTypes.RegisterOf(type));
}
