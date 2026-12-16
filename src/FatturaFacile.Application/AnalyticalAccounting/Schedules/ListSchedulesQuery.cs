// <copyright file="ListSchedulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Lists the step-down schedules by name, a page at a time, with their steps.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListSchedulesQuery(GridRequest Grid) : IQuery<GridResult<ScheduleDto>>;
