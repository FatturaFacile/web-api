// <copyright file="NoSchoolBookingUsageChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Default until the school bookings are ported: no workshop is booked.
/// </summary>
public sealed class NoSchoolBookingUsageChecker : IWorkshopUsageChecker
{
    /// <inheritdoc/>
    public Task<bool> IsUsedAsync(Guid workshopId, CancellationToken cancellationToken) => Task.FromResult(false);
}
