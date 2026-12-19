// <copyright file="ListJobOpeningsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Lists the job openings, latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Keeps the openings in this status.</param>
/// <param name="DepartmentId">Keeps the openings of this department.</param>
/// <param name="Search">Keeps the openings whose reference, site or texts contain this text.</param>
public sealed record ListJobOpeningsQuery(GridRequest Grid, string? Status, Guid? DepartmentId, string? Search) : IRequest<GridResult<JobOpeningDto>>;
