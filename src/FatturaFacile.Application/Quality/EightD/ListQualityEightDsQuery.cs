// <copyright file="ListQualityEightDsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Lists the 8D investigations, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">open, in_progress, closed or cancelled.</param>
/// <param name="Discipline">The current discipline, d1 to d8.</param>
/// <param name="LeadOwnerId">The lead owner.</param>
/// <param name="NcrId">An investigated NCR.</param>
public sealed record ListQualityEightDsQuery(GridRequest Grid, string? Status, string? Discipline, Guid? LeadOwnerId, Guid? NcrId)
    : IRequest<GridResult<QualityEightDDto>>;
