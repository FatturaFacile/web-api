// <copyright file="GridRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Grid;

/// <summary>
/// The grid part of a list request (Laravel "GridRequest" and "RequestedPerPage"). Query string contract:
/// "page", "per_page" (1..200, default 25), "sort_by" and "sort_dir=asc|desc", "filter[col][]=a&amp;filter[col][]=b"
/// ("__empty__" selects the empty cells), "filter_like[col]=text", "grid_group_by=col" and
/// "grid_values=col[&amp;grid_scope=filtered]" (distinct values with counts instead of a page).
/// </summary>
public sealed partial record GridRequest
{
    /// <summary>
    /// The filter token that selects the empty (null or blank) cells.
    /// </summary>
    public const string EmptyToken = "__empty__";

    /// <summary>
    /// The default page size.
    /// </summary>
    public const int DefaultPerPage = 25;

    /// <summary>
    /// The maximum page size.
    /// </summary>
    public const int MaxPerPage = 200;

    /// <summary>
    /// The maximum number of distinct values returned for a column.
    /// </summary>
    public const int ValuesLimit = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="GridRequest"/> class.
    /// </summary>
    /// <param name="page">The 1-based page; values below 1 become 1.</param>
    /// <param name="perPage">The page size; clamped to 1..<see cref="MaxPerPage"/>, non-positive values use <see cref="DefaultPerPage"/>.</param>
    public GridRequest(int page = 1, int perPage = DefaultPerPage)
    {
        Page = Math.Max(1, page);
        PerPage = ResolvePerPage(perPage, DefaultPerPage);
    }

    /// <summary>
    /// Gets an unfiltered, unsorted request for the first page.
    /// </summary>
    public static GridRequest Default { get; } = new();

    /// <summary>
    /// Gets the 1-based page.
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// Gets the page size.
    /// </summary>
    public int PerPage { get; init; }

    /// <summary>
    /// Gets the sort column, when any.
    /// </summary>
    public string? SortBy { get; init; }

    /// <summary>
    /// Gets the sort direction.
    /// </summary>
    public GridSortDirection SortDirection { get; init; }

    /// <summary>
    /// Gets the value-list filters: each column with the accepted values.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Filters { get; init; } =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

