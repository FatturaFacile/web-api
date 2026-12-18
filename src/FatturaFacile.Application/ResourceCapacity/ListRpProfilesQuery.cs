// <copyright file="ListRpProfilesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Lists the skill matrix.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The employee filter.</param>
/// <param name="SkillId">The skill filter.</param>
public sealed record ListRpProfilesQuery(GridRequest Grid, string? EmployeeId, string? SkillId) : IQuery<GridResult<RpProfileDto>>;
