// <copyright file="CapaSelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Applies the filters of the action list.</summary>
public static class CapaSelection
{
    /// <summary>Filters the actions.</summary>
    /// <param name="source">The actions.</param>
    /// <param name="filters">The filters.</param>
    /// <param name="today">The current day.</param>
    /// <returns>The filtered query.</returns>
    public static IQueryable<QualityCapaAction> Apply(IQueryable<QualityCapaAction> source, CapaFilters filters, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(filters);
        var query = source;
        if (!string.IsNullOrWhiteSpace(filters.Status))
        {
            query = query.Where(a => a.Status == filters.Status);
        }

        if (!string.IsNullOrWhiteSpace(filters.Type))
        {
            query = query.Where(a => a.Type == filters.Type);
        }

        if (!string.IsNullOrWhiteSpace(filters.NonconformityId))
        {
            Guid? record = Guid.TryParse(filters.NonconformityId, out var parsed) ? parsed : Guid.Empty;
            query = query.Where(a => a.NonconformityId == record);
        }

        if (!string.IsNullOrWhiteSpace(filters.OwnerId))
        {
            var owner = Guid.TryParse(filters.OwnerId, out var parsed) ? parsed : Guid.Empty;
            query = query.Where(a => a.OwnerId == owner);
        }

        if (filters.Overdue)
        {
            var pending = QualityVocabulary.PendingActionStatuses.ToList();
            query = query.Where(a => pending.Contains(a.Status) && a.DueDate < today);
        }

        if (filters.PendingVerification || filters.VerificationOverdue)
        {
            query = query.Where(a => a.Status == QualityVocabulary.Completed);
        }

        if (filters.VerificationOverdue)
        {
            query = query.Where(a => a.EffectivenessCheckDueDate != null && a.EffectivenessCheckDueDate < today);
        }

        return string.IsNullOrWhiteSpace(filters.Search) ? query : Search(query, filters.Search.Trim().ToLowerInvariant());
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<QualityCapaAction> Search(IQueryable<QualityCapaAction> query, string term) =>
        query.Where(a => a.Number.ToLower().Contains(term) || a.Title.ToLower().Contains(term));
}
