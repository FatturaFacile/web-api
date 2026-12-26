// <copyright file="FormulaTokenizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Formula;

/// <summary>Splits a formula into tokens.</summary>
public static class FormulaTokenizer
{
    private static readonly string[] Pairs = ["==", "!=", "<=", ">=", "&&", "||", "<>"];

    /// <summary>Splits the source.</summary>
    /// <param name="source">The formula.</param>
    /// <returns>The tokens.</returns>
    /// <exception cref="FormulaException">A character or literal is not allowed.</exception>
    public static IReadOnlyList<FormulaToken> Tokenize(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var tokens = new List<FormulaToken>();
        var index = 0;
        while (index < source.Length)
        {
            var current = source[index];
            index = current switch
            {
                _ when char.IsWhiteSpace(current) => index + 1,
                _ when StartsNumber(source, index) => Number(source, index, tokens),
                '"' or '\'' => Quoted(source, index, tokens),
                _ when char.IsAsciiLetter(current) || current == '_' => Word(source, index, tokens),
                _ => Symbol(source, index, tokens),
            };
        }

        return tokens;
    }

    private static bool StartsNumber(string source, int index) =>
        char.IsAsciiDigit(source[index]) || (source[index] == '.' && index + 1 < source.Length && char.IsAsciiDigit(source[index + 1]));

    private static int Number(string source, int start, List<FormulaToken> tokens)
    {
        var index = start;
        while (index < source.Length && (char.IsAsciiDigit(source[index]) || source[index] == '.'))
        {
            index++;
        }

        var number = source[start..index];
        if (number.AsSpan().Count('.') > 1)
        {
            throw new FormulaException("bad_number");
        }

        tokens.Add(new FormulaToken(FormulaTokenKind.Number, number));
        return index;
    }

    private static int Quoted(string source, int start, List<FormulaToken> tokens)
    {
        var end = source.IndexOf(source[start].ToString(), start + 1, StringComparison.Ordinal);
        if (end < 0)
        {
            throw new FormulaException("unterminated_string");
        }

        tokens.Add(new FormulaToken(FormulaTokenKind.Text, source[(start + 1)..end]));
        return end + 1;
    }

    private static int Word(string source, int start, List<FormulaToken> tokens)
    {
        var index = start;
        while (index < source.Length && (char.IsAsciiLetterOrDigit(source[index]) || source[index] is '_' or '.'))
        {
            index++;
        }

        var word = source[start..index];
        tokens.Add(Classify(word));
        return index;
    }

    private static FormulaToken Classify(string word)
    {
        foreach (var keyword in (string[])["and", "or", "not"])
        {
            if (string.Equals(word, keyword, StringComparison.OrdinalIgnoreCase))
            {
                return new FormulaToken(FormulaTokenKind.Operator, keyword);
            }
        }

        foreach (var literal in (string[])["true", "false", "null"])
        {
            if (string.Equals(word, literal, StringComparison.OrdinalIgnoreCase))
            {
                return new FormulaToken(FormulaTokenKind.Literal, literal);
            }
        }

        return new FormulaToken(FormulaTokenKind.Identifier, word);
    }

    private static int Symbol(string source, int start, List<FormulaToken> tokens)
    {
        if (start + 1 < source.Length)
        {
            var two = source.Substring(start, 2);
            if (Pairs.Contains(two, StringComparer.Ordinal))
            {
                var mapped = two switch
                {
                    "&&" => "and",
                    "||" => "or",
                    "<>" => "!=",
                    _ => two,
                };
                tokens.Add(new FormulaToken(FormulaTokenKind.Operator, mapped));
                return start + 2;
            }
        }

        var single = source[start];
        if (!"+-*/%()<>=!,".Contains(single, StringComparison.Ordinal))
        {
            throw new FormulaException("unexpected_character");
        }

        tokens.Add(new FormulaToken(FormulaTokenKind.Operator, single == '=' ? "==" : single.ToString()));
        return start + 1;
    }
}
