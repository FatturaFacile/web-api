// <copyright file="SaveCustomsTaricCodeCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.CustomsTaric;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.CustomsTaric;

public sealed class SaveCustomsTaricCodeCommandValidatorTests
{
    private static readonly DateOnly From = new(2026, 1, 1);
    private readonly InMemoryRepository<CustomsTaricCode> _codes = new();

    [Fact]
    public async Task Create_MinimalValidPayload_Passes() =>
        Assert.True((await Validate(Valid())).IsValid);

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(true, "")]
    public async Task Create_CodeIsRequired(bool supplied, string? code)
    {
        var command = Valid() with { Code = supplied ? Set(code) : default };

        Assert.Contains("code", ErrorFields(await Validate(command)));
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("12345a")]
    public async Task Code_MustHaveSixEightOrTenDigits(string code) =>
        Assert.Equal(["code"], ErrorFields(await Validate(Valid() with { Code = Set<string?>(code) })));

    [Fact]
    public async Task Code_MustBeUnique()
    {
        var existing = new CustomsTaricCode("123456");
        _codes.Items.Add(existing);

        Assert.Equal(["code"], ErrorFields(await Validate(Valid())));
        Assert.True((await Validate(new SaveCustomsTaricCodeCommand(existing.Id) { Code = Set<string?>("123456") })).IsValid);
    }

    [Fact]
    public async Task Update_WithoutFields_Passes() =>
        Assert.True((await Validate(new SaveCustomsTaricCodeCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Level_MustBeKnownWhenSupplied()
    {
        Assert.True((await Validate(Valid() with { Level = Set<string?>("CN8") })).IsValid);
        Assert.Equal(["level"], ErrorFields(await Validate(Valid() with { Level = Set<string?>("XX") })));
        Assert.Equal(["level"], ErrorFields(await Validate(Valid() with { Level = Set<string?>(null) })));
    }

    [Fact]
    public async Task Chapter_MustHaveTwoDigitsWhenSupplied()
    {
        Assert.True((await Validate(Valid() with { Chapter = Set<string?>("12") })).IsValid);
        Assert.Equal(["chapter"], ErrorFields(await Validate(Valid() with { Chapter = Set<string?>("1") })));
    }

    [Fact]
    public async Task Description_IsRequiredOnCreateAndNotEmptyWhenSupplied()
    {
        var empty = Set<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>());

        Assert.Equal(["description"], ErrorFields(await Validate(Valid() with { Description = default })));
        Assert.Equal(["description"], ErrorFields(await Validate(Valid() with { Description = empty })));
        Assert.Equal(["description"], ErrorFields(await Validate(Valid() with { Description = Set<IReadOnlyDictionary<string, string?>?>(null) })));
        Assert.Equal(["description"], ErrorFields(await Validate(new SaveCustomsTaricCodeCommand(Guid.NewGuid()) { Description = empty })));
    }

    [Fact]
    public async Task SupplementaryUnit_LengthIsLimited()
    {
        Assert.True((await Validate(Valid() with { SupplementaryUnit = Set<string?>(new string('u', 255)) })).IsValid);
        Assert.Equal(["supplementary_unit"], ErrorFields(await Validate(Valid() with { SupplementaryUnit = Set<string?>(new string('u', 256)) })));
    }

    [Fact]
    public async Task IsActive_CannotBeNullWhenSupplied()
    {
        Assert.True((await Validate(Valid() with { IsActive = Set<bool?>(true) })).IsValid);
        Assert.Equal(["is_active"], ErrorFields(await Validate(Valid() with { IsActive = Set<bool?>(null) })));
    }

    [Fact]
    public async Task ValidTo_NeedsAValidFromNotAfterIt()
    {
        Assert.True((await Validate(Valid() with { ValidFrom = Set<DateOnly?>(From), ValidTo = Set<DateOnly?>(From) })).IsValid);
        Assert.Equal(["valid_to"], ErrorFields(await Validate(Valid() with { ValidFrom = Set<DateOnly?>(From), ValidTo = Set<DateOnly?>(From.AddDays(-1)) })));
        Assert.Equal(["valid_to"], ErrorFields(await Validate(Valid() with { ValidTo = Set<DateOnly?>(From) })));
        Assert.True((await Validate(Valid() with { ValidFrom = Set<DateOnly?>(From), ValidTo = Set<DateOnly?>(null) })).IsValid);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1000, true)]
    [InlineData(-1, false)]
    [InlineData(1001, false)]
    public async Task DutyRatePercent_MustBeInRange(double percent, bool valid)
    {
        var result = await Validate(Valid() with { DutyRatePercent = Set<decimal?>(Math.Round((decimal)percent, 8, MidpointRounding.ToEven)) });

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public async Task DutySpecificAmount_NeedsAnAmountNotNegativeAndACurrency()
    {
        var amount = Valid() with { DutySpecificAmount = Set<decimal?>(5m) };

        Assert.Equal(["duty_specific_currency"], ErrorFields(await Validate(amount)));
        Assert.True((await Validate(amount with { DutySpecificCurrency = Set<string?>("EUR") })).IsValid);
        Assert.Equal(
            ["duty_specific_amount"],
            ErrorFields(await Validate(amount with { DutySpecificAmount = Set<decimal?>(-1m), DutySpecificCurrency = Set<string?>("EUR") })));
    }

    [Fact]
    public async Task DutySpecificCurrency_MustHaveThreeCharacters()
    {
        Assert.Equal(["duty_specific_currency"], ErrorFields(await Validate(Valid() with { DutySpecificCurrency = Set<string?>("EU") })));
        Assert.True((await Validate(Valid() with { DutySpecificCurrency = Set<string?>("EUR") })).IsValid);
    }

    [Fact]
    public async Task DutySpecificUnit_LengthIsLimited()
    {
        Assert.True((await Validate(Valid() with { DutySpecificUnit = Set<string?>(new string('u', 20)) })).IsValid);
        Assert.Equal(["duty_specific_unit"], ErrorFields(await Validate(Valid() with { DutySpecificUnit = Set<string?>(new string('u', 21)) })));
    }

    [Fact]
    public async Task Measures_ValidRowsPass() =>
        Assert.True((await Validate(Valid() with { Measures = Measures(new TaricMeasureInput("DUTY", "CH", 5m, null, null, "REG"), new TaricMeasureInput("QUOTA", null, null, null, null, null)) })).IsValid);

    [Fact]
    public async Task Measures_ReportEveryInvalidFieldWithItsIndex()
    {
        var bad = new TaricMeasureInput(
            Type: " ",
            GeographicalArea: new string('a', 21),
            RatePercent: 1001m,
            ValidFrom: null,
            ValidTo: null,
            LegalBase: new string('l', 121));
        var longType = new TaricMeasureInput(new string('t', 61), null, -1m, null, null, null);

        var result = await Validate(Valid() with { Measures = Measures(bad, longType) });

        Assert.Equal(
            ["measures.0.geographical_area", "measures.0.legal_base", "measures.0.rate_percent", "measures.0.type", "measures.1.rate_percent", "measures.1.type"],
            ErrorFields(result));
    }

    [Fact]
    public async Task Measures_NullType_IsRequired()
    {
        var result = await Validate(Valid() with { Measures = Measures(new TaricMeasureInput(null, null, null, null, null, null)) });

        Assert.Equal(["measures.0.type"], ErrorFields(result));
    }

    private static SaveCustomsTaricCodeCommand Valid() => new()
    {
        Code = Set<string?>("123456"),
        Description = Set<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?> { ["en"] = "Horses" }),
    };

    private static Optional<IReadOnlyList<TaricMeasureInput>?> Measures(params TaricMeasureInput[] rows) =>
        new(rows);

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] ErrorFields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<FluentValidation.Results.ValidationResult> Validate(SaveCustomsTaricCodeCommand command) =>
        new SaveCustomsTaricCodeCommandValidator(_codes).ValidateAsync(command);
}
