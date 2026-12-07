// <copyright file="GetBalanceSheetReportQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetBalanceSheetReportQueryValidatorTests
{
    private readonly GetBalanceSheetReportQueryValidator _validator = new();

    [Fact]
    public void Validate_AcceptsADateWithAnOptionalCurrency()
    {
        Assert.True(_validator.Validate(new GetBalanceSheetReportQuery { AsOf = new DateOnly(2026, 12, 31) }).IsValid);
        Assert.True(_validator.Validate(new GetBalanceSheetReportQuery { AsOf = new DateOnly(2026, 12, 31), PresentationCurrency = "CHF" }).IsValid);
    }

    [Fact]
    public void Validate_RequiresTheDate()
    {
        var error = Assert.Single(_validator.Validate(new GetBalanceSheetReportQuery()).Errors);

        Assert.Equal(("as_of", "The as of field is required."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public void Validate_TheCurrencyHasThreeLetters()
    {
        var error = Assert.Single(_validator.Validate(new GetBalanceSheetReportQuery { AsOf = new DateOnly(2026, 12, 31), PresentationCurrency = "EU" }).Errors);

        Assert.Equal(("presentation_currency", "The presentation currency field must be 3 characters."), (error.PropertyName, error.ErrorMessage));
    }
}
