// <copyright file="ListGovObligationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Lists the compliance calendar by due date.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Framework">Only of this framework.</param>
/// <param name="Jurisdiction">Only of this jurisdiction.</param>
/// <param name="Status">Only in this state.</param>
/// <param name="OwnerId">Only of this owner.</param>
/// <param name="Overdue">Only open obligations past their due date.</param>
/// <param name="DueWithinDays">Only open obligations due in the next days.</param>
/// <param name="Search">Part of the title.</param>
public sealed record ListGovObligationsQuery(GridRequest Grid, string? Framework, string? Jurisdiction, string? Status, string? OwnerId, bool Overdue, int? DueWithinDays, string? Search)
    : IRequest<GridResult<GovObligationDto>>;
