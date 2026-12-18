// <copyright file="ListScheduleGroupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Lists the schedule groups by name, with the versions of their rules.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListScheduleGroupsQuery(GridRequest Grid) : IRequest<GridResult<ScheduleGroupDto>>;
