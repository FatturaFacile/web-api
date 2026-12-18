// <copyright file="DailyValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>What the record of a day says.</summary>
/// <param name="WorkedMinutes">The worked minutes.</param>
/// <param name="StartTime">The start, in UTC.</param>
/// <param name="EndTime">The end, in UTC.</param>
/// <param name="Note">The note.</param>
/// <param name="WorkLocation">The work location, when sent.</param>
/// <param name="WorkLocationNote">The note on the work location.</param>
public sealed record DailyValues(
    int WorkedMinutes,
    DateTime? StartTime,
    DateTime? EndTime,
    string? Note,
    Optional<string?> WorkLocation,
    Optional<string?> WorkLocationNote);
