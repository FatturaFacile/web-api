// <copyright file="ListGovSodExceptionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>The exceptions, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="UserId">The member.</param>
/// <param name="RuleId">The rule.</param>
/// <param name="Active">Only those neither revoked nor expired.</param>
public sealed record ListGovSodExceptionsQuery(GridRequest Grid, string? UserId, string? RuleId, bool Active)
    : IRequest<GridResult<GovSodExceptionDto>>;
