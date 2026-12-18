// <copyright file="ListTimeEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Lists the clock events of a user, oldest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The user, or null for the current user.</param>
/// <param name="From">The first local day, inclusive.</param>
/// <param name="To">The last local day, inclusive.</param>
/// <param name="IncludeDeleted">Whether deleted and replaced events are listed too.</param>
public sealed record ListTimeEventsQuery(GridRequest Grid, Guid? EmployeeId, DateOnly? From, DateOnly? To, bool IncludeDeleted) : IRequest<GridResult<ClockEventDto>>;
