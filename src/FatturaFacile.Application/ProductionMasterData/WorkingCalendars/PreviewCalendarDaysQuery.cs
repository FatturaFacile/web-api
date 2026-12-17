// <copyright file="PreviewCalendarDaysQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Resolves the days of a window.</summary>
/// <param name="Id">The calendar.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record PreviewCalendarDaysQuery(Guid Id, string? From, string? To) : IQuery<IReadOnlyList<CalendarDayDto>>;
