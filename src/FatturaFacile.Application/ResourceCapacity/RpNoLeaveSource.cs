// <copyright file="RpNoLeaveSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The leave source until the leave management module is migrated: nobody is on leave.</summary>
public sealed class RpNoLeaveSource : IRpLeaveSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<Guid, IReadOnlyList<RpLeaveSpan>>> ApprovedLeaveAsync(
        IReadOnlyCollection<Guid> employeeIds,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<Guid, IReadOnlyList<RpLeaveSpan>>>(new Dictionary<Guid, IReadOnlyList<RpLeaveSpan>>());
}
