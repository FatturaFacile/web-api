// <copyright file="IWorkshopUsageChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Tells whether a school booking uses a workshop.
/// </summary>
public interface IWorkshopUsageChecker
{
    /// <summary>Tells whether the workshop is booked.</summary>
    /// <param name="workshopId">The workshop.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a booking uses it.</returns>
    public Task<bool> IsUsedAsync(Guid workshopId, CancellationToken cancellationToken);
}
