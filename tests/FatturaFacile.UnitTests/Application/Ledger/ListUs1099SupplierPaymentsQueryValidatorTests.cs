// <copyright file="ListUs1099SupplierPaymentsQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListUs1099SupplierPaymentsQueryValidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData(2000)]
    [InlineData(2100)]
    public void Validate_AcceptsAMissingYearOrOneInRange(int? year) =>
        Assert.True(new ListUs1099SupplierPaymentsQueryValidator().Validate(new ListUs1099SupplierPaymentsQuery(year)).IsValid);

    [Theory]
    [InlineData(1999)]
    [InlineData(2101)]
    public void Validate_RejectsAYearOutOfRange(int year)
    {
        var result = new ListUs1099SupplierPaymentsQueryValidator().Validate(new ListUs1099SupplierPaymentsQuery(year));

        Assert.Equal("year", Assert.Single(result.Errors).PropertyName);
    }
}
