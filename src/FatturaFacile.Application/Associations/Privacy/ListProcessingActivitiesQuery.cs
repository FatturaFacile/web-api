// <copyright file="ListProcessingActivitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Lists the processing activities.</summary>
/// <param name="Grid">The paging and sorting.</param>
/// <param name="Current">Only the versions in force.</param>
public sealed record ListProcessingActivitiesQuery(GridRequest Grid, bool Current) : IRequest<GridResult<ProcessingActivityDto>>;
