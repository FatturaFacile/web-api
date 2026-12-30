// <copyright file="PrintSvgColor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Reads the colours of an SVG drawing: hex, rgb() and the basic colour names.</summary>
internal static class PrintSvgColor
{
    private static readonly Dictionary<string, (int R, int G, int B)> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        ["black"] = (0, 0, 0),
        ["white"] = (255, 255, 255),
        ["red"] = (255, 0, 0),
        ["green"] = (0, 128, 0),
        ["lime"] = (0, 255, 0),
        ["blue"] = (0, 0, 255),
        ["yellow"] = (255, 255, 0),
        ["orange"] = (255, 165, 0),
        ["purple"] = (128, 0, 128),
        ["gray"] = (128, 128, 128),
        ["grey"] = (128, 128, 128),
        ["silver"] = (192, 192, 192),
        ["navy"] = (0, 0, 128),
        ["maroon"] = (128, 0, 0),
        ["teal"] = (0, 128, 128),
        ["aqua"] = (0, 255, 255),
        ["cyan"] = (0, 255, 255),
        ["fuchsia"] = (255, 0, 255),
        ["magenta"] = (255, 0, 255),
        ["currentcolor"] = (0, 0, 0),
    };

    /// <summary>Reads a colour.</summary>
    /// <param name="text">The value of a paint property.</param>
    /// <returns>The colour as 0-255 components, or <see langword="null"/> for "none", "transparent" and values that are not colours.</returns>
    public static (int R, int G, int B)? Parse(string? text)
    {
        var value = text?.Trim();
        return value switch
        {
            null or "" => null,
            ['#', ..] => Hex(value[1..]),
            _ => Keyword(value),
        };
    }

    private static (int R, int G, int B)? Keyword(string value)
    {
        var open = value.IndexOf('(', StringComparison.Ordinal);
        return value.StartsWith("rgb", StringComparison.OrdinalIgnoreCase) && open > 0 && value[^1] == ')' ? Rgb(value[(open + 1)..^1]) : Named(value);
    }

    private static (int R, int G, int B)? Named(string name) => Names.TryGetValue(name, out var colour) ? colour : null;

    private static (int R, int G, int B)? Hex(string digits)
    {
        if (digits.Length == 3 && int.TryParse(digits, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var shortValue))
        {
            return (((shortValue >> 8) & 15) * 17, ((shortValue >> 4) & 15) * 17, (shortValue & 15) * 17);
        }

        return digits.Length == 6 && int.TryParse(digits, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value)
            ? ((value >> 16) & 255, (value >> 8) & 255, value & 255)
            : null;
    }

    private static (int R, int G, int B)? Rgb(string arguments)
    {
        var parts = arguments.Split([',', ' ', '/'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length < 3)
        {
            return null;
        }

        var channels = new int[3];
        for (var index = 0; index < 3; index++)
        {
            var percent = parts[index][^1] == '%';
            if (!double.TryParse(parts[index].TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
            {
                return null;
            }

            channels[index] = (int)Math.Clamp(Math.Round(percent ? number * 255d / 100d : number, MidpointRounding.AwayFromZero), 0d, 255d);
        }

        return (channels[0], channels[1], channels[2]);
    }
}
