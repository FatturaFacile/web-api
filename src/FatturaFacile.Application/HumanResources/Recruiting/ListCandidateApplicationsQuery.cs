// <copyright file="ListCandidateApplicationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Lists the candidate applications, latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="JobOpeningId">The opening to list the applications of, or <see langword="null"/>.</param>
/// <param name="Stage">The pipeline stage, or <see langword="null"/>.</param>
/// <param name="Search">A text found in the name, e-mail address or reference, or <see langword="null"/>.</param>
/// <param name="ConsentExpiringWithinDays">Only applications whose privacy consent runs out within these days, or <see langword="null"/>.</param>
public sealed record ListCandidateApplicationsQuery(GridRequest Grid, Guid? JobOpeningId, string? Stage, string? Search, int? ConsentExpiringWithinDays) : IRequest<GridResult<CandidateCardDto>>;
