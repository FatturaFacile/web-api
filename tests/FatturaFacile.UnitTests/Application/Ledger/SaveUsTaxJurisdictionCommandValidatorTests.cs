// <copyright file="SaveUsTaxJurisdictionCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Messaging;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUsTaxJurisdictionCommandValidatorTests
{
    private readonly UsTaxHarness _harness = new();

    [Fact]
    public async Task Validate_AcceptsACompleteCreation()
    {
        var result = await Validator().ValidateAsync(Valid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheFieldsOfACreation()
    {
        var result = await Validator().ValidateAsync(new SaveUsTaxJurisdictionCommand());

        Assert.Equal(["code", "level", "name", "state"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsTooLongTexts()
    {
        var command = Valid() with
        {
            Code = Some<string?>(new string('c', 41)),
            Name = Some<string?>(new string('n', 161)),
            County = Some<string?>(new string('k', 81)),
            City = Some<string?>(new string('t', 81)),
            ZipPrefix = Some<string?>(new string('z', 11)),
        };

        var result = await Validator().ValidateAsync(command);

        Assert.Equal(["city", "code", "county", "name", "zip_prefix"], Names(result));
    }

    [Fact]
    public async Task Validate_AcceptsTheLongestTexts()
    {
        var command = Valid() with
        {
            Code = Some<string?>(new string('c', 40)),
            Name = Some<string?>(new string('n', 160)),
            County = Some<string?>(new string('k', 80)),
        };

        var result = await Validator().ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsADuplicateCodeButNotTheOwnCode()
    {
        var existing = _harness.AddJurisdiction("US-TX", "TX");
        var other = _harness.AddJurisdiction("US-CA", "CA");

        var created = await Validator().ValidateAsync(Valid() with { Code = Some<string?>("US-TX") });
        var own = await Validator().ValidateAsync(new SaveUsTaxJurisdictionCommand(existing.Id) { Code = Some<string?>("US-TX") });
        var taken = await Validator().ValidateAsync(new SaveUsTaxJurisdictionCommand(other.Id) { Code = Some<string?>("US-TX") });

        Assert.Equal(["code"], Names(created));
        Assert.Equal("The code has already been taken.", created.Errors.Single().ErrorMessage);
        Assert.True(own.IsValid);
        Assert.Equal(["code"], Names(taken));
    }

    [Theory]
    [InlineData("C")]
    [InlineData("CAL")]
    [InlineData("C1")]
    public async Task Validate_RejectsAStateThatIsNotTwoLetters(string state)
    {
        var result = await Validator().ValidateAsync(Valid() with { State = Some<string?>(state) });

        Assert.Equal(["state"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsAnUnknownLevel()
    {
        var result = await Validator().ValidateAsync(Valid() with { Level = Some<string?>("planet") });

        Assert.Equal(["level"], Names(result));
        Assert.Equal("The selected level is invalid.", result.Errors.Single().ErrorMessage);
    }

    [Theory]
    [InlineData("county", "county")]
    [InlineData("city", "city")]
    [InlineData("special", "zip_prefix")]
    public async Task Validate_RequiresTheFieldTheLevelNeedsOnCreation(string level, string field)
    {
        var result = await Validator().ValidateAsync(Valid() with { Level = Some<string?>(level) });

        Assert.Equal([field], Names(result));
    }

    [Fact]
    public async Task Validate_AcceptsAnUpdateWithoutFields()
    {
        var result = await Validator().ValidateAsync(new SaveUsTaxJurisdictionCommand(Guid.NewGuid()));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateRejectsNullRequiredFields()
    {
        var result = await Validator().ValidateAsync(new SaveUsTaxJurisdictionCommand(Guid.NewGuid()) { Code = Some<string?>(null), Name = Some<string?>(" "), IsActive = Some<bool?>(null) });

        Assert.Equal(["code", "is_active", "name"], Names(result));
    }

    [Fact]
    public async Task Validate_UpdateIgnoresTheStateAndTheLevelAndAcceptsTheActiveFlag()
    {
        var result = await Validator().ValidateAsync(new SaveUsTaxJurisdictionCommand(Guid.NewGuid()) { State = Some<string?>("x"), Level = Some<string?>("y"), IsActive = Some<bool?>(true) });

        Assert.True(result.IsValid);
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveUsTaxJurisdictionCommand Valid() => new()
    {
        Code = Some<string?>("US-NV"),
        Name = Some<string?>("Nevada"),
        State = Some<string?>("NV"),
        Level = Some<string?>("state"),
    };

    private static IEnumerable<string> Names(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

    private SaveUsTaxJurisdictionCommandValidator Validator() => new(_harness.Jurisdictions);
}
