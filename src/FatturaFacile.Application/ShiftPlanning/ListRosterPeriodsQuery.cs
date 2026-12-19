// <copyright file="ListRosterPeriodsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Lists the roster periods that overlap a window of dates, optionally of one type.</summary>
/// <param name="PeriodType">The type to keep (weekly or monthly), or null.</param>
/// <param name="From">The window starts on this day, or null.</param>
/// <param name="To">The window ends on this day, or null.</param>
public sealed record ListRosterPeriodsQuery(string? PeriodType, DateOnly? From, DateOnly? To) : IRequest<IReadOnlyList<RosterPeriodDto>>;
