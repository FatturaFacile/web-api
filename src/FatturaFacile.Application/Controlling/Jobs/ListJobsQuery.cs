// <copyright file="ListJobsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Lists the jobs by code, a page at a time.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListJobsQuery(GridRequest Grid, JobFilter Filter) : IQuery<GridResult<JobDto>>;
