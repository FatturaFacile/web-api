// <copyright file="PortfolioSelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Portfolio;

/// <summary>Applies the portfolio filters to the projects.</summary>
public static class PortfolioSelection
{
    /// <summary>Filters.</summary>
    /// <param name="query">The projects.</param>
    /// <param name="filter">The filters.</param>
    /// <returns>The filtered projects.</returns>
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    public static IQueryable<PrjProject> Apply(IQueryable<PrjProject> query, PortfolioFilter filter)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(filter);
        if (filter.Status is { } status)
        {
            var statuses = status.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            query = query.Where(x => statuses.Contains(x.Status));
        }

        // Projects cannot be grouped into portfolios yet, so a portfolio filter matches nothing.
        if (filter.PortfolioId is not null)
        {
            query = query.Where(_ => false);
        }

        if (filter.HasPublicCodes)
        {
            query = query.Where(x => x.CupCode != null || x.CigCode != null);
        }

        if (filter.Search is { } search)
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x => (x.ProjectNumber + "\n" + x.Name + "\n" + (x.CupCode ?? string.Empty) + "\n" + (x.CigCode ?? string.Empty)).ToLower().Contains(term));
        }

        return Dated(Matching(query, filter), filter);
    }

    private static IQueryable<PrjProject> Matching(IQueryable<PrjProject> query, PortfolioFilter filter)
    {
        if (filter.ProjectType is { } type)
        {
            query = query.Where(x => x.ProjectType == type);
        }

        if (filter.SectorType is { } sector)
        {
            query = query.Where(x => x.SectorType == sector);
        }

        if (filter.BillingMethod is { } billing)
        {
            query = query.Where(x => x.BillingMethod == billing);
        }

        if (filter.ContactId is { } contact)
        {
            query = query.Where(x => x.ContactId == contact);
        }

        if (filter.ProjectManagerUserId is { } manager)
        {
            query = query.Where(x => x.ProjectManagerUserId == manager);
        }

        if (filter.HealthStatus is { } health)
        {
            query = query.Where(x => x.HealthStatus == health);
        }

        return query;
    }

    private static IQueryable<PrjProject> Dated(IQueryable<PrjProject> query, PortfolioFilter filter)
    {
        if (filter.From is { } from)
        {
            query = query.Where(x => x.PlannedEndDate >= from);
        }

        if (filter.To is { } to)
        {
            query = query.Where(x => x.PlannedStartDate <= to);
        }

        return query;
    }
}
