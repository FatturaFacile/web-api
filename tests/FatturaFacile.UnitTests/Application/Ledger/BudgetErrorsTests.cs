// <copyright file="BudgetErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Budgets;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class BudgetErrorsTests
{
    [Fact]
    public void Missing_IsA404WithItsCode()
    {
        var error = BudgetErrors.Missing();

        Assert.Equal((BudgetErrors.BudgetNotFound, "The budget does not exist."), (error.Code, error.Message));
    }

    [Fact]
    public void Locked_IsAValidationErrorOnTheLines() =>
        Assert.Equal(BudgetErrors.LockedMessage, BudgetErrors.Locked().Errors["lines"][0]);
}
