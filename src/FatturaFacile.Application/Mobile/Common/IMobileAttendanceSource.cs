// <copyright file="IMobileAttendanceSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The attendance data of the bootstrap payload: the open clock-in, the work sites and the upcoming shifts. The default adapter
/// reads the work sites and the shifts of the company; a clock-in module can replace it to report the open entry as well.
/// </summary>
public interface IMobileAttendanceSource
{
    /// <summary>Reads the attendance of a user.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The attendance of the user.</returns>
    public Task<MobileAttendance> ReadAsync(Guid userId, CancellationToken cancellationToken);
}
