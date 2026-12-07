// <copyright file="PreloadUsSalesTaxCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PreloadUsSalesTaxCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsNoStatesAndKnownStates()
    {
        var none = await Validator().ValidateAsync(new PreloadUsSalesTaxCommand());
        var known = await Validator().ValidateAsync(new PreloadUsSalesTaxCommand { States = ["CA", "TX"] });
        var empty = await Validator().ValidateAsync(new PreloadUsSalesTaxCommand { States = [] });

        Assert.True(none.IsValid);
        Assert.True(known.IsValid);
        Assert.True(empty.IsValid);
    }

    [Theory]
    [InlineData("XX")]
    [InlineData("ca")]
    [InlineData("CAL")]
    public async Task Validate_RejectsAStateThatIsNotInTheCatalog(string state)
    {
        var result = await Validator().ValidateAsync(new PreloadUsSalesTaxCommand { States = ["CA", state] });

        Assert.Equal("states", Assert.Single(result.Errors).PropertyName);
    }

    private static PreloadUsSalesTaxCommandValidator Validator() => new();
}
