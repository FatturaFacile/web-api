// <copyright file="ListConditionReadingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Lists the condition readings of an asset.</summary>
/// <param name="AssetId">The asset.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="RuleId">The rule.</param>
/// <param name="Status">The evaluation.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ListConditionReadingsQuery(Guid AssetId, GridRequest Grid, Guid? RuleId, string? Status, DateOnly? From, DateOnly? To) : IRequest<GridResult<ConditionReadingDto>>;
