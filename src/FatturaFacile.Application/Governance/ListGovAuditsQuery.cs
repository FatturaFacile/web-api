// <copyright file="ListGovAuditsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>The internal audits, by planned start.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
/// <param name="AuditPlanId">The plan.</param>
/// <param name="AuditType">The kind.</param>
/// <param name="Late">Only planned audits past their start.</param>
public sealed record ListGovAuditsQuery(GridRequest Grid, string? Status, string? AuditPlanId, string? AuditType, bool Late)
    : IRequest<GridResult<GovAuditDto>>;
