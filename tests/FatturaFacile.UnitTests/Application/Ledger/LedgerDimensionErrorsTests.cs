// <copyright file="LedgerDimensionErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerDimensionErrorsTests
{
    [Fact]
    public void CostCenterMissing_IsANotFoundErrorWithItsCode()
    {
        var error = LedgerErrors.CostCenterMissing();

        Assert.Equal(("ledger_cost_center_not_found", "The cost center does not exist."), (error.Code, error.Message));
    }

    [Fact]
    public void ProfitCenterMissing_IsANotFoundErrorWithItsCode()
    {
        var error = LedgerErrors.ProfitCenterMissing();

        Assert.Equal(("ledger_profit_center_not_found", "The profit center does not exist."), (error.Code, error.Message));
    }

    [Fact]
    public void StatementSchemeMissing_IsANotFoundErrorWithItsCode()
    {
        var error = LedgerErrors.StatementSchemeMissing();

        Assert.Equal(("ledger_statement_scheme_not_found", "The statement scheme does not exist."), (error.Code, error.Message));
    }
}
