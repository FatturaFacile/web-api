// <copyright file="PrintExpressionParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>
/// Parser of the expressions of a template (conditional visibility, calculated fields). It is a closed grammar, never evaluated as code: literals, data
/// paths (Document.Currency), the comparison operators, and/or/not (also &amp;&amp;, ||, !), arithmetic,
/// in [...] and the whitelisted functions round, abs, min and max. It checks the syntax and lists the data paths read.
/// </summary>
public sealed class PrintExpressionParser
{
    /// <summary>The longest expression.</summary>
    public const int MaxLength = 500;

    private const int MaxDepth = 20;

    private static readonly Dictionary<string, (int Min, int Max)> Functions = new(StringComparer.Ordinal)
    {
        ["round"] = (1, 2),
        ["abs"] = (1, 1),
        ["min"] = (2, 8),
        ["max"] = (2, 8),
    };

    private static readonly string[] Keywords = ["true", "false", "null"];
    private static readonly string[] WordOperators = ["and", "or", "not", "in"];
    private static readonly string[] Triple = ["===", "!=="];
    private static readonly string[] Double = ["==", "!=", "<=", ">=", "&&", "||", "<>"];

    private readonly List<(TokenKind Kind, string Text)> _tokens = [];
    private readonly List<string> _paths = [];
    private int _position;
    private int _depth;

    private enum TokenKind
    {
        Literal = 0,
        Identifier = 1,
        Operator = 2,
    }

    /// <summary>Parses an expression.</summary>
    /// <param name="expression">The text.</param>
    /// <returns>The distinct data paths the expression reads.</returns>
    /// <exception cref="PrintExpressionException">The text is not a valid expression.</exception>
    public IReadOnlyList<string> Paths(string expression)
    {
        ArgumentNullException.ThrowIfNull(expression);
        var text = expression.Trim();
        if (text.Length == 0)
        {
            throw new PrintExpressionException("empty");
        }

        if (text.Length > MaxLength)
        {
            throw new PrintExpressionException("too_long");
        }

        _tokens.Clear();
        _paths.Clear();
        _position = 0;
        _depth = 0;
        Tokenize(text);
        ParseOr();
        EnsureFullyParsed();
        return [.. _paths.Distinct(StringComparer.Ordinal)];
    }

    private static bool IsWordStart(char c) => char.IsAsciiLetter(c) || c == '_';

