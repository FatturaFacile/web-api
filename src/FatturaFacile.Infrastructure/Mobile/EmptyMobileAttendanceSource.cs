// <copyright file="EmptyMobileAttendanceSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Common;

namespace FatturaFacile.Infrastructure.Mobile;

/// <summary>
/// The default <see cref="IMobileAttendanceSource"/> until the work sites and the shifts of the second part of the module exist:
/// the bootstrap payload carries no open clock-in, no work site and no shift.
/// </summary>
public sealed class EmptyMobileAttendanceSource : IMobileAttendanceSource
{
    /// <inheritdoc/>
    public Task<MobileAttendance> ReadAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult(MobileAttendance.Empty);
}
