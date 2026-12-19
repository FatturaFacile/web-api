// <copyright file="ListJobPostingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Lists the job postings, latest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListJobPostingsQuery(GridRequest Grid) : IRequest<GridResult<JobPostingDto>>;
