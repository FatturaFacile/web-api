// <copyright file="JobFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>The filters of the list of jobs (Laravel "JobController@index"): "status" and "cost_center_id".</summary>
/// <param name="Status">The status to keep.</param>
/// <param name="CostCenterId">The cost center to keep.</param>
public sealed record JobFilter(string? Status = null, string? CostCenterId = null)
{
    /// <summary>Narrows a selection with the filters that were sent; the values were validated.</summary>
    /// <param name="query">The selection.</param>
    /// <returns>The narrowed selection.</returns>
    public IQueryable<ControllingJob> Apply(IQueryable<ControllingJob> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var narrowed = query;
        if (!string.IsNullOrWhiteSpace(Status))
        {
            narrowed = narrowed.Where(j => j.Status == Status);
        }

        if (Guid.TryParse(CostCenterId, out var center))
        {
            narrowed = narrowed.Where(j => j.CostCenterId == center);
        }

        return narrowed;
    }
}
