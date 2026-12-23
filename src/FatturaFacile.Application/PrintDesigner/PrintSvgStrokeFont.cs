// <copyright file="PrintSvgStrokeFont.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Frozen;
using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// A small single-stroke font for the text of SVG drawings (no font files are read and none is embedded). The grid has the top of a capital at 0, the
/// x-height at 2, the baseline at 6 and the descenders at 8; a capital is 0.7 em high. Latin letters with the usual accents, digits and punctuation
/// are drawn; other characters leave a blank.
/// </summary>
internal static class PrintSvgStrokeFont
{
    private const double CapHeightEm = 0.7d;
    private const double BaselineRow = 6d;
    private const double SideBearing = 1.6d;
    private const double BlankWidth = 2.4d;

    /// <summary>The glyphs: lines separated by commas, points by spaces; a point is its column digit followed by its row digit.</summary>
    private static readonly FrozenDictionary<char, string> Glyphs = new Dictionary<char, string>
    {
        ['A'] = "06 20 46,13 33",
        ['B'] = "00 06 36 45 44 33 03,00 30 41 42 33",
        ['C'] = "41 30 10 01 05 16 36 45",
        ['D'] = "00 06 26 45 41 20 00",
        ['E'] = "40 00 06 46,03 33",
        ['F'] = "40 00 06,03 33",
        ['G'] = "41 30 10 01 05 16 36 45 43 23",
        ['H'] = "00 06,40 46,03 43",
        ['I'] = "00 20,10 16,06 26",
        ['J'] = "30 35 26 16 05",
        ['K'] = "00 06,40 04,13 46",
        ['L'] = "00 06 46",
        ['M'] = "06 00 23 40 46",
        ['N'] = "06 00 46 40",
        ['O'] = "10 30 41 45 36 16 05 01 10",
        ['P'] = "06 00 30 41 42 33 03",
        ['Q'] = "10 30 41 45 36 16 05 01 10,24 46",
        ['R'] = "06 00 30 41 42 33 03,23 46",
        ['S'] = "41 30 10 01 02 13 33 44 45 36 16 05",
        ['T'] = "00 40,20 26",
        ['U'] = "00 05 16 36 45 40",
        ['V'] = "00 26 40",
        ['W'] = "00 16 33 56 60",
        ['X'] = "00 46,40 06",
        ['Y'] = "00 23 40,23 26",
        ['Z'] = "00 40 06 46",
        ['a'] = "12 32 43 46,44 14 05 16 36 45",
        ['b'] = "00 06,03 12 32 43 45 36 16 05",
        ['c'] = "43 32 12 03 05 16 36 45",
        ['d'] = "40 46,43 32 12 03 05 16 36 45",
        ['e'] = "04 44 43 32 12 03 05 16 36 45",
        ['f'] = "30 20 11 16,02 22",
        ['g'] = "42 47 38 18 07,43 32 12 03 04 15 35 44",
        ['h'] = "00 06,03 12 32 43 46",
        ['i'] = "02 06,00",
        ['j'] = "22 27 18 08,20",
        ['k'] = "00 06,32 04,13 36",
        ['l'] = "00 05 16",
        ['m'] = "02 06,03 12 22 33 36,33 42 52 63 66",
        ['n'] = "02 06,03 12 32 43 46",
        ['o'] = "12 32 43 45 36 16 05 03 12",
        ['p'] = "02 08,03 12 32 43 45 36 16 05",
        ['q'] = "42 48,43 32 12 03 05 16 36 45",
        ['r'] = "02 06,03 12 32 43",
        ['s'] = "43 32 12 03 14 34 45 36 16 05",
        ['t'] = "10 15 26 36,02 32",
        ['u'] = "02 05 16 36 45,42 46",
        ['v'] = "02 26 42",
        ['w'] = "02 16 33 56 62",
        ['x'] = "02 46,42 06",
        ['y'] = "02 26,42 18 08",
        ['z'] = "02 42 06 46",
        ['0'] = "10 30 41 45 36 16 05 01 10",
        ['1'] = "11 20 26,16 36",
        ['2'] = "01 10 30 41 42 06 46",
        ['3'] = "01 10 30 41 42 33 44 45 36 16 05,13 33",
        ['4'] = "36 30 04 44",
        ['5'] = "40 00 03 33 44 45 36 16 05",
        ['6'] = "41 30 10 01 05 16 36 45 44 33 03",
        ['7'] = "00 40 16",
        ['8'] = "10 30 41 42 33 13 02 01 10,13 04 05 16 36 45 44 33",
        ['9'] = "43 13 02 01 10 30 41 45 36 16 05",
        ['.'] = "06",
        [','] = "16 07",
        [':'] = "03,06",
        [';'] = "13,16 07",
        ['-'] = "03 33",
        ['_'] = "07 47",
        ['+'] = "03 43,21 25",
        ['='] = "02 42,04 44",
        ['/'] = "06 40",
        ['\\'] = "00 46",
        ['\''] = "00 01",
        ['"'] = "00 01,20 21",
        ['!'] = "00 04,06",
        ['?'] = "01 10 30 41 42 23 24,26",
        ['('] = "20 11 15 26",
        [')'] = "00 11 15 06",
        ['*'] = "11 35,31 15,03 43",
        ['#'] = "11 15,31 35,02 42,04 44",
        ['%'] = "06 40,00 01,45 46",
        ['&'] = "46 12 11 20 31 32 04 05 16 26 44",
        ['@'] = "33 22 13 14 25 34 32,34 44 43 41 30 10 01 05 16 36",
        ['<'] = "41 03 45",
        ['>'] = "01 43 05",
        ['ß'] = "06 01 10 20 31 32 23 34 45 36 26",
        ['€'] = "41 30 20 11 15 26 36 45,02 32,04 24",
    }.ToFrozenDictionary();

