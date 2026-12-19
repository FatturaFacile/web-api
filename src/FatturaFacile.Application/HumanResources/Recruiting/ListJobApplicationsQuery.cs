// <copyright file="ListJobApplicationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Lists the job applications, latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="JobPostingId">The posting to list the applications of, or <see langword="null"/>.</param>
public sealed record ListJobApplicationsQuery(GridRequest Grid, Guid? JobPostingId) : IRequest<GridResult<JobApplicationDto>>;
