// <copyright file="SchoolBookingUsageChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// A workshop is in use while a school booking of the company holds a line for it.
/// </summary>
/// <param name="lines">The workshops of the school bookings.</param>
public sealed class SchoolBookingUsageChecker(IRepository<SchoolBookingWorkshop> lines) : IWorkshopUsageChecker
{
    /// <inheritdoc/>
    public Task<bool> IsUsedAsync(Guid workshopId, CancellationToken cancellationToken) =>
        lines.AnyAsync(l => l.WorkshopId == workshopId, cancellationToken);
}