    /// <summary>
    /// Gets the case-insensitive "contains" filters.
    /// </summary>
    public IReadOnlyDictionary<string, string> Like { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>
    /// Gets the group column: rows are ordered by it first, over the whole dataset.
    /// </summary>
    public string? GroupBy { get; init; }

    /// <summary>
    /// Gets the column whose distinct values are requested instead of a page.
    /// </summary>
    public string? ValuesColumn { get; init; }

    /// <summary>
    /// Gets a value indicating whether the distinct values honor the filters ("grid_scope=filtered").
    /// </summary>
    public bool ValuesFiltered { get; init; }

    [GeneratedRegex(@"^[A-Za-z_][A-Za-z0-9_]*(\.[A-Za-z_][A-Za-z0-9_]*){0,3}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ColumnNamePattern { get; }

    [GeneratedRegex(@"^filter\[(?<column>[^\[\]]+)\](\[[^\[\]]*\])?$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FilterKeyPattern { get; }

    [GeneratedRegex(@"^filter_like\[(?<column>[^\[\]]+)\]$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LikeKeyPattern { get; }

    /// <summary>
    /// Parses the grid parameters of a query string.
    /// </summary>
    /// <param name="query">The query string parameters; a key may carry several values.</param>
    /// <param name="defaultPerPage">The page size used when "per_page" is missing or not positive.</param>
    /// <returns>The grid request.</returns>
    public static GridRequest Parse(IEnumerable<KeyValuePair<string, IReadOnlyList<string?>>> query, int defaultPerPage = DefaultPerPage)
    {
        ArgumentNullException.ThrowIfNull(query);

        var filters = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var like = new Dictionary<string, string>(StringComparer.Ordinal);
        var scalars = new Dictionary<string, string?>(StringComparer.Ordinal);

        foreach (var (key, values) in query)
        {
            var filterMatch = FilterKeyPattern.Match(key);
            var likeMatch = LikeKeyPattern.Match(key);
            if (filterMatch.Success)
            {
                AddFilterValues(filters, filterMatch.Groups["column"].Value, values);
            }
            else if (likeMatch.Success)
            {
                AddLike(like, likeMatch.Groups["column"].Value, values);
            }
            else
            {
                scalars[key] = values.Count > 0 ? values[^1] : null;
            }
        }

        var effectiveDefault = defaultPerPage > 0 ? Math.Min(defaultPerPage, MaxPerPage) : DefaultPerPage;
        return new GridRequest(ParseInt(scalars, "page", 1), ResolvePerPage(ParseInt(scalars, "per_page", effectiveDefault), effectiveDefault))
        {
            SortBy = ColumnParameter(scalars, "sort_by"),
            SortDirection = string.Equals(Scalar(scalars, "sort_dir")?.Trim(), "desc", StringComparison.OrdinalIgnoreCase)
                ? GridSortDirection.Descending
                : GridSortDirection.Ascending,
            Filters = filters.ToDictionary(f => f.Key, f => (IReadOnlyList<string>)f.Value.AsReadOnly(), StringComparer.Ordinal),
            Like = like,
            GroupBy = ColumnParameter(scalars, "grid_group_by"),
            ValuesColumn = ColumnParameter(scalars, "grid_values"),
            ValuesFiltered = string.Equals(Scalar(scalars, "grid_scope"), "filtered", StringComparison.Ordinal),
        };
    }

    /// <summary>
    /// Determines whether a value is an acceptable column name: an identifier optionally followed by up to three
    /// ".identifier" segments.
    /// </summary>
    /// <param name="value">The candidate.</param>
    /// <returns><see langword="true"/> when the value is a column name.</returns>
    public static bool IsColumnName(string? value) => value is not null && ColumnNamePattern.IsMatch(value);

    /// <summary>
    /// Gets the requested columns: filtered, searched, sorted and grouped.
    /// </summary>
    /// <returns>The distinct column names.</returns>
    public IReadOnlyList<string> Columns() =>
        [.. Filters.Keys.Concat(Like.Keys).Concat(new[] { SortBy, GroupBy }.OfType<string>()).Distinct(StringComparer.Ordinal)];

    private static int ResolvePerPage(int requested, int fallback) =>
        Math.Max(1, Math.Min(requested > 0 ? requested : fallback, MaxPerPage));

    private static void AddFilterValues(Dictionary<string, List<string>> filters, string column, IReadOnlyList<string?> values)
    {
        var accepted = values.Where(v => !string.IsNullOrEmpty(v)).Select(v => v!).ToList();
        if (!IsColumnName(column) || accepted.Count == 0)
        {
            return;
        }

        if (!filters.TryGetValue(column, out var list))
        {
            list = [];
            filters[column] = list;
        }

        list.AddRange(accepted);
    }

    private static void AddLike(Dictionary<string, string> like, string column, IReadOnlyList<string?> values)
    {
        var text = values.Count > 0 ? values[^1]?.Trim() : null;
        if (IsColumnName(column) && !string.IsNullOrEmpty(text))
        {
            like[column] = text;
        }
    }

    private static string? Scalar(Dictionary<string, string?> scalars, string name) =>
        scalars.TryGetValue(name, out var value) ? value : null;

    private static string? ColumnParameter(Dictionary<string, string?> scalars, string name)
    {
        var value = Scalar(scalars, name);
        return IsColumnName(value) ? value : null;
    }

    private static int ParseInt(Dictionary<string, string?> scalars, string name, int fallback) =>
        int.TryParse(Scalar(scalars, name), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : fallback;
}
