// <copyright file="CustomFieldListQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.CustomFields;

/// <summary>
/// The "cf_filter" and "cf_sort" parameters of a list: "cf_filter[key]=value", "cf_filter[key]=gte:10",
/// "cf_filter[key][gte]=10", "cf_filter[key][in]=a,b" and "cf_sort=key" ("-key" for descending).
/// </summary>
public sealed partial record CustomFieldListQuery
{
    private const string Prefix = "cf_filter";

    /// <summary>Gets the comparisons.</summary>
    public IReadOnlyList<CustomFieldListCondition> Conditions { get; init; } = [];

    /// <summary>Gets the sort parameter.</summary>
    public string? Sort { get; init; }

    /// <summary>Gets a value indicating whether an operator outside the closed list was sent.</summary>
    public bool HasUnknownOperator { get; init; }

    /// <summary>Gets a value indicating whether "cf_filter" was sent without a key.</summary>
    public bool HasScalarFilter { get; init; }

    /// <summary>Gets a value indicating whether the list is neither filtered nor sorted.</summary>
    public bool IsEmpty => Conditions.Count == 0 && string.IsNullOrEmpty(Sort);

    [GeneratedRegex(@"^cf_filter\[(?<key>[^\[\]]*)\](\[(?<operator>[^\[\]]*)\])?(\[[0-9]*\])?\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FilterPattern { get; }

    /// <summary>Parses the parameters of a query string.</summary>
    /// <param name="query">The parameters.</param>
    /// <returns>The parsed parameters.</returns>
    public static CustomFieldListQuery Parse(IEnumerable<KeyValuePair<string, IReadOnlyList<string?>>> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var conditions = new Dictionary<(string Key, string Operator), List<string>>();
        string? sort = null;
        var unknown = false;
        var scalar = false;
        foreach (var (name, values) in query)
        {
            var match = FilterPattern.Match(name);
            if (string.Equals(name, "cf_sort", StringComparison.Ordinal))
            {
                sort = values.Count > 0 ? values[^1]?.Trim() : null;
            }
            else if (string.Equals(name, Prefix, StringComparison.Ordinal))
            {
                scalar = true;
            }
            else if (match.Success)
            {
                var key = match.Groups["key"].Value;
                foreach (var value in values)
                {
                    var (op, operand) = match.Groups["operator"] is { Success: true, Value.Length: > 0 } given
                        ? (given.Value, value ?? string.Empty)
                        : Split(value ?? string.Empty);
                    if (!CustomFieldCatalogs.FilterOperators.Contains(op, StringComparer.Ordinal))
                    {
                        unknown = true;
                        continue;
                    }

                    if (!conditions.TryGetValue((key, op), out var operands))
                    {
                        operands = [];
                        conditions[(key, op)] = operands;
                    }

                    operands.Add(operand);
                }
            }
        }

        return new CustomFieldListQuery
        {
            Conditions = [.. conditions.Select(c => new CustomFieldListCondition(c.Key.Key, c.Key.Operator, string.Join(',', c.Value)))],
            Sort = string.IsNullOrEmpty(sort) ? null : sort,
            HasUnknownOperator = unknown,
            HasScalarFilter = scalar,
        };
    }

    private static (string Operator, string Value) Split(string value)
    {
        var separator = value.IndexOf(':', StringComparison.Ordinal);
        var head = separator < 0 ? string.Empty : value[..separator];
        return CustomFieldCatalogs.FilterOperators.Contains(head, StringComparer.Ordinal) ? (head, value[(separator + 1)..]) : ("eq", value);
    }
}
