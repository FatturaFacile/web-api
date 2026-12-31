// <copyright file="ListGovActionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>The remediation actions, by due date.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
/// <param name="FindingId">The finding.</param>
/// <param name="OwnerId">The owner.</param>
/// <param name="Mine">Only the actions of the current user.</param>
/// <param name="Overdue">Only late actions.</param>
public sealed record ListGovActionsQuery(GridRequest Grid, string? Status, string? FindingId, string? OwnerId, bool Mine, bool Overdue)
    : IRequest<GridResult<GovActionDto>>;
