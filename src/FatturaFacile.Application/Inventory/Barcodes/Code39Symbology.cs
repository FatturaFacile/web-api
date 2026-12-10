// <copyright file="Code39Symbology.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// Code 39: nine elements per character (three of them wide), a narrow gap between characters and "*" start and stop
/// characters.
/// </summary>
internal static class Code39Symbology
{
    /// <summary>
    /// The maximum number of characters of a value.
    /// </summary>
    public const int MaxLength = 80;

    private const int WideModules = 3;
    private const char Delimiter = '*';

    /// <summary>
    /// The element widths (n narrow, w wide) alternating bar and space, starting with a bar.
    /// </summary>
    private static readonly Dictionary<char, string> Patterns = new()
    {
        ['0'] = "nnnwwnwnn",
        ['1'] = "wnnwnnnnw",
        ['2'] = "nnwwnnnnw",
        ['3'] = "wnwwnnnnn",
        ['4'] = "nnnwwnnnw",
        ['5'] = "wnnwwnnnn",
        ['6'] = "nnwwwnnnn",
        ['7'] = "nnnwnnwnw",
        ['8'] = "wnnwnnwnn",
        ['9'] = "nnwwnnwnn",
        ['A'] = "wnnnnwnnw",
        ['B'] = "nnwnnwnnw",
        ['C'] = "wnwnnwnnn",
        ['D'] = "nnnnwwnnw",
        ['E'] = "wnnnwwnnn",
        ['F'] = "nnwnwwnnn",
        ['G'] = "nnnnnwwnw",
        ['H'] = "wnnnnwwnn",
        ['I'] = "nnwnnwwnn",
        ['J'] = "nnnnwwwnn",
        ['K'] = "wnnnnnnww",
        ['L'] = "nnwnnnnww",
        ['M'] = "wnwnnnnwn",
        ['N'] = "nnnnwnnww",
        ['O'] = "wnnnwnnwn",
        ['P'] = "nnwnwnnwn",
        ['Q'] = "nnnnnnwww",
        ['R'] = "wnnnnnwwn",
        ['S'] = "nnwnnnwwn",
        ['T'] = "nnnnwnwwn",
        ['U'] = "wwnnnnnnw",
        ['V'] = "nwwnnnnnw",
        ['W'] = "wwwnnnnnn",
        ['X'] = "nwnnwnnnw",
        ['Y'] = "wwnnwnnnn",
        ['Z'] = "nwwnwnnnn",
        ['-'] = "nwnnnnwnw",
        ['.'] = "wwnnnnwnn",
        [' '] = "nwwnnnwnn",
        ['$'] = "nwnwnwnnn",
        ['/'] = "nwnwnnnwn",
        ['+'] = "nwnnnwnwn",
        ['%'] = "nnnwnwnwn",
        [Delimiter] = "nwnnwnwnn",
    };

    /// <summary>
    /// Whether a character belongs to the alphabet of the symbology (the "*" delimiter is not part of the data alphabet).
    /// </summary>
    /// <param name="character">The upper case character.</param>
    /// <returns><see langword="true"/> when the character can be encoded.</returns>
    public static bool IsEncodable(char character) => character != Delimiter && Patterns.ContainsKey(character);

    /// <summary>
    /// Encodes a value made of encodable upper case characters.
    /// </summary>
    /// <param name="value">The value, already validated.</param>
    /// <returns>The modules, true for a bar.</returns>
    public static IReadOnlyList<bool> Encode(string value)
    {
        var modules = new List<bool>();
        var framed = Delimiter + value + Delimiter;
        for (var index = 0; index < framed.Length; index++)
        {
            if (index > 0)
            {
                modules.Add(item: false);
            }

            var bar = true;
            foreach (var element in Patterns[framed[index]])
            {
                var width = element == 'w' ? WideModules : 1;
                for (var module = 0; module < width; module++)
                {
                    modules.Add(bar);
                }

                bar = !bar;
            }
        }

        return modules;
    }
}
