// <copyright file="FormulaParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>
/// A recursive descent parser of the arithmetic of calculated measures. Only numbers, measure keys, + - * / ( ) and a few
/// functions exist: nothing is ever evaluated as code.
/// </summary>
public sealed partial class FormulaParser
{
    /// <summary>The longest formula.</summary>
    public const int MaxLength = 500;

    private const int MaxTokens = 150;

    private const int MaxDepth = 20;

    private readonly List<string> _tokens;

    private int _position;

    private FormulaParser(List<string> tokens)
    {
        _tokens = tokens;
    }

    /// <summary>Gets the names of the functions.</summary>
    public static IReadOnlyList<string> Functions { get; } = ["ABS", "ROUND", "COALESCE", "NULLIF"];

    [GeneratedRegex(@"\G(?:\s+|(?<token>\d*\.?\d+|[A-Za-z_][A-Za-z0-9_]*|[-+*/(),]))", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TokenPattern { get; }

    [GeneratedRegex(@"\A[a-z][a-z0-9_]{0,40}\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ReferencePattern { get; }

    /// <summary>Parses a formula.</summary>
    /// <param name="formula">The formula.</param>
    /// <returns>The tree.</returns>
    /// <exception cref="FormatException">When the formula is not valid.</exception>
    public static FormulaNode Parse(string formula)
    {
        ArgumentNullException.ThrowIfNull(formula);
        var parser = new FormulaParser(Tokenize(formula));
        var tree = parser.Expression(0);
        return parser._position == parser._tokens.Count
            ? tree
            : throw new FormatException($"Unexpected token \"{parser._tokens[parser._position]}\".");
    }

    /// <summary>The measures a tree reads.</summary>
    /// <param name="node">The tree.</param>
    /// <returns>The keys.</returns>
    public static IEnumerable<string> References(FormulaNode node)
    {
        ArgumentNullException.ThrowIfNull(node);
        return node.Kind == FormulaNodeKind.Reference ? [node.Text] : node.Arguments.SelectMany(References);
    }

    private static List<string> Tokenize(string source)
    {
        if (source.Length is 0 or > MaxLength)
        {
            throw new FormatException($"The formula must have between 1 and {MaxLength} characters.");
        }

        var tokens = new List<string>();
        var position = 0;
        while (position < source.Length)
        {
            var match = TokenPattern.Match(source, position);
            if (!match.Success)
            {
                throw new FormatException($"Character \"{source[position]}\" is not allowed in a formula.");
            }

            position += match.Length;
            if (match.Groups["token"].Success)
            {
                tokens.Add(match.Groups["token"].Value);
            }

            if (tokens.Count > MaxTokens)
            {
                throw new FormatException("The formula is too long.");
            }
        }

        return tokens;
    }

    private static FormulaNode Reference(string token) =>
        ReferencePattern.IsMatch(token)
            ? Node(FormulaNodeKind.Reference, token)
            : throw new FormatException($"Invalid reference \"{token}\".");

    private static FormulaNode Node(FormulaNodeKind kind, string text, params FormulaNode[] arguments) => new(kind, text, arguments);

    private static void Guard(int depth)
    {
        if (depth > MaxDepth)
        {
            throw new FormatException("The formula is nested too deeply.");
        }
    }

    private bool Is(string token) => _position < _tokens.Count && string.Equals(_tokens[_position], token, StringComparison.Ordinal);

    private void Expect(string token)
    {
        if (!Is(token))
        {
            throw new FormatException($"Expected \"{token}\".");
        }

        _position++;
    }

    private FormulaNode Expression(int depth)
    {
        Guard(depth);
        var left = Term(depth);
        while (Is("+") || Is("-"))
        {
            var op = _tokens[_position++];
            left = Node(FormulaNodeKind.Binary, op, left, Term(depth));
        }

        return left;
    }

    private FormulaNode Term(int depth)
    {
        var left = Factor(depth);
        while (Is("*") || Is("/"))
        {
            var op = _tokens[_position++];
            left = Node(FormulaNodeKind.Binary, op, left, Factor(depth));
        }

        return left;
    }

    private FormulaNode Factor(int depth)
    {
        Guard(depth);
        if (_position >= _tokens.Count)
        {
            throw new FormatException("The formula ends unexpectedly.");
        }

        var token = _tokens[_position++];
        if (string.Equals(token, "-", StringComparison.Ordinal))
        {
            return Node(FormulaNodeKind.Negate, token, Factor(depth + 1));
        }

        if (string.Equals(token, "(", StringComparison.Ordinal))
        {
            var inner = Expression(depth + 1);
            Expect(")");
            return inner;
        }

        // Anything else is a function or a measure: both are checked against their own allow list.
        return char.IsAsciiDigit(token[0]) || token[0] == '.' ? Node(FormulaNodeKind.Number, token) : Named(token, depth);
    }

    private FormulaNode Named(string token, int depth) => Is("(") ? Call(token.ToUpperInvariant(), depth) : Reference(token);

    private FormulaNode Call(string name, int depth)
    {
        if (!Functions.Contains(name, StringComparer.Ordinal))
        {
            throw new FormatException($"Function \"{name}\" is not allowed.");
        }

        Expect("(");
        var arguments = new List<FormulaNode> { Expression(depth + 1) };
        while (Is(","))
        {
            _position++;
            arguments.Add(Expression(depth + 1));
        }

        Expect(")");
        var (minimum, maximum) = name switch
        {
            "ABS" => (1, 1),
            "ROUND" => (1, 2),
            "COALESCE" => (2, 8),
            _ => (2, 2),
        };
        return arguments.Count >= minimum && arguments.Count <= maximum
            ? new FormulaNode(FormulaNodeKind.Call, name, arguments)
            : throw new FormatException(string.Create(CultureInfo.InvariantCulture, $"Function {name} takes between {minimum} and {maximum} arguments."));
    }
}
