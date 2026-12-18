// <copyright file="ListTimeAuditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Lists the history of the working time records, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The user, or null for the own history (a manager without user sees the whole company).</param>
/// <param name="From">The first local day, inclusive.</param>
/// <param name="To">The last local day, inclusive.</param>
public sealed record ListTimeAuditQuery(GridRequest Grid, Guid? EmployeeId, DateOnly? From, DateOnly? To) : IRequest<GridResult<TimeAuditEntryDto>>;
