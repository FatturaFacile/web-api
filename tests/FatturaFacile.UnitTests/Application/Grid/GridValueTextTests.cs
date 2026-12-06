// <copyright file="GridValueTextTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Grid;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Grid;

public sealed class GridValueTextTests
{
    public static TheoryData<object?, string?> FormatCases => new()
    {
        { null, null },
        { "text", "text" },
        { true, "1" },
        { false, "0" },
        { GridRowStatus.Closed, "Closed" },
        { new DateTime(2026, 1, 2, 3, 4, 5, 678, DateTimeKind.Utc), "2026-01-02 03:04:05" },
        { new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.FromHours(2)), "2026-01-02 01:04:05" },
        { new DateOnly(2026, 12, 31), "2026-12-31" },
        { 1.50m, "1.5" },
        { 10m, "10" },
        { 1.25d, "1.25" },
        { 2.5f, "2.5" },
        { new Guid(0x8d3c2f61, 0x0f2b, 0x4b8e, 0x9a, 0x51, 0x2a, 0x3f, 0x6c, 0x1d, 0x7e, 0x90), "8d3c2f61-0f2b-4b8e-9a51-2a3f6c1d7e90" },
        { 42, "42" },
        { TimeSpan.FromMinutes(1), "00:01:00" },
        { new StringBuilder("plain"), "plain" },
    };

    public static TheoryData<string, Type, object> ValidConversions => new()
    {
        { "8d3c2f61-0f2b-4b8e-9a51-2a3f6c1d7e90", typeof(Guid), new Guid(0x8d3c2f61, 0x0f2b, 0x4b8e, 0x9a, 0x51, 0x2a, 0x3f, 0x6c, 0x1d, 0x7e, 0x90) },
        { "-12", typeof(int), -12 },
        { "9000000000", typeof(long), 9_000_000_000L },
        { "7", typeof(short), (short)7 },
        { "1,234.50", typeof(decimal), 1234.50m },
        { "1.5e3", typeof(double), 1500d },
        { "2026-02-03", typeof(DateOnly), new DateOnly(2026, 2, 3) },
        { "2026-02-03 04:05:06", typeof(DateTime), new DateTime(2026, 2, 3, 4, 5, 6, DateTimeKind.Utc) },
    };

    [Theory]
    [MemberData(nameof(FormatCases), DisableDiscoveryEnumeration = true)]
    public void Format_RendersInvariantText(object? value, string? expected) =>
        Assert.Equal(expected, GridValueText.Format(value));

    [Fact]
    public void TryConvert_String_ReturnsText()
    {
        Assert.True(GridValueText.TryConvert("abc", typeof(string), out var value));
        Assert.Equal("abc", value);
    }

    [Theory]
    [InlineData("active", true)]
    [InlineData("Closed", true)]
    [InlineData("2", true)]
    [InlineData("99", false)]
    [InlineData("unknown", false)]
    public void TryConvert_Enum(string text, bool expected)
    {
        var ok = GridValueText.TryConvert(text, typeof(GridRowStatus), out var value);

        Assert.Equal(expected, ok);
        if (expected)
        {
            Assert.IsType<GridRowStatus>(value);
        }
        else
        {
            Assert.Null(value);
        }
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData(" TRUE ", true)]
    [InlineData("1", true)]
    [InlineData("false", false)]
    [InlineData("0", false)]
    public void TryConvert_Boolean_Valid(string text, bool expected)
    {
        Assert.True(GridValueText.TryConvert(text, typeof(bool), out var value));
        Assert.Equal(expected, value);
    }

    [Fact]
    public void TryConvert_Boolean_Invalid() =>
        Assert.False(GridValueText.TryConvert("maybe", typeof(bool), out _));

    [Theory]
    [MemberData(nameof(ValidConversions), DisableDiscoveryEnumeration = true)]
    public void TryConvert_SupportedTypes_Valid(string text, Type type, object expected)
    {
        Assert.True(GridValueText.TryConvert(text, type, out var value));
        Assert.Equal(expected, value);
    }

    [Fact]
    public void TryConvert_DateTime_IsUtc()
    {
        Assert.True(GridValueText.TryConvert("2026-02-03T04:05:06", typeof(DateTime), out var value));
        Assert.Equal(DateTimeKind.Utc, Assert.IsType<DateTime>(value).Kind);
    }

    [Theory]
    [InlineData("nope", typeof(Guid))]
    [InlineData("1.5", typeof(int))]
    [InlineData("x", typeof(long))]
    [InlineData("70000", typeof(short))]
    [InlineData("abc", typeof(decimal))]
    [InlineData("abc", typeof(double))]
    [InlineData("31/31/2026", typeof(DateOnly))]
    [InlineData("not a date", typeof(DateTime))]
    [InlineData("1.5", typeof(float))]
    public void TryConvert_InvalidOrUnsupported_ReturnsFalse(string text, Type type)
    {
        Assert.False(GridValueText.TryConvert(text, type, out var value));
        Assert.Null(value);
    }

    [Fact]
    public void TryConvert_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => GridValueText.TryConvert(null!, typeof(string), out _));
        Assert.Throws<ArgumentNullException>(() => GridValueText.TryConvert("x", null!, out _));
    }

    [Theory]
    [InlineData(null, null, 0)]
    [InlineData(null, "a", 1)]
    [InlineData("a", null, -1)]
    [InlineData("2", "10", -1)]
    [InlineData("10", "2", 1)]
    [InlineData("1.0", "1", 0)]
    [InlineData("b", "A", 1)]
    [InlineData("abc", "ABC", 0)]
    [InlineData("10", "a", -1)]
    public void Compare_OrdersNullsLastNumbersNumericallyAndTextIgnoringCase(string? left, string? right, int expectedSign) =>
        Assert.Equal(expectedSign, Math.Sign(GridValueText.Compare(left, right)));
}
