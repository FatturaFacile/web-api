// <copyright file="ListAuditLogsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>Lists the immutable audit log of the time entries: the own entries for an employee, any or filtered ones for the personnel office.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The person filter.</param>
/// <param name="TimeEntryId">The record filter.</param>
/// <param name="Action">The action filter, one of the audit actions.</param>
/// <param name="From">The first day, inclusive.</param>
/// <param name="To">The last day, inclusive.</param>
public sealed record ListAuditLogsQuery(GridRequest Grid, Guid? EmployeeId, Guid? TimeEntryId, string? Action, DateOnly? From, DateOnly? To) : IQuery<GridResult<AttAuditLogDto>>;
