// <copyright file="ListConditionRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Lists the condition rules by name.</summary>
/// <param name="Grid">The paging and sorting.</param>
/// <param name="AssetId">Only the rules of this asset.</param>
/// <param name="IsActive">Only watched or unwatched rules.</param>
/// <param name="Search">Part of the name or parameter.</param>
public sealed record ListConditionRulesQuery(GridRequest Grid, Guid? AssetId, bool? IsActive, string? Search) : IRequest<GridResult<ConditionRuleDto>>;
