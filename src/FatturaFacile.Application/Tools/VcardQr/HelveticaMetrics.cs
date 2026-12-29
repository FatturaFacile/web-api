// <copyright file="HelveticaMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>
/// The advance widths of the standard Helvetica fonts, to fit a text into its space: thousandths of the font size, from
/// the space to the tilde.
/// </summary>
public static class HelveticaMetrics
{
    private const double MillimetresPerPoint = 25.4d / 72d;
    private const int FirstCode = 32;
    private const int UnknownWidth = 722;

    private static readonly int[] Regular =
    [
        278, 278, 355, 556, 556, 889, 667, 191, 333, 333, 389, 584, 278, 333, 278, 278,
        556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 278, 278, 584, 584, 584, 556, 1015,
        667, 667, 722, 722, 667, 611, 778, 722, 278, 500, 667, 556, 833, 722, 778, 667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611,
        278, 278, 278, 469, 556, 333,
        556, 556, 500, 556, 556, 278, 556, 556, 222, 222, 500, 222, 833, 556, 556, 556, 556, 333, 500, 278, 556, 500, 722, 500, 500, 500,
        334, 260, 334, 584,
    ];

    private static readonly int[] Bold =
    [
        278, 333, 474, 556, 556, 889, 722, 238, 333, 333, 389, 584, 278, 333, 278, 278,
        556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 333, 333, 584, 584, 584, 611, 975,
        722, 722, 722, 722, 667, 611, 778, 722, 278, 556, 722, 611, 833, 722, 778, 667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611,
        333, 278, 333, 584, 556, 333,
        556, 611, 556, 611, 556, 333, 611, 611, 278, 278, 556, 278, 889, 611, 611, 611, 611, 389, 556, 333, 611, 556, 778, 556, 556, 500,
        389, 280, 389, 584,
    ];

    /// <summary>Measures a text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="size">The size in points.</param>
    /// <param name="bold">Whether it is bold.</param>
    /// <returns>The width in millimetres.</returns>
    public static double Width(string text, double size, bool bold)
    {
        ArgumentNullException.ThrowIfNull(text);
        var widths = bold ? Bold : Regular;
        var total = 0;
        foreach (var character in text)
        {
            // An accented letter is as wide as its base letter.
            var index = character.ToString().Normalize(NormalizationForm.FormD)[0] - FirstCode;
            total += index >= 0 && index < widths.Length ? widths[index] : UnknownWidth;
        }

        return total / 1000d * size * MillimetresPerPoint;
    }
}
