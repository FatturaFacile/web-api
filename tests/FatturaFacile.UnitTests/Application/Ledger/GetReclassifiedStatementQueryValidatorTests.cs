// <copyright file="GetReclassifiedStatementQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetReclassifiedStatementQueryValidatorTests
{
    private readonly GetReclassifiedStatementQueryValidator _validator = new();

    [Fact]
    public async Task Validate_AcceptsASchemeAndAFiscalYear() =>
        Assert.True((await _validator.ValidateAsync(new GetReclassifiedStatementQuery { SchemeId = Guid.NewGuid(), FiscalYearId = Guid.NewGuid() })).IsValid);

    [Fact]
    public async Task Validate_RequiresTheSchemeAndTheFiscalYear()
    {
        var result = await _validator.ValidateAsync(new GetReclassifiedStatementQuery());

        Assert.Equal(["fiscal_year_id", "scheme_id"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }
}
