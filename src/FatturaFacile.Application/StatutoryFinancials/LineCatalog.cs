// <copyright file="LineCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The lines of one statement in one scheme, with the computation of the totals.</summary>
public sealed class LineCatalog
{
    private readonly Dictionary<string, LineDefinition> _lines = [with(StringComparer.Ordinal)];
    private readonly Dictionary<string, List<string>> _children = [with(StringComparer.Ordinal)];

    /// <summary>Initializes a new instance of the <see cref="LineCatalog"/> class.</summary>
    /// <param name="definitions">The lines of the statement.</param>
    /// <param name="scheme">The scheme.</param>
    public LineCatalog(IEnumerable<LineDefinition> definitions, string scheme)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        Lines = [.. definitions.Where(d => d.Schemes.Contains(scheme, StringComparer.Ordinal)).OrderBy(d => d.SortOrder)];
        foreach (var line in Lines)
        {
            _lines[line.Code] = line;
        }

        foreach (var line in Lines.Where(l => l.ParentCode is not null && _lines.ContainsKey(l.ParentCode)))
        {
            if (!_children.TryGetValue(line.ParentCode!, out var list))
            {
                _children[line.ParentCode!] = list = [];
            }

            list.Add(line.Code);
        }
    }

    /// <summary>Gets the lines by position.</summary>
    public IReadOnlyList<LineDefinition> Lines { get; }

    /// <summary>Gets the codes of the lines that carry amounts.</summary>
    public IEnumerable<LineDefinition> Leaves => Lines.Where(l => IsLeaf(l.Code));

    /// <summary>Tells whether the statement has a line.</summary>
    /// <param name="code">The line code.</param>
    /// <returns><see langword="true"/> when the scheme shows it.</returns>
    public bool Has(string code) => _lines.ContainsKey(code);

    /// <summary>Tells whether a line carries an amount of its own.</summary>
    /// <param name="code">The line code.</param>
    /// <returns><see langword="true"/> for a line without formula and children.</returns>
    public bool IsLeaf(string code) => _lines.TryGetValue(code, out var line) && line.Formula is null && !_children.ContainsKey(code);

    /// <summary>Finds the line of this scheme that takes the amounts of a line of the full catalogue.</summary>
    /// <param name="code">The line code.</param>
    /// <param name="all">The full catalogue.</param>
    /// <returns>The leaf, or <see langword="null"/>.</returns>
    public string? ResolveLeaf(string code, IReadOnlyDictionary<string, LineDefinition> all)
    {
        ArgumentNullException.ThrowIfNull(all);
        var cursor = code;
        for (var depth = 0; cursor is not null && depth < 12; depth++)
        {
            if (_lines.ContainsKey(cursor))
            {
                return IsLeaf(cursor) ? cursor : null;
            }

            cursor = all.TryGetValue(cursor, out var line) ? line.ParentCode : null;
        }

        return null;
    }

    /// <summary>Computes every line from the amounts of the leaves.</summary>
    /// <param name="leafAmounts">The amounts of the leaves.</param>
    /// <returns>The amounts of every line.</returns>
    internal IReadOnlyDictionary<string, decimal> Totals(IReadOnlyDictionary<string, decimal> leafAmounts)
    {
        ArgumentNullException.ThrowIfNull(leafAmounts);
        var totals = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var line in Lines)
        {
            _ = Total(line.Code, leafAmounts, totals);
        }

        return totals;
    }

    private decimal Total(string code, IReadOnlyDictionary<string, decimal> leafAmounts, Dictionary<string, decimal> totals)
    {
        if (!totals.TryGetValue(code, out var amount))
        {
            amount = SfMoney.Round(Sum(_lines[code], leafAmounts, totals));
            totals[code] = amount;
        }

        return amount;
    }

    private decimal Sum(LineDefinition line, IReadOnlyDictionary<string, decimal> leafAmounts, Dictionary<string, decimal> totals) =>
        line.Formula is null ? SumOfChildren(line.Code, leafAmounts, totals) : SumOfFormula(line.Formula, leafAmounts, totals);

    private decimal SumOfFormula(
        IReadOnlyList<IReadOnlyList<System.Text.Json.JsonElement>> formula,
        IReadOnlyDictionary<string, decimal> leafAmounts,
        Dictionary<string, decimal> totals) =>
        formula
            .Select(pair => (Component: pair[0].GetString()!, Sign: pair[1].GetInt32()))
            .Where(pair => _lines.ContainsKey(pair.Component))
            .Sum(pair => (pair.Sign >= 0 ? 1 : -1) * Total(pair.Component, leafAmounts, totals));

    private decimal SumOfChildren(string code, IReadOnlyDictionary<string, decimal> leafAmounts, Dictionary<string, decimal> totals) =>
        _children.TryGetValue(code, out var children)
            ? children.Sum(child => (_lines[child].Sign >= 0 ? 1 : -1) * Total(child, leafAmounts, totals))
            : leafAmounts.Of(code);
}
