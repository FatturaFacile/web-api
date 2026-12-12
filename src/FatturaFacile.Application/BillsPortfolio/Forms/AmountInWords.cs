// <copyright file="AmountInWords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.BillsPortfolio.Forms;

/// <summary>
/// The amount of a bill in words, "milleduecento/50" style, in Italian, German, French (Switzerland) and English (Laravel
/// "AmountInWords", which relies on the ICU spell-out).
/// </summary>
public static class AmountInWords
{
    private const long Thousand = 1_000;
    private const long Million = 1_000_000;
    private const long Billion = 1_000_000_000;

    private static readonly string[] ItalianUnits =
        ["zero", "uno", "due", "tre", "quattro", "cinque", "sei", "sette", "otto", "nove", "dieci", "undici", "dodici", "tredici", "quattordici", "quindici", "sedici", "diciassette", "diciotto", "diciannove"];

    private static readonly string[] ItalianTens = [string.Empty, string.Empty, "venti", "trenta", "quaranta", "cinquanta", "sessanta", "settanta", "ottanta", "novanta"];

    private static readonly string[] GermanUnits =
        ["null", "ein", "zwei", "drei", "vier", "fünf", "sechs", "sieben", "acht", "neun", "zehn", "elf", "zwölf", "dreizehn", "vierzehn", "fünfzehn", "sechzehn", "siebzehn", "achtzehn", "neunzehn"];

    private static readonly string[] GermanTens = [string.Empty, string.Empty, "zwanzig", "dreissig", "vierzig", "fünfzig", "sechzig", "siebzig", "achtzig", "neunzig"];

    private static readonly string[] FrenchUnits =
        ["zéro", "un", "deux", "trois", "quatre", "cinq", "six", "sept", "huit", "neuf", "dix", "onze", "douze", "treize", "quatorze", "quinze", "seize", "dix-sept", "dix-huit", "dix-neuf"];

    private static readonly string[] FrenchTens = [string.Empty, string.Empty, "vingt", "trente", "quarante", "cinquante", "soixante", "septante", "quatre-vingt", "nonante"];

    private static readonly string[] EnglishUnits =
        ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"];

