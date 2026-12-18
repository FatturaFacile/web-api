// <copyright file="ListHolidayCalendarsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Lists the holiday calendars, latest year first, optionally for one country, year or canton or province.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Country">The country filter.</param>
/// <param name="Year">The year filter.</param>
/// <param name="CantonOrProvinceCode">The canton or province filter.</param>
public sealed record ListHolidayCalendarsQuery(GridRequest Grid, string? Country, int? Year, string? CantonOrProvinceCode) : IRequest<GridResult<LmHolidayCalendarDto>>;
