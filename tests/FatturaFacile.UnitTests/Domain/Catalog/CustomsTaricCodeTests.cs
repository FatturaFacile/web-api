// <copyright file="CustomsTaricCodeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.Catalog;

public sealed class CustomsTaricCodeTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    [Theory]
    [InlineData("123456", "HS6", "12")]
    [InlineData(" 12345678 ", "CN8", "12")]
    [InlineData("9876543210", "TARIC10", "98")]
    public void Constructor_DerivesTheLevelAndTheChapter(string code, string level, string chapter)
    {
        var taric = new CustomsTaricCode(code);

        Assert.Equal(code.Trim(), taric.Code);
        Assert.Equal(level, taric.Level);
        Assert.Equal(chapter, taric.Chapter);
        Assert.True(taric.IsActive);
        Assert.Null(taric.TenantId);
        Assert.Empty(taric.Description);
        Assert.Empty(taric.Measures);
        Assert.Null(taric.Source);
        Assert.Null(taric.ImportedAt);
    }

    [Fact]
    public void Constructor_MalformedCode_Throws() =>
        Assert.Throws<ArgumentException>(() => new CustomsTaricCode("1234"));

    [Fact]
    public void Constructor_NullCode_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new CustomsTaricCode(null!));

    [Fact]
    public void Recode_DerivesTheLevelAndTheChapterAgain()
    {
        var taric = new CustomsTaricCode("123456");

        taric.Recode("8765432101");

        Assert.Equal("8765432101", taric.Code);
        Assert.Equal("TARIC10", taric.Level);
        Assert.Equal("87", taric.Chapter);
        Assert.Throws<ArgumentException>(() => taric.Recode("bad"));
    }

    [Fact]
    public void SetLevel_And_SetChapter_OverrideTheDerivedValues()
    {
        var taric = new CustomsTaricCode("123456");

        taric.SetLevel(TaricCodeLevels.Cn8);
        taric.SetChapter("99");

        Assert.Equal("CN8", taric.Level);
        Assert.Equal("99", taric.Chapter);
    }

    [Fact]
    public void SetLevel_Unknown_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new CustomsTaricCode("123456").SetLevel("HS4"));

    [Fact]
    public void SetChapter_Malformed_Throws() =>
        Assert.Throws<ArgumentException>(() => new CustomsTaricCode("123456").SetChapter("9"));

    [Fact]
    public void Describe_RoundTripsTheLocalizedTextsAndDropsNulls()
    {
        var taric = new CustomsTaricCode("123456");

        taric.Describe(new Dictionary<string, string?> { ["en"] = "Live \"horses\" è", ["it"] = "Cavalli", ["de"] = null });

        var description = taric.Description;
        Assert.Equal(2, description.Count);
        Assert.Equal("Live \"horses\" è", description["en"]);
        Assert.Equal("Cavalli", description["it"]);
        Assert.False(description.ContainsKey("de"));
    }

    [Fact]
    public void Describe_NullDictionary_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new CustomsTaricCode("123456").Describe(null!));

    [Fact]
    public void SetSupplementaryUnit_TrimsAndClears()
    {
        var taric = new CustomsTaricCode("123456");

        taric.SetSupplementaryUnit(" kg ");
        Assert.Equal("kg", taric.SupplementaryUnit);

        taric.SetSupplementaryUnit(null);
        Assert.Null(taric.SupplementaryUnit);
        Assert.Throws<ArgumentOutOfRangeException>(() => taric.SetSupplementaryUnit(new string('u', CustomsTaricCode.SupplementaryUnitMaxLength + 1)));
    }

    [Fact]
    public void SetDutyRateNotes_TrimsAndClears()
    {
        var taric = new CustomsTaricCode("123456");

        taric.SetDutyRateNotes(" notes ");
        Assert.Equal("notes", taric.DutyRateNotes);

        taric.SetDutyRateNotes("  ");
        Assert.Null(taric.DutyRateNotes);
    }

    [Fact]
    public void SetActive_TogglesTheFlag()
    {
        var taric = new CustomsTaricCode("123456");

        taric.SetActive(false);

        Assert.False(taric.IsActive);
    }

    [Fact]
    public void SetValidity_StoresTheWindow()
    {
        var taric = new CustomsTaricCode("123456");

        taric.SetValidity(Day, Day);
        Assert.Equal(Day, taric.ValidFrom);
        Assert.Equal(Day, taric.ValidTo);

        taric.SetValidity(null, Day);
        taric.SetValidity(Day, null);
        Assert.Equal(Day, taric.ValidFrom);
        Assert.Null(taric.ValidTo);
    }

    [Fact]
    public void SetValidity_EndBeforeStart_Throws()
    {
        var taric = new CustomsTaricCode("123456");

        var exception = Assert.Throws<BusinessRuleViolationException>(() => taric.SetValidity(Day, Day.AddDays(-1)));

        Assert.Equal(CustomsTaricCode.InvalidValidityCode, exception.Code);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(1000.0)]
    [InlineData(12.5)]
    [InlineData(null)]
    public void SetDutyRatePercent_AcceptsTheRangeAndNull(double? percent)
    {
        var taric = new CustomsTaricCode("123456");

        taric.SetDutyRatePercent((decimal?)percent);

        Assert.Equal((decimal?)percent, taric.DutyRatePercent);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1000.01)]
    public void SetDutyRatePercent_OutOfRange_Throws(double percent) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new CustomsTaricCode("123456").SetDutyRatePercent(Math.Round((decimal)percent, 8, MidpointRounding.ToEven)));

    [Fact]
    public void SetSpecificDuty_StoresTheNormalizedValues()
    {
        var taric = new CustomsTaricCode("123456");

        taric.SetSpecificDuty(5m, " EUR ", " 100 kg ");

        Assert.Equal(5m, taric.DutySpecificAmount);
        Assert.Equal("EUR", taric.DutySpecificCurrency);
        Assert.Equal("100 kg", taric.DutySpecificUnit);
    }

    [Fact]
    public void SetSpecificDuty_NothingSupplied_ClearsTheDuty()
    {
        var taric = new CustomsTaricCode("123456");
        taric.SetSpecificDuty(5m, "EUR", "kg");

        taric.SetSpecificDuty(null, " ", null);

        Assert.Null(taric.DutySpecificAmount);
        Assert.Null(taric.DutySpecificCurrency);
        Assert.Null(taric.DutySpecificUnit);
    }

    [Fact]
    public void SetSpecificDuty_CurrencyWithoutAmount_IsAccepted()
    {
        var taric = new CustomsTaricCode("123456");

        taric.SetSpecificDuty(null, "EUR", null);

        Assert.Null(taric.DutySpecificAmount);
        Assert.Equal("EUR", taric.DutySpecificCurrency);
    }

    [Theory]
    [InlineData(5.0, null)]
    [InlineData(5.0, "EU")]
    [InlineData(-1.0, "EUR")]
    [InlineData(null, "EURO")]
    public void SetSpecificDuty_Invalid_Throws(double? amount, string? currency)
    {
        var taric = new CustomsTaricCode("123456");

        var exception = Assert.Throws<BusinessRuleViolationException>(() => taric.SetSpecificDuty((decimal?)amount, currency, null));

        Assert.Equal(CustomsTaricCode.InvalidDutyCode, exception.Code);
    }

    [Fact]
    public void SetSpecificDuty_TooLongUnit_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CustomsTaricCode("123456").SetSpecificDuty(1m, "EUR", new string('u', CustomsTaricCode.DutyUnitMaxLength + 1)));

    [Fact]
    public void SetMeasures_ReplacesTheMeasures()
    {
        var taric = new CustomsTaricCode("123456");
        var first = new TaricMeasure("DUTY", "CH", 3m, Day, Day.AddDays(1), "REG");
        var second = new TaricMeasure("QUOTA");

        taric.SetMeasures([first]);
        taric.SetMeasures([second]);

        Assert.Equal([second], taric.Measures);
        Assert.Null(second.GeographicalArea);
        Assert.Null(second.RatePercent);
        Assert.Null(second.ValidFrom);
        Assert.Null(second.ValidTo);
        Assert.Null(second.LegalBase);
    }

    [Fact]
    public void SetMeasures_Null_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new CustomsTaricCode("123456").SetMeasures(null!));

    [Fact]
    public void MarkImported_StoresTheSource()
    {
        var taric = new CustomsTaricCode("123456");
        var at = new DateTime(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

        taric.MarkImported(" TARIC ", at);

        Assert.Equal("TARIC", taric.Source);
        Assert.Equal(at, taric.ImportedAt);
    }

    [Fact]
    public void MarkImported_BlankSource_Throws() =>
        Assert.Throws<ArgumentException>(() => new CustomsTaricCode("123456").MarkImported(" ", DateTime.UtcNow));
}
