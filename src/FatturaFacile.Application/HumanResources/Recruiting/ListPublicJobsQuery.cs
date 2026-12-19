// <copyright file="ListPublicJobsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Lists the published jobs of a company, latest published first.</summary>
/// <param name="Slug">The careers slug.</param>
/// <param name="Locale">The language of the texts, or <see langword="null"/>.</param>
/// <param name="DepartmentId">Keeps the jobs of this department.</param>
/// <param name="EmploymentType">Keeps the jobs of this employment type.</param>
/// <param name="LocationSite">Keeps the jobs of this site (any case).</param>
/// <param name="Search">Keeps the jobs whose reference, site or texts contain this text.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListPublicJobsQuery(string? Slug, string? Locale, Guid? DepartmentId, string? EmploymentType, string? LocationSite, string? Search, GridRequest Grid)
    : IRequest<GridResult<PublicJobDto>>;
