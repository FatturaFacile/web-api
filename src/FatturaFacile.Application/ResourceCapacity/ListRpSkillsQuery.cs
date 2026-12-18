// <copyright file="ListRpSkillsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Lists the skill taxonomy, ordered by category and name.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Category">The category filter.</param>
public sealed record ListRpSkillsQuery(GridRequest Grid, string? Category) : IQuery<GridResult<RpSkillDto>>;
