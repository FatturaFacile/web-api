// <copyright file="GetComparativeStatementsQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetComparativeStatementsQueryValidatorTests
{
    private readonly GetComparativeStatementsQueryValidator _validator = new();

    [Fact]
    public async Task Validate_AcceptsAFiscalYear() =>
        Assert.True((await _validator.ValidateAsync(new GetComparativeStatementsQuery { FiscalYearId = Guid.NewGuid() })).IsValid);

    [Fact]
    public async Task Validate_RequiresTheFiscalYear()
    {
        var result = await _validator.ValidateAsync(new GetComparativeStatementsQuery());

        Assert.Equal("fiscal_year_id", Assert.Single(result.Errors).PropertyName);
    }
}
