// <copyright file="CenterFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>The filters of the list of centers (Laravel "CenterController@index"): "center_type", "category" and "is_active".</summary>
/// <param name="CenterType">The type to keep.</param>
/// <param name="Category">The category to keep.</param>
/// <param name="IsActive">The flag that keeps the active ("true", "1") or the inactive centers.</param>
public sealed record CenterFilter(string? CenterType = null, string? Category = null, string? IsActive = null)
{
    /// <summary>Narrows a selection with the filters that were sent.</summary>
    /// <param name="query">The selection.</param>
    /// <returns>The narrowed selection.</returns>
    public IQueryable<AnalyticalCenter> Apply(IQueryable<AnalyticalCenter> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var narrowed = query;
        if (!string.IsNullOrWhiteSpace(CenterType))
        {
            narrowed = narrowed.Where(c => c.CenterType == CenterType);
        }

        if (!string.IsNullOrWhiteSpace(Category))
        {
            narrowed = narrowed.Where(c => c.Category == Category);
        }

        if (!string.IsNullOrWhiteSpace(IsActive))
        {
            var active = AnalyticalJson.IsOn(IsActive);
            narrowed = narrowed.Where(c => c.IsActive == active);
        }

        return narrowed;
    }
}
