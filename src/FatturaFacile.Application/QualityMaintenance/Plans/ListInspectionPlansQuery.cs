// <copyright file="ListInspectionPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>Lists the inspection plans by code, newest revision first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="Scope">The scope filter.</param>
/// <param name="ItemId">The product filter.</param>
/// <param name="SamplingMethod">The sampling method filter.</param>
/// <param name="IsActive">The in use filter.</param>
/// <param name="Search">A part of the code or name.</param>
public sealed record ListInspectionPlansQuery(GridRequest Grid, string? Status, string? Scope, Guid? ItemId, string? SamplingMethod, bool? IsActive, string? Search) : IRequest<GridResult<InspectionPlanDto>>;
