// <copyright file="ListWorkingCalendarsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkingCalendars;

/// <summary>Lists the working calendars.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListWorkingCalendarsQuery(GridRequest Grid) : IQuery<GridResult<WorkingCalendarDto>>;
