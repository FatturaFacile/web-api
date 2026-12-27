// <copyright file="ListGovFindingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>The findings, most severe first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
/// <param name="Severity">The severity.</param>
/// <param name="Source">The source.</param>
/// <param name="AuditId">The audit.</param>
/// <param name="ControlId">The control.</param>
/// <param name="OwnerId">The owner.</param>
/// <param name="Open">Only findings that still need work.</param>
/// <param name="Overdue">Only findings with a late action.</param>
/// <param name="Search">A part of the code or title.</param>
public sealed record ListGovFindingsQuery(GridRequest Grid, string? Status, string? Severity, string? Source, string? AuditId, string? ControlId, string? OwnerId, bool Open, bool Overdue, string? Search)
    : IRequest<GridResult<GovFindingDto>>;
