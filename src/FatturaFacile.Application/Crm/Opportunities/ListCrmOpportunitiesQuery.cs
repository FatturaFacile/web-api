// <copyright file="ListCrmOpportunitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Lists the deals.</summary>
/// <param name="Grid">The grid.</param>
/// <param name="PipelineId">The pipeline id.</param>
/// <param name="OwnerUserId">The owner user id.</param>
/// <param name="Status">The status.</param>
/// <param name="ForecastCategory">The forecast category.</param>
/// <param name="StageCode">The stage code.</param>
/// <param name="Search">The search.</param>
public sealed record ListCrmOpportunitiesQuery(GridRequest Grid, Guid? PipelineId, Guid? OwnerUserId, string? Status, string? ForecastCategory, string? StageCode, string? Search) : IQuery<GridResult<CrmOpportunityDto>>;
