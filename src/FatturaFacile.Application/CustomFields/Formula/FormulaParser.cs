// <copyright file="FormulaParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Formula;

/// <summary>
/// Recursive descent parser of the closed formula grammar (lowest to highest precedence: or, and, comparison, + -,
/// * / %, unary - !, primary). Nothing but the values of the context can be read, so a formula cannot run code.
/// </summary>
public sealed class FormulaParser
{
    /// <summary>The longest formula accepted.</summary>
    public const int MaxLength = 1000;

    private const int MaxDepth = 40;

    private readonly IReadOnlyList<FormulaToken> _tokens;
    private readonly List<string> _variables = [];
    private int _position;
    private int _depth;

    private FormulaParser(IReadOnlyList<FormulaToken> tokens)
    {
        _tokens = tokens;
    }

    /// <summary>Parses a formula.</summary>
    /// <param name="source">The formula.</param>
    /// <returns>The parsed formula.</returns>
    /// <exception cref="FormulaException">The formula is not valid.</exception>
    public static FormulaExpression Parse(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (string.IsNullOrWhiteSpace(source))
        {
            throw new FormulaException("empty");
        }

        if (source.Length > MaxLength)
        {
            throw new FormulaException("too_long");
        }

        var parser = new FormulaParser(FormulaTokenizer.Tokenize(source));
        var root = parser.Or();
        return parser._position < parser._tokens.Count
            ? throw new FormulaException("unexpected_token")
            : new FormulaExpression(root, [.. parser._variables.Distinct(StringComparer.Ordinal)]);
    }

    private static object? Literal(string value) => value switch
    {
        "true" => true,
        "false" => false,
        _ => null,
    };

    private static Func<IReadOnlyDictionary<string, object?>, object?> Constant(object? value) => _ => value;

    private static Func<IReadOnlyDictionary<string, object?>, object?> Binary(
        string op,
        Func<IReadOnlyDictionary<string, object?>, object?> left,
        Func<IReadOnlyDictionary<string, object?>, object?> right) =>
        c => FormulaValues.Apply(op, left(c), right(c));

    private Func<IReadOnlyDictionary<string, object?>, object?> Or()
    {
        var node = And();
        while (Accept("or") is not null)
        {
            var left = node;
            var right = And();
            node = c => FormulaValues.IsTruthy(left(c)) || FormulaValues.IsTruthy(right(c));
        }

        return node;
    }

    private Func<IReadOnlyDictionary<string, object?>, object?> And()
    {
        var node = Comparison();
        while (Accept("and") is not null)
        {
            var left = node;
            var right = Comparison();
            node = c => FormulaValues.IsTruthy(left(c)) && FormulaValues.IsTruthy(right(c));
        }

        return node;
    }

    private Func<IReadOnlyDictionary<string, object?>, object?> Comparison()
    {
        var node = Additive();
        while (Accept("==", "!=", "<=", ">=", "<", ">") is { } op)
        {
            node = Binary(op, node, Additive());
        }

        return node;
    }

    private Func<IReadOnlyDictionary<string, object?>, object?> Additive()
    {
        var node = Multiplicative();
        while (Accept("+", "-") is { } op)
        {
            node = Binary(op, node, Multiplicative());
        }

        return node;
    }

    private Func<IReadOnlyDictionary<string, object?>, object?> Multiplicative()
    {
        var node = Unary();
        while (Accept("*", "/", "%") is { } op)
        {
            node = Binary(op, node, Unary());
        }

        return node;
    }

    private Func<IReadOnlyDictionary<string, object?>, object?> Unary()
    {
        if (Accept("-") is not null)
        {
            var operand = Unary();
            return c => -FormulaValues.ToNumber(operand(c));
        }

        if (Accept("!", "not") is not null)
        {
            var operand = Unary();
            return c => !FormulaValues.IsTruthy(operand(c));
        }

        return Primary();
    }

    private Func<IReadOnlyDictionary<string, object?>, object?> Primary()
    {
        if (++_depth > MaxDepth)
        {
            throw new FormulaException("too_deep");
        }

        if (_position >= _tokens.Count)
        {
            throw new FormulaException("unexpected_end");
        }

        var token = _tokens[_position++];
        var node = token.Kind switch
        {
            FormulaTokenKind.Number => Constant(FormulaValues.ToNumber(token.Value)),
            FormulaTokenKind.Text => Constant(token.Value),
            FormulaTokenKind.Literal => Constant(Literal(token.Value)),
            FormulaTokenKind.Identifier => Identifier(token.Value),
            FormulaTokenKind.Operator => Group(token.Value),
            _ => throw new FormulaException("unexpected_token"),
        };
        _depth--;
        return node;
    }

    private Func<IReadOnlyDictionary<string, object?>, object?> Identifier(string name)
    {
        if (Accept("(") is null)
        {
            _variables.Add(name);
            return c => FormulaValues.Lookup(c, name);
        }

        var function = FormulaFunctions.All.FirstOrDefault(f => string.Equals(f, name, StringComparison.OrdinalIgnoreCase))
            ?? throw new FormulaException("unknown_function");
        var arguments = new List<Func<IReadOnlyDictionary<string, object?>, object?>>();
        if (Accept(")") is null)
        {
            do
            {
                arguments.Add(Or());
            }
            while (Accept(",") is not null);

            if (Accept(")") is null)
            {
                throw new FormulaException("missing_parenthesis");
            }
        }

        return FormulaFunctions.Bind(function, arguments);
    }

    private Func<IReadOnlyDictionary<string, object?>, object?> Group(string op)
    {
        if (!string.Equals(op, "(", StringComparison.Ordinal))
        {
            throw new FormulaException("unexpected_token");
        }

        var node = Or();
        return Accept(")") is null ? throw new FormulaException("missing_parenthesis") : node;
    }

    private string? Accept(params ReadOnlySpan<string> operators)
    {
        if (_position >= _tokens.Count || _tokens[_position].Kind != FormulaTokenKind.Operator)
        {
            return null;
        }

        var value = _tokens[_position].Value;
        foreach (var candidate in operators)
        {
            if (string.Equals(candidate, value, StringComparison.Ordinal))
            {
                _position++;
                return value;
            }
        }

        return null;
    }
}
