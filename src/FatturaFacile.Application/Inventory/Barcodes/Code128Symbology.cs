// <copyright file="Code128Symbology.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// Code 128 over code set B (printable ASCII 32..126): start character, data, modulo-103 check character and stop pattern.
/// </summary>
internal static class Code128Symbology
{
    /// <summary>
    /// The maximum number of characters of a value.
    /// </summary>
    public const int MaxLength = 80;

    private const int StartB = 104;
    private const int Fnc1 = 102;
    private const int Modulus = 103;
    private const int FirstCharacter = 32;
    private const string StopPattern = "2331112";

    /// <summary>
    /// The bar and space widths (starting with a bar) of the symbol characters 0 to 105.
    /// </summary>
    private static readonly string[] Patterns =
    [
        "212222", "222122", "222221", "121223", "121322", "131222", "122213", "122312", "132212", "221213",
        "221312", "231212", "112232", "122132", "122231", "113222", "123122", "123221", "223211", "221132",
        "221231", "213212", "223112", "312131", "311222", "321122", "321221", "312212", "322112", "322211",
        "212123", "212321", "232121", "111323", "131123", "131321", "112313", "132113", "132311", "211313",
        "231113", "231311", "112133", "112331", "132131", "113123", "113321", "133121", "313121", "211331",
        "231131", "213113", "213311", "213131", "311123", "311321", "331121", "312113", "312311", "332111",
        "314111", "221411", "431111", "111224", "111422", "121124", "121421", "141122", "141221", "112214",
        "112412", "122114", "122411", "142112", "142211", "241211", "221114", "413111", "241112", "134111",
        "111242", "121142", "121241", "114212", "124112", "124211", "411212", "421112", "421211", "212141",
        "214121", "412121", "111143", "111341", "131141", "114113", "114311", "411113", "411311", "113141",
        "114131", "311141", "411131", "211412", "211214", "211232",
    ];

    /// <summary>
    /// Encodes a value of printable ASCII characters.
    /// </summary>
    /// <param name="value">The value, already validated.</param>
    /// <returns>The modules, true for a bar.</returns>
    public static IReadOnlyList<bool> Encode(string value) => Encode(value, function: null);

    /// <summary>Encodes a GS1-128 symbol: the value preceded by the FNC1 character.</summary>
    /// <param name="value">The element string.</param>
    /// <returns>The modules.</returns>
    public static IReadOnlyList<bool> EncodeGs1(string value) => Encode(value, Fnc1);

    private static List<bool> Encode(string value, int? function)
    {
        var codes = new List<int>(value.Length + 4) { StartB };
        if (function is { } first)
        {
            codes.Add(first);
        }

        codes.AddRange(value.Select(character => character - FirstCharacter));
        var checksum = StartB;
        for (var index = 1; index < codes.Count; index++)
        {
            checksum += index * codes[index];
        }

        codes.Add(checksum % Modulus);

        var modules = new List<bool>();
        foreach (var code in codes)
        {
            Append(modules, Patterns[code]);
        }

        Append(modules, StopPattern);
        return modules;
    }

    private static void Append(List<bool> modules, string widths)
    {
        var bar = true;
        foreach (var width in widths)
        {
            for (var module = 0; module < width - '0'; module++)
            {
                modules.Add(bar);
            }

            bar = !bar;
        }
    }
}
