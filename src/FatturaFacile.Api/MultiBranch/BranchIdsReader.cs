// <copyright file="BranchIdsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Api.MultiBranch;

/// <summary>
/// Reads the "branch_ids" of a query string: repeated, as "branch_ids[]" (or indexed), or as one comma separated value, which is how
/// the single page application sends a list.
/// </summary>
public static class BranchIdsReader
{
    private const string Name = "branch_ids";

    /// <summary>Reads the identifiers.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The distinct identifiers, or <see langword="null"/> when none is sent.</returns>
    /// <exception cref="RequestValidationException">A value is not a UUID.</exception>
    public static IReadOnlyList<Guid>? Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var raw = query
            .Where(static pair => string.Equals(pair.Key, Name, StringComparison.Ordinal) || pair.Key.StartsWith(Name + "[", StringComparison.Ordinal))
            .SelectMany(static pair => pair.Value)
            .SelectMany(static value => (value ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .ToList();
        if (raw.Count == 0)
        {
            return null;
        }

        var ids = new List<Guid>(raw.Count);
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        for (var index = 0; index < raw.Count; index++)
        {
            if (Guid.TryParseExact(raw[index], "D", out var id))
            {
                ids.Add(id);
            }
            else
            {
                errors[string.Create(CultureInfo.InvariantCulture, $"{Name}.{index}")] = ["The branch id field must be a valid UUID."];
            }
        }

        return errors.Count > 0 ? throw new RequestValidationException(errors) : [.. ids.Distinct()];
    }
}
