// <copyright file="TaxSettlementErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class TaxSettlementErrorsTests
{
    [Fact]
    public void Missing_IsANotFoundWithItsCode() =>
        Assert.Equal(TaxSettlementErrors.SettlementNotFound, TaxSettlementErrors.Missing().Code);

    [Fact]
    public void UnknownRegister_NamesTheType()
    {
        var error = TaxSettlementErrors.UnknownRegister("cash");

        Assert.Equal((TaxSettlementErrors.RegisterTypeNotFound, "cash"), (error.Code, error.Parameters["type"]));
    }

    [Fact]
    public void UnknownCodePack_NamesTheCountry()
    {
        var error = TaxSettlementErrors.UnknownCodePack("XX");

        Assert.Equal((TaxSettlementErrors.CodePackNotFound, "XX"), (error.Code, error.Parameters["country"]));
    }

    [Fact]
    public void NotCalculatedYet_IsAConflictWithTheStatus()
    {
        var error = TaxSettlementErrors.NotCalculatedYet("paid");

        Assert.Equal((TaxSettlementErrors.NotCalculated, "paid"), (error.Code, error.Parameters["status"]));
    }

    [Fact]
    public void NotPostedYet_IsAConflictWithTheStatus()
    {
        var error = TaxSettlementErrors.NotPostedYet("calculated");

        Assert.Equal((TaxSettlementErrors.NotPosted, "calculated"), (error.Code, error.Parameters["status"]));
    }

    [Fact]
    public void Refuse_IsAValidationErrorOnTheField()
    {
        var error = TaxSettlementErrors.Refuse("period", "Bad.");

        Assert.Equal("Bad.", Assert.Single(error.Errors["period"]));
    }
}
