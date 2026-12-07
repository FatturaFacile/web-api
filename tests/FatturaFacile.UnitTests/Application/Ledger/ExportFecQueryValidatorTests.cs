// <copyright file="ExportFecQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Fec;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportFecQueryValidatorTests
{
    private readonly ExportFecQueryValidator _validator = new();

    [Fact]
    public async Task Validate_AcceptsAFiscalYear() =>
        Assert.True((await _validator.ValidateAsync(new ExportFecQuery { FiscalYearId = Guid.NewGuid() })).IsValid);

    [Fact]
    public async Task Validate_RequiresTheFiscalYear()
    {
        var result = await _validator.ValidateAsync(new ExportFecQuery());

        Assert.Equal("fiscal_year_id", Assert.Single(result.Errors).PropertyName);
    }
}
