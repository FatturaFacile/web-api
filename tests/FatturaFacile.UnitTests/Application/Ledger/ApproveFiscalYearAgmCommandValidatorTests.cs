// <copyright file="ApproveFiscalYearAgmCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ApproveFiscalYearAgmCommandValidatorTests
{
    private static readonly ApproveFiscalYearAgmCommandValidator Validator = new();

    [Fact]
    public async Task Validate_AcceptsNoReferenceAndAReferenceOf190Characters()
    {
        var none = await Validator.ValidateAsync(new ApproveFiscalYearAgmCommand(Guid.NewGuid()));
        var longest = await Validator.ValidateAsync(new ApproveFiscalYearAgmCommand(Guid.NewGuid()) { ResolutionReference = new Optional<string?>(new string('r', 190)) });

        Assert.True(none.IsValid);
        Assert.True(longest.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsATooLongReference()
    {
        var result = await Validator.ValidateAsync(new ApproveFiscalYearAgmCommand(Guid.NewGuid()) { ResolutionReference = new Optional<string?>(new string('r', 191)) });

        var error = Assert.Single(result.Errors);
        Assert.Equal(("resolution_reference", "The resolution reference field must not be greater than 190 characters."), (error.PropertyName, error.ErrorMessage));
    }
}
