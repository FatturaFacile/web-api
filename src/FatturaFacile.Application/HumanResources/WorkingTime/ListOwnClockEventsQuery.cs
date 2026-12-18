// <copyright file="ListOwnClockEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Lists the own clock events, oldest first (read-only self-service access, CJEU C-55/18).</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="From">The first local day, inclusive.</param>
/// <param name="To">The last local day, inclusive.</param>
public sealed record ListOwnClockEventsQuery(GridRequest Grid, DateOnly? From, DateOnly? To) : IRequest<GridResult<ClockEventDto>>;
