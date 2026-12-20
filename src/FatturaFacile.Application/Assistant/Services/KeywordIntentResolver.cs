// <copyright file="KeywordIntentResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Assistant.Services;

/// <summary>
/// Local intent resolver: the longest keyword found in the question wins. Nothing leaves the installation.
/// </summary>
public sealed partial class KeywordIntentResolver : IIntentResolver
{
    /// <inheritdoc/>
    public string Name => "keywords";

    [GeneratedRegex(@"\b(?<val>20\d{2})\b", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking | RegexOptions.ExplicitCapture)]
    private static partial Regex YearRegex { get; }

    [GeneratedRegex(@"\b(?:top|primi|prime|first|erste)\s+(?<val>\d{1,2})\b", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking | RegexOptions.ExplicitCapture)]
    private static partial Regex LimitRegex { get; }

    [GeneratedRegex(@"\b(?<val>\d{1,3})\s*(?:giorni|days|tage|jours)\b", RegexOptions.CultureInvariant | RegexOptions.NonBacktracking | RegexOptions.ExplicitCapture)]
    private static partial Regex DaysRegex { get; }

    /// <inheritdoc/>
    public Task<ResolvedIntent?> ResolveAsync(
        Guid tenantId,
        string question,
        IReadOnlyList<ICatalogueQuery> queries,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(question);
        ArgumentNullException.ThrowIfNull(queries);

        var text = question.ToLowerInvariant();
        string? bestKey = null;
        var bestLength = 0;

        foreach (var query in queries)
        {
            foreach (var keyword in query.Keywords)
            {
                if (keyword.Length > bestLength && text.Contains(keyword, StringComparison.Ordinal))
                {
                    bestKey = query.Key;
                    bestLength = keyword.Length;
                }
            }
        }

        var result = bestKey is null
            ? null
            : new ResolvedIntent(bestKey, ExtractParameters(text));

        return Task.FromResult(result);
    }

    private static Dictionary<string, object?> ExtractParameters(string text)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal);

        var yearMatch = YearRegex.Match(text);
        if (yearMatch.Success && int.TryParse(yearMatch.Groups["val"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var year))
        {
            parameters["year"] = year;
        }

        var limitMatch = LimitRegex.Match(text);
        if (limitMatch.Success && int.TryParse(limitMatch.Groups["val"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var limit))
        {
            parameters["limit"] = limit;
        }

        var daysMatch = DaysRegex.Match(text);
        if (daysMatch.Success && int.TryParse(daysMatch.Groups["val"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var days))
        {
            parameters["days"] = days;
        }

        return parameters;
    }
}
