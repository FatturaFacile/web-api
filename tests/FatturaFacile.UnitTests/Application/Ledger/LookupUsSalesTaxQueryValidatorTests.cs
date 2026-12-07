// <copyright file="LookupUsSalesTaxQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LookupUsSalesTaxQueryValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsAStateAloneOrAZipAlone()
    {
        var state = await Validator().ValidateAsync(new LookupUsSalesTaxQuery { State = "CA" });
        var zip = await Validator().ValidateAsync(new LookupUsSalesTaxQuery { Zip = "94105" });
        var longest = await Validator().ValidateAsync(new LookupUsSalesTaxQuery { State = "CA", Zip = new string('z', 10), County = new string('k', 80), City = new string('c', 80) });

        Assert.True(state.IsValid);
        Assert.True(zip.IsValid);
        Assert.True(longest.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheStateOrTheZip()
    {
        var result = await Validator().ValidateAsync(new LookupUsSalesTaxQuery());

        Assert.Equal(["state", "zip"], Names(result));
    }

    [Theory]
    [InlineData("C")]
    [InlineData("CAL")]
    [InlineData("C1")]
    public async Task Validate_RejectsAStateThatIsNotTwoLetters(string state)
    {
        var result = await Validator().ValidateAsync(new LookupUsSalesTaxQuery { State = state, Zip = "94105" });

        Assert.Equal(["state"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsLongTexts()
    {
        var result = await Validator().ValidateAsync(new LookupUsSalesTaxQuery { State = "CA", Zip = new string('z', 11), County = new string('k', 81), City = new string('c', 81) });

        Assert.Equal(["city", "county", "zip"], Names(result));
    }

    private static IEnumerable<string> Names(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

    private static LookupUsSalesTaxQueryValidator Validator() => new();
}
