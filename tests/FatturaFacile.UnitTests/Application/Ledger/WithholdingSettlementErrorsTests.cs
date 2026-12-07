// <copyright file="WithholdingSettlementErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class WithholdingSettlementErrorsTests
{
    [Fact]
    public void Missing_IsANotFoundWithItsCode() =>
        Assert.Equal(WithholdingSettlementErrors.SettlementNotFound, WithholdingSettlementErrors.Missing().Code);

    [Fact]
    public void NotCalculatedYet_IsAConflictWithTheStatus()
    {
        var error = WithholdingSettlementErrors.NotCalculatedYet("paid");

        Assert.Equal((WithholdingSettlementErrors.NotCalculated, "paid"), (error.Code, error.Parameters["status"]));
    }

    [Fact]
    public void Refuse_IsAValidationErrorOnTheField()
    {
        var error = WithholdingSettlementErrors.Refuse("month", "Bad.");

        Assert.Equal("Bad.", Assert.Single(error.Errors["month"]));
    }
}
