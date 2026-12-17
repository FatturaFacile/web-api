// <copyright file="NonconformitySelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Applies the filters of the non-conformity list.</summary>
public static class NonconformitySelection
{
    /// <summary>Filters the records.</summary>
    /// <param name="source">The records.</param>
    /// <param name="filters">The filters.</param>
    /// <param name="today">Today in the calendar of the company.</param>
    /// <returns>The filtered query.</returns>
    public static IQueryable<QualityNonconformity> Apply(IQueryable<QualityNonconformity> source, NonconformityFilters filters, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(filters);
        var query = source;
        if (!string.IsNullOrWhiteSpace(filters.Status))
        {
            query = query.Where(r => r.Status == filters.Status);
        }

        if (!string.IsNullOrWhiteSpace(filters.Source))
        {
            query = query.Where(r => r.Source == filters.Source);
        }

        if (!string.IsNullOrWhiteSpace(filters.Severity))
        {
            query = query.Where(r => r.Severity == filters.Severity);
        }

        if (!string.IsNullOrWhiteSpace(filters.Priority))
        {
            query = query.Where(r => r.Priority == filters.Priority);
        }

        if (!string.IsNullOrWhiteSpace(filters.OwnerId))
        {
            var owner = Guid.TryParse(filters.OwnerId, out var parsed) ? parsed : Guid.Empty;
            query = query.Where(r => r.OwnerId == owner);
        }

        if (Day(filters.From) is { } from)
        {
            query = query.Where(r => r.DetectedAt >= from);
        }

        if (Day(filters.To) is { } to)
        {
            query = query.Where(r => r.DetectedAt <= to);
        }

        var open = QualityVocabulary.OpenStatuses.ToList();
        if (filters.Overdue)
        {
            query = query.Where(r => open.Contains(r.Status) && r.DueDate != null && r.DueDate < today);
        }

        if (filters.Open)
        {
            query = query.Where(r => open.Contains(r.Status));
        }

        return string.IsNullOrWhiteSpace(filters.Search) ? query : Search(query, filters.Search.Trim().ToLowerInvariant());
    }

    private static DateOnly? Day(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<QualityNonconformity> Search(IQueryable<QualityNonconformity> query, string term) =>
        query.Where(r => r.Number.ToLower().Contains(term) || r.Title.ToLower().Contains(term) || (r.LotNumber != null && r.LotNumber.ToLower().Contains(term)));
}
