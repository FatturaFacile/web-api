// <copyright file="ListGovRisksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Lists the risks, highest inherent score first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Only in this state.</param>
/// <param name="Category">Only of this category.</param>
/// <param name="Rating">Only with this inherent rating.</param>
/// <param name="OwnerId">Only of this owner.</param>
/// <param name="ReviewOverdue">Only with a late review.</param>
/// <param name="Search">Part of the code or title.</param>
public sealed record ListGovRisksQuery(GridRequest Grid, string? Status, string? Category, string? Rating, string? OwnerId, bool ReviewOverdue, string? Search)
    : IRequest<GridResult<GovRiskDto>>;
