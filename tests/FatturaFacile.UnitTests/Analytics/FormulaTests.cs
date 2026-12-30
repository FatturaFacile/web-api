// <copyright file="FormulaTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Pivot;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class FormulaTests
{
    private static readonly Dictionary<string, object?> Values = new(StringComparer.Ordinal)
    {
        ["a"] = "10.00",
        ["b"] = 4L,
        ["zero"] = 0L,
        ["empty"] = null,
    };

    [Theory]
    [InlineData("a + b * 2", "18.000000")]
    [InlineData("(a - b) / b", "1.500000")]
    [InlineData("-a + 1", "-9.000000")]
    [InlineData("ABS(0 - a)", "10.000000")]
    [InlineData("round(a / 3, 2)", "3.33")]
    [InlineData("ROUND(a / 3)", "3")]
    [InlineData("COALESCE(empty, b)", "4")]
    [InlineData("NULLIF(b, 4)", null)]
    [InlineData("NULLIF(b, 5)", "4")]
    [InlineData("a / zero", null)]
    [InlineData("a + empty", null)]
    [InlineData("ROUND(empty)", null)]
    public void Evaluate_UsesDecimalArithmetic(string formula, string? expected) =>
        Assert.Equal(expected, FormulaEvaluator.Evaluate(FormulaParser.Parse(formula), Values));

    [Theory]
    [InlineData("")]
    [InlineData("a +")]
    [InlineData("a; drop table x")]
    [InlineData("SLEEP(1)")]
    [InlineData("ABS(a, b)")]
    [InlineData("A + 1")]
    [InlineData("a b")]
    [InlineData(")")]
    [InlineData("((((((((((((((((((((((((a))))))))))))))))))))))))")]
    public void Parse_RefusesAnythingElse(string formula) => Assert.Throws<FormatException>(() => FormulaParser.Parse(formula));

    [Fact]
    public void Parse_BoundsTheLength()
    {
        _ = Assert.Throws<FormatException>(() => FormulaParser.Parse(new string('1', FormulaParser.MaxLength + 1)));
        _ = Assert.Throws<FormatException>(() => FormulaParser.Parse(string.Join('+', Enumerable.Repeat("1", 100))));
    }
}
