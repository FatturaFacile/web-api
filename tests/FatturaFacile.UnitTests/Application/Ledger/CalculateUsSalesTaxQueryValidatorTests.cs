// <copyright file="CalculateUsSalesTaxQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CalculateUsSalesTaxQueryValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsTheRequiredFieldsAndTheLongestTexts()
    {
        var result = await Validator().ValidateAsync(new CalculateUsSalesTaxQuery
        {
            State = "CA",
            TaxableAmount = 0m,
            ShippingAmount = 0m,
            County = new string('k', 80),
            City = new string('c', 80),
            Zip = new string('z', 10),
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheStateAndTheAmount()
    {
        var result = await Validator().ValidateAsync(new CalculateUsSalesTaxQuery());

        Assert.Equal(["state", "taxable_amount"], Names(result));
    }

    [Theory]
    [InlineData("C")]
    [InlineData("CAL")]
    [InlineData("C1")]
    public async Task Validate_RejectsAStateThatIsNotTwoLetters(string state)
    {
        var result = await Validator().ValidateAsync(Valid() with { State = state });

        Assert.Equal(["state"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsNegativeAmountsAndLongTexts()
    {
        var result = await Validator().ValidateAsync(Valid() with
        {
            TaxableAmount = -1m,
            ShippingAmount = -1m,
            County = new string('k', 81),
            City = new string('c', 81),
            Zip = new string('z', 11),
        });

        Assert.Equal(["city", "county", "shipping_amount", "taxable_amount", "zip"], Names(result));
    }

    private static CalculateUsSalesTaxQuery Valid() => new() { State = "CA", TaxableAmount = 10m };

    private static IEnumerable<string> Names(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

    private static CalculateUsSalesTaxQueryValidator Validator() => new();
}
