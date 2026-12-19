// <copyright file="ListTripsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Lists the business trips: every trip for a manager, the own trips for the others.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="UserId">The employee to narrow to (managers only).</param>
/// <param name="Status">The status to narrow to.</param>
/// <param name="DateFrom">Keeps the trips that end on or after the day.</param>
/// <param name="DateTo">Keeps the trips that start on or before the day.</param>
/// <param name="Search">Text searched in the number, the destination city and the purpose.</param>
public sealed record ListTripsQuery(GridRequest Grid, Guid? UserId, string? Status, DateOnly? DateFrom, DateOnly? DateTo, string? Search) : IRequest<GridResult<TravelTripDto>>;
