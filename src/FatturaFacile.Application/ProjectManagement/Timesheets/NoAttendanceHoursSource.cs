// <copyright file="NoAttendanceHoursSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>No attendance: the time clock is not migrated to the server model yet.</summary>
public sealed class NoAttendanceHoursSource : IAttendanceHoursSource
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<DateOnly, decimal>> ClockedHoursAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<DateOnly, decimal>>(new Dictionary<DateOnly, decimal>());
}