    private static readonly string[] EnglishTens = [string.Empty, string.Empty, "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];

    /// <summary>Writes an amount: the whole part in words, then "/" and the cents.</summary>
    /// <param name="amount">The amount, not negative.</param>
    /// <param name="language">"it" (default), "de", "fr" or "en".</param>
    /// <returns>The words.</returns>
    public static string Of(decimal amount, string language)
    {
        var rounded = Math.Round(Math.Abs(amount), 2, MidpointRounding.AwayFromZero);
        var whole = (long)Math.Truncate(rounded);
        var cents = (int)((rounded - whole) * 100m);
        var words = language switch
        {
            "de" => German(whole),
            "fr" => French(whole),
            "en" => English(whole),
            _ => Italian(whole),
        };
        return words + "/" + cents.ToString("00", CultureInfo.InvariantCulture);
    }

    private static string Join(string separator, params string[] parts) => string.Join(separator, parts.Where(p => p.Length > 0));

    private static string Rest(long value, Func<long, string> say) => value == 0 ? string.Empty : say(value);

    private static string Italian(long n)
    {
        if (n < 20)
        {
            return ItalianUnits[n];
        }

        if (n < 100)
        {
            var unit = n % 10;
            var tens = unit is 1 or 8 ? ItalianTens[n / 10][..^1] : ItalianTens[n / 10];

            return tens + (unit == 0 ? string.Empty : ItalianUnits[unit]);
        }

        if (n < Thousand)
        {
            var rest = Rest(n % 100, Italian);
            var hundred = (n / 100 == 1 ? string.Empty : ItalianUnits[n / 100]) + "cento";
            return (rest.StartsWith("ott", StringComparison.Ordinal) ? hundred[..^1] : hundred) + rest;
        }

        if (n < Million)
        {
            return (n / Thousand == 1 ? "mille" : Italian(n / Thousand) + "mila") + Rest(n % Thousand, Italian);
        }

        var (size, one, many) = n < Billion ? (Million, "un milione", " milioni") : (Billion, "un miliardo", " miliardi");
        return Join(" ", n / size == 1 ? one : Italian(n / size) + many, Rest(n % size, Italian));
    }

    private static string German(long n)
    {
        if (n < 20)
        {
            return n == 1 ? "eins" : GermanUnits[n];
        }

        if (n < 100)
        {
            return n % 10 == 0 ? GermanTens[n / 10] : GermanUnits[n % 10] + "und" + GermanTens[n / 10];
        }

        if (n < Thousand)
        {
            return GermanUnits[n / 100] + "hundert" + Rest(n % 100, German);
        }

        if (n < Million)
        {
            var thousands = n / Thousand;
            return (thousands == 1 ? "ein" : GermanPrefix(thousands)) + "tausend" + Rest(n % Thousand, German);
        }

        var (size, one, many) = n < Billion ? (Million, "eine Million", " Millionen") : (Billion, "eine Milliarde", " Milliarden");
        return Join(" ", n / size == 1 ? one : German(n / size) + many, Rest(n % size, German));
    }

    /// <summary>"eins" loses its "s" before "tausend".</summary>
    /// <param name="n">The thousands.</param>
    /// <returns>The words.</returns>
    private static string GermanPrefix(long n)
    {
        var words = German(n);
        return words.EndsWith("eins", StringComparison.Ordinal) ? words[..^1] : words;
    }

    private static string FrenchBelowHundred(long n)
    {
        var tens = FrenchTens[n / 10];
        var unit = n % 10;
        if (unit == 0)
        {
            var plural = n == 80 ? "s" : string.Empty;
            return tens + plural;
        }

        var joint = unit == 1 && n != 81 ? " et " : "-";
        return tens + joint + FrenchUnits[unit];
    }

    private static string French(long n)
    {
        if (n < 20)
        {
            return FrenchUnits[n];
        }

        if (n < 100)
        {
            return FrenchBelowHundred(n);
        }

        if (n < Thousand)
        {
            var hundreds = n / 100;
            var plural = n % 100 == 0 ? " cents" : " cent";
            var head = hundreds == 1 ? "cent" : FrenchUnits[hundreds] + plural;
            return Join(" ", head, Rest(n % 100, French));
        }

        if (n < Million)
        {
            var thousands = n / Thousand;
            var head = thousands == 1 ? "mille" : FrenchPrefix(thousands) + " mille";
            return Join(" ", head, Rest(n % Thousand, French));
        }

        var (size, name) = n < Billion ? (Million, " million") : (Billion, " milliard");
        return Join(" ", French(n / size) + name + (n / size > 1 ? "s" : string.Empty), Rest(n % size, French));
    }

    /// <summary>"cents" and "quatre-vingts" lose the plural "s" before "mille".</summary>
    /// <param name="n">The thousands.</param>
    /// <returns>The words.</returns>
    private static string FrenchPrefix(long n)
    {
        var words = French(n);
        return words.EndsWith("cents", StringComparison.Ordinal) || words.EndsWith("vingts", StringComparison.Ordinal) ? words[..^1] : words;
    }

    private static (long Size, string Name) LargeEnglish(long n) => n < Billion ? (Million, " million") : (Billion, " billion");

    private static string English(long n)
    {
        if (n < 20)
        {
            return EnglishUnits[n];
        }

        if (n < 100)
        {
            return n % 10 == 0 ? EnglishTens[n / 10] : EnglishTens[n / 10] + "-" + EnglishUnits[n % 10];
        }

        if (n < Thousand)
        {
            return Join(" and ", EnglishUnits[n / 100] + " hundred", Rest(n % 100, English));
        }

        var (size, name) = n < Million ? (Thousand, " thousand") : LargeEnglish(n);
        return Join(" ", English(n / size) + name, Rest(n % size, English));
    }
}