    /// <summary>Lays out a run of text.</summary>
    /// <param name="text">The characters.</param>
    /// <param name="x">The left end of the run.</param>
    /// <param name="baseline">The baseline.</param>
    /// <param name="size">The font size.</param>
    /// <returns>The lines of the glyphs (a line of one point is a dot) and the width of the run.</returns>
    public static (List<List<(double X, double Y)>> Lines, double Width) Layout(string text, double x, double baseline, double size)
    {
        ArgumentNullException.ThrowIfNull(text);
        var unit = size * CapHeightEm / BaselineRow;
        var lines = new List<List<(double X, double Y)>>();
        var pen = 0d;
        foreach (var character in text)
        {
            var parts = character.ToString().Normalize(NormalizationForm.FormD);
            if (!Glyphs.TryGetValue(parts[0], out var glyph))
            {
                pen += BlankWidth + SideBearing;
                continue;
            }

            var points = glyph.Split(',').Select(line => line.Split(' ').Select(point => (X: (double)(point[0] - '0'), Y: (double)(point[^1] - '0'))).ToList()).ToList();
            var width = points.Max(line => line.Max(point => point.X));
            var top = char.IsUpper(parts[0]) || char.IsDigit(parts[0]) ? 0d : 2d;
            foreach (var mark in parts.Skip(1).Where(mark => CharUnicodeInfo.GetUnicodeCategory(mark) == UnicodeCategory.NonSpacingMark))
            {
                points.AddRange(Accent(mark, width / 2d, top));
            }

            lines.AddRange(points.Select(line => line.ConvertAll(point => (x + ((pen + point.X) * unit), baseline + ((point.Y - BaselineRow) * unit)))));
            pen += width + SideBearing;
        }

        return (lines, pen * unit);
    }

    private static List<List<(double X, double Y)>> Accent(char mark, double middle, double top) => mark switch
    {
        '\u0300' => [[(middle - 0.8d, top - 2d), (middle + 0.4d, top - 1d)]],
        '\u0301' => [[(middle + 0.8d, top - 2d), (middle - 0.4d, top - 1d)]],
        '\u0302' => [[(middle - 1d, top - 1d), (middle, top - 2d), (middle + 1d, top - 1d)]],
        '\u0303' => [[(middle - 1.2d, top - 1d), (middle - 0.4d, top - 1.7d), (middle + 0.4d, top - 1d), (middle + 1.2d, top - 1.7d)]],
        '\u0308' => [[(middle - 1d, top - 1.3d)], [(middle + 1d, top - 1.3d)]],
        '\u0327' => [[(middle, BaselineRow), (middle, BaselineRow + 1d), (middle - 1d, BaselineRow + 2d)]],
        _ => [],
    };
}
