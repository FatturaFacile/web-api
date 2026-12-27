// <copyright file="ListGovAuditPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Lists the audit plans, latest year first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">Only in this state.</param>
public sealed record ListGovAuditPlansQuery(GridRequest Grid, string? Status) : IRequest<GridResult<GovAuditPlanDto>>;