    private static bool IsWordPart(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';

    private void EnsureFullyParsed()
    {
        if (_position < _tokens.Count)
        {
            throw new PrintExpressionException("unexpected_token");
        }
    }

    private void Tokenize(string text)
    {
        var i = 0;
        while (i < text.Length)
        {
            var c = text[i];
            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            if (c is '\'' or '"')
            {
                var end = text.IndexOf(c.ToString(), i + 1, StringComparison.Ordinal);
                if (end < 0)
                {
                    throw new PrintExpressionException("unterminated_string");
                }

                _tokens.Add((TokenKind.Literal, string.Empty));
                i = end + 1;
                continue;
            }

            if (char.IsAsciiDigit(c) || (c == '.' && i + 1 < text.Length && char.IsAsciiDigit(text[i + 1])))
            {
                i = ReadNumber(text, i);
                continue;
            }

            i = IsWordStart(c) ? ReadWord(text, i) : ReadOperator(text, i);
        }
    }

    private int ReadNumber(string text, int start)
    {
        var i = start;
        while (i < text.Length && char.IsAsciiDigit(text[i]))
        {
            i++;
        }

        if (i < text.Length && text[i] == '.' && i + 1 < text.Length && char.IsAsciiDigit(text[i + 1]))
        {
            i++;
            while (i < text.Length && char.IsAsciiDigit(text[i]))
            {
                i++;
            }
        }

        _tokens.Add((TokenKind.Literal, string.Empty));
        return i;
    }

    private int ReadWord(string text, int start)
    {
        var i = start;
        while (true)
        {
            while (i < text.Length && IsWordPart(text[i]))
            {
                i++;
            }

            if (i + 1 < text.Length && text[i] == '.' && IsWordStart(text[i + 1]))
            {
                i++;
                continue;
            }

            break;
        }

        var word = text[start..i];
        var lower = word.ToLowerInvariant();
        if (Keywords.Contains(lower, StringComparer.Ordinal))
        {
            _tokens.Add((TokenKind.Literal, string.Empty));
        }
        else if (WordOperators.Contains(lower, StringComparer.Ordinal))
        {
            _tokens.Add((TokenKind.Operator, lower));
        }
        else
        {
            _tokens.Add((TokenKind.Identifier, word));
        }

        return i;
    }

    private int ReadOperator(string text, int i)
    {
        var three = i + 3 <= text.Length ? text.Substring(i, 3) : string.Empty;
        var two = i + 2 <= text.Length ? text.Substring(i, 2) : string.Empty;
        if (Triple.Contains(three, StringComparer.Ordinal))
        {
            _tokens.Add((TokenKind.Operator, three));
            return i + 3;
        }

        if (Double.Contains(two, StringComparer.Ordinal))
        {
            _tokens.Add((TokenKind.Operator, two switch { "&&" => "and", "||" => "or", "<>" => "!=", _ => two }));
            return i + 2;
        }

        if ("<>+-*/%()[],!".Contains(text[i], StringComparison.Ordinal))
        {
            _tokens.Add((TokenKind.Operator, text[i] == '!' ? "not" : text[i].ToString()));
            return i + 1;
        }

        throw new PrintExpressionException("unexpected_character");
    }

    private bool PeekOp(params string[] ops) =>
        _position < _tokens.Count && _tokens[_position].Kind == TokenKind.Operator && ops.Contains(_tokens[_position].Text, StringComparer.Ordinal);

    private void ExpectOp(string op)
    {
        if (!PeekOp(op))
        {
            throw new PrintExpressionException($"expected_{op}");
        }

        _position++;
    }

    private void Enter()
    {
        if (++_depth > MaxDepth)
        {
            throw new PrintExpressionException("too_deep");
        }
    }

    private void ParseOr()
    {
        Enter();
        ParseAnd();
        while (PeekOp("or"))
        {
            _position++;
            ParseAnd();
        }

        _depth--;
    }

    private void ParseAnd()
    {
        ParseEquality();
        while (PeekOp("and"))
        {
            _position++;
            ParseEquality();
        }
    }

    private void ParseEquality()
    {
        ParseRelational();
        while (PeekOp("==", "!=", "===", "!==", "in"))
        {
            var isIn = string.Equals(_tokens[_position].Text, "in", StringComparison.Ordinal);
            _position++;
            if (isIn)
            {
                ExpectOp("[");
                ParseList("]");
                ExpectOp("]");
            }
            else
            {
                ParseRelational();
            }
        }
    }

    private void ParseList(string closing)
    {
        if (PeekOp(closing))
        {
            return;
        }

        do
        {
            ParseOr();
        }
        while (PeekOp(",") && ++_position > 0);
    }

    private void ParseRelational()
    {
        ParseAdditive();
        while (PeekOp("<", "<=", ">", ">="))
        {
            _position++;
            ParseAdditive();
        }
    }

    private void ParseAdditive()
    {
        ParseMultiplicative();
        while (PeekOp("+", "-"))
        {
            _position++;
            ParseMultiplicative();
        }
    }

    private void ParseMultiplicative()
    {
        ParseUnary();
        while (PeekOp("*", "/", "%"))
        {
            _position++;
            ParseUnary();
        }
    }

    private void ParseUnary()
    {
        if (PeekOp("not", "-"))
        {
            _position++;
            Enter();
            ParseUnary();
            _depth--;
            return;
        }

        ParsePrimary();
    }

    private void ParsePrimary()
    {
        if (_position >= _tokens.Count)
        {
            throw new PrintExpressionException("unexpected_end");
        }

        var (kind, text) = _tokens[_position];
        if (kind == TokenKind.Operator && string.Equals(text, "(", StringComparison.Ordinal))
        {
            _position++;
            ParseOr();
            ExpectOp(")");
            return;
        }

        _position++;
        if (kind == TokenKind.Identifier)
        {
            ParseIdentifier(text);
        }
        else if (kind != TokenKind.Literal)
        {
            throw new PrintExpressionException("unexpected_token");
        }
    }

    private void ParseIdentifier(string name)
    {
        if (!PeekOp("("))
        {
            _paths.Add(name);
            return;
        }

        if (!Functions.TryGetValue(name.ToLowerInvariant(), out var arity))
        {
            throw new PrintExpressionException("function_not_allowed");
        }

        _position++;
        var count = 0;
        if (!PeekOp(")"))
        {
            do
            {
                ParseOr();
                count++;
            }
            while (PeekOp(",") && ++_position > 0);
        }

        ExpectOp(")");
        if (count < arity.Min || count > arity.Max)
        {
            throw new PrintExpressionException("wrong_arguments");
        }
    }
}
