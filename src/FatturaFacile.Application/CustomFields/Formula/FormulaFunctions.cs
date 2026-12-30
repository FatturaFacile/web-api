// <copyright file="FormulaFunctions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.CustomFields.Formula;

/// <summary>The closed list of formula functions.</summary>
public static class FormulaFunctions
{
    private const int MaxRoundDigits = 12;

    /// <summary>Gets the names of the functions.</summary>
    public static IReadOnlyList<string> All { get; } =
        ["round", "ceil", "floor", "abs", "min", "max", "sum", "if", "coalesce", "concat", "days_between", "upper", "lower", "len"];

    /// <summary>Binds a function to its arguments.</summary>
    /// <param name="name">A name of <see cref="All"/>.</param>
    /// <param name="arguments">The arguments.</param>
    /// <returns>The computation.</returns>
    /// <exception cref="FormulaException">The number of arguments is wrong.</exception>
    public static Func<IReadOnlyDictionary<string, object?>, object?> Bind(
        string name,
        IReadOnlyList<Func<IReadOnlyDictionary<string, object?>, object?>> arguments)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(arguments);
        return name switch
        {
            "if" when arguments.Count != 3 => throw new FormulaException("bad_arguments"),
            "if" => c => FormulaValues.IsTruthy(arguments[0](c)) ? arguments[1](c) : arguments[2](c),
            _ => c => Invoke(name, [.. arguments.Select(a => a(c))]),
        };
    }

    private static object? Invoke(string name, IReadOnlyList<object?> values)
    {
        var first = values.Count > 0 ? values[0] : null;
        var second = values.Count > 1 ? values[1] : null;
        return name switch
        {
            "round" => Round(FormulaValues.ToNumber(first), FormulaValues.ToNumber(second)),
            "ceil" => Math.Ceiling(FormulaValues.ToNumber(first)),
            "floor" => Math.Floor(FormulaValues.ToNumber(first)),
            "abs" => Math.Abs(FormulaValues.ToNumber(first)),
            "min" => values.Count == 0 ? null : values.Min(FormulaValues.ToNumber),
            "max" => values.Count == 0 ? null : values.Max(FormulaValues.ToNumber),
            "sum" => values.Sum(FormulaValues.ToNumber),
            "coalesce" => values.FirstOrDefault(v => v is not null && !(v is string text && text.Length == 0)),
            "concat" => string.Concat(values.Select(FormulaValues.ToText)),
            "upper" => FormulaValues.ToText(first).ToUpper(CultureInfo.InvariantCulture),
            "lower" => FormulaValues.ToText(first).ToLower(CultureInfo.InvariantCulture),
            "len" => (double)FormulaValues.ToText(first).Count(c => !char.IsLowSurrogate(c)),
            "days_between" => DaysBetween(first, second),
            _ => throw new FormulaException("unknown_function"),
        };
    }

    private static double Round(double value, double digits)
    {
        var places = (int)Math.Clamp(digits, -MaxRoundDigits, MaxRoundDigits);
        if (places >= 0)
        {
            return Math.Round(value, places, MidpointRounding.AwayFromZero);
        }

        var factor = Math.Pow(10, -places);
        return Math.Round(value / factor, MidpointRounding.AwayFromZero) * factor;
    }

    private static object? DaysBetween(object? from, object? to) =>
        TryDate(from, out var start) && TryDate(to, out var end) ? (double)(end.DayNumber - start.DayNumber) : null;

    private static bool TryDate(object? value, out DateOnly date)
    {
        date = default;
        if (value is not string text || !DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return false;
        }

        date = DateOnly.FromDateTime(parsed);
        return true;
    }
}
