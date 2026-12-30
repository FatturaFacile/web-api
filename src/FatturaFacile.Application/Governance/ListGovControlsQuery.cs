// <copyright file="ListGovControlsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Lists the controls by code.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Only in this state.</param>
/// <param name="ControlType">Only of this type.</param>
/// <param name="Frequency">Only with this frequency.</param>
/// <param name="OwnerId">Only of this owner.</param>
/// <param name="RiskId">Only mitigating this risk.</param>
/// <param name="TestOverdue">Only active controls with a late test.</param>
/// <param name="Search">Part of the code or title.</param>
public sealed record ListGovControlsQuery(GridRequest Grid, string? Status, string? ControlType, string? Frequency, string? OwnerId, string? RiskId, bool TestOverdue, string? Search)
    : IRequest<GridResult<GovControlDto>>;
