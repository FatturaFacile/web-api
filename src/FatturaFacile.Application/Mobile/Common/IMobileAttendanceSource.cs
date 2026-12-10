// <copyright file="IMobileAttendanceSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The attendance data of the bootstrap payload: the open clock-in, the work sites and the upcoming shifts. They belong to the
/// work site and shift endpoints of the second part of the module; until then the default adapter reports nothing.
/// </summary>
public interface IMobileAttendanceSource
{
    /// <summary>Reads the attendance of a user.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The attendance of the user.</returns>
    public Task<MobileAttendance> ReadAsync(Guid userId, CancellationToken cancellationToken);
}
