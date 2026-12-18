// <copyright file="IRpLeaveSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Where the approved leave, vacation and permissions of the employees come from.</summary>
public interface IRpLeaveSource
{
    /// <summary>Reads the approved leave that touches a window; rejected, cancelled and pending requests do not reduce capacity.</summary>
    /// <param name="employeeIds">The employees.</param>
    /// <param name="from">The first day of the window.</param>
    /// <param name="to">The last day of the window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The leave spans by employee.</returns>
    public Task<IReadOnlyDictionary<Guid, IReadOnlyList<RpLeaveSpan>>> ApprovedLeaveAsync(
        IReadOnlyCollection<Guid> employeeIds,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken);
}
