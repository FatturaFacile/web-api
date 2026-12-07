// <copyright file="GetVatAnnualReconciliationQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetVatAnnualReconciliationQueryValidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData(2000)]
    [InlineData(2100)]
    public async Task Validate_AcceptsNoYearOrACalendarYear(int? year)
    {
        var result = await new GetVatAnnualReconciliationQueryValidator().ValidateAsync(new GetVatAnnualReconciliationQuery(year));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2101)]
    public async Task Validate_RefusesAYearOutsideTheRange(int year)
    {
        var result = await new GetVatAnnualReconciliationQueryValidator().ValidateAsync(new GetVatAnnualReconciliationQuery(year));

        Assert.Equal(["year"], result.Errors.Select(e => e.PropertyName));
    }
}
