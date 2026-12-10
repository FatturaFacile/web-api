// <copyright file="MobileAttendance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The attendance section of the bootstrap payload; each entry is a ready-made object with snake_case keys.
/// </summary>
/// <param name="OpenEntry">The open clock-in of the user, or <see langword="null"/>.</param>
/// <param name="WorkSites">The active work sites.</param>
/// <param name="UpcomingShifts">The shifts of the user in the next seven days, at most fourteen.</param>
public sealed record MobileAttendance(
    IReadOnlyDictionary<string, object?>? OpenEntry,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> WorkSites,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> UpcomingShifts)
{
    /// <summary>Gets the attendance of a user that has nothing to report.</summary>
    public static MobileAttendance Empty { get; } = new(OpenEntry: null, WorkSites: [], UpcomingShifts: []);
}
