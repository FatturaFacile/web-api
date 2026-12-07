// <copyright file="GetAccrualSummaryQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetAccrualSummaryQueryValidatorTests
{
    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task Validate_UsesTheSharedFilterRules()
    {
        var validator = new GetAccrualSummaryQueryValidator(_harness.Ledger.FiscalYears, _harness.Ledger.Accounts);

        Assert.True((await validator.ValidateAsync(new GetAccrualSummaryQuery { Year = 2026 })).IsValid);
        Assert.Equal("year", Assert.Single((await validator.ValidateAsync(new GetAccrualSummaryQuery { Year = 3000 })).Errors).PropertyName);
    }
}
