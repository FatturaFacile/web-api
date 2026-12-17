// <copyright file="IAttendanceHoursSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The clocked attendance compared with the project hours.</summary>
public interface IAttendanceHoursSource
{
    /// <summary>Reads the clocked hours of a person.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The hours of the days with attendance.</returns>
    public Task<IReadOnlyDictionary<DateOnly, decimal>> ClockedHoursAsync(Guid userId, DateOnly from, DateOnly to, CancellationToken cancellationToken);
}
