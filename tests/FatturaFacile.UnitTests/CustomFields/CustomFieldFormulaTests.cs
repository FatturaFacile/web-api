// <copyright file="CustomFieldFormulaTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields.Formula;

namespace FatturaFacile.UnitTests.CustomFields;

/// <summary>The closed formula language.</summary>
public sealed class CustomFieldFormulaTests
{
    /// <summary>Formulas compute with the loose coercions of the grammar.</summary>
    /// <param name="source">The formula.</param>
    /// <param name="expected">The result as text.</param>
    [Theory]
    [InlineData("1 + 2 * 3", "7")]
    [InlineData("(1 + 2) * 3 - 4 % 3", "8")]
    [InlineData("-price + 10", "2")]
    [InlineData("price / 0", "")]
    [InlineData("price % 0", "")]
    [InlineData("10 / 4", "2.5")]
    [InlineData(".5 + 0.25", "0.75")]
    [InlineData("custom.discount * price", "24")]
    [InlineData("missing + 1", "1")]
    [InlineData("price > 5 and price <= 8", "True")]
    [InlineData("price < 5 || price >= 9", "False")]
    [InlineData("name = 'abc' && !(name <> \"abc\")", "True")]
    [InlineData("not (1 == 2) or false", "True")]
    [InlineData("null == false", "False")]
    [InlineData("null = null", "True")]
    [InlineData("'b' > 'a'", "True")]
    [InlineData("round(2.125, 2)", "2.13")]
    [InlineData("round(1250, -2)", "1300")]
    [InlineData("ceil(1.2) + floor(1.8) + abs(-3)", "6")]
    [InlineData("min(3, 1, 2) + max(3, 1, 2) + sum(1, 2, 3)", "10")]
    [InlineData("min()", "")]
    [InlineData("max()", "")]
    [InlineData("if(price > 5, 'high', 'low')", "high")]
    [InlineData("IF(0, 'high', 'low')", "low")]
    [InlineData("coalesce(missing, '', 'x')", "x")]
    [InlineData("concat(name, '-', 1, true, false, null)", "abc-11")]
    [InlineData("upper(name)", "ABC")]
    [InlineData("lower('AbC')", "abc")]
    [InlineData("len(name)", "3")]
    [InlineData("days_between('2026-01-01', '2026-02-01')", "31")]
    [InlineData("days_between('nope', '2026-02-01')", "")]
    [InlineData("custom", "")]
    public void Evaluate(string source, string expected)
    {
        var context = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["price"] = 8d,
            ["name"] = "abc",
            ["custom"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["discount"] = "3" },
        };

        var result = FormulaValues.Normalize(FormulaParser.Parse(source).Compute(context));

        Assert.Equal(expected, Convert.ToString(result, System.Globalization.CultureInfo.InvariantCulture));
    }

    /// <summary>Everything outside the grammar is refused with a reason.</summary>
    /// <param name="source">The formula.</param>
    /// <param name="reason">The reason.</param>
    [Theory]
    [InlineData(" ", "empty")]
    [InlineData("1 @ 2", "unexpected_character")]
    [InlineData("1.2.3", "bad_number")]
    [InlineData("'open", "unterminated_string")]
    [InlineData("1 2", "unexpected_token")]
    [InlineData(")", "unexpected_token")]
    [InlineData("1 +", "unexpected_end")]
    [InlineData("(1 + 2", "missing_parenthesis")]
    [InlineData("abs(1", "missing_parenthesis")]
    [InlineData("eval(1)", "unknown_function")]
    [InlineData("if(1, 2)", "bad_arguments")]
    public void Reject(string source, string reason) =>
        Assert.Equal(reason, Assert.Throws<FormulaException>(() => FormulaParser.Parse(source)).Reason);

    /// <summary>Length and nesting are bounded.</summary>
    [Fact]
    public void Limits()
    {
        var deep = new string('(', 50) + "1" + new string(')', 50);

        Assert.Equal("too_deep", Assert.Throws<FormulaException>(() => FormulaParser.Parse(deep)).Reason);
        Assert.Equal("too_long", Assert.Throws<FormulaException>(() => FormulaParser.Parse(new string('1', 1001))).Reason);
        Assert.Equal("bad_node", new FormulaException().Reason);
    }

    /// <summary>Variables are reported once, in order.</summary>
    [Fact]
    public void Variables() =>
        Assert.Equal(["b", "custom.a"], FormulaParser.Parse("b + custom.a + b").Variables);
}
