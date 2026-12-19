// <copyright file="PublicJobOpenings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Selects the openings the public careers page shows.</summary>
public static class PublicJobOpenings
{
    /// <summary>Gets the condition of a public opening: published (never internal only) and not past its closing day.</summary>
    /// <param name="today">The current day.</param>
    /// <returns>The condition.</returns>
    public static Expression<Func<JobOpening, bool>> Predicate(DateOnly today) =>
        x => x.Status == JobOpeningStatuses.Published && (x.ClosesAt == null || x.ClosesAt >= today);

    /// <summary>Keeps the public openings of a query.</summary>
    /// <param name="openings">The openings of the active company.</param>
    /// <param name="today">The current day.</param>
    /// <returns>The public openings.</returns>
    public static IQueryable<JobOpening> Of(IQueryable<JobOpening> openings, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(openings);
        return openings.Where(Predicate(today));
    }
}
