// <copyright file="ListGovSodViolationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>The register of violations, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
/// <param name="RuleId">The rule.</param>
/// <param name="UserId">The member.</param>
public sealed record ListGovSodViolationsQuery(GridRequest Grid, string? Status, string? RuleId, string? UserId)
    : IRequest<GridResult<GovSodViolationDto>>;
