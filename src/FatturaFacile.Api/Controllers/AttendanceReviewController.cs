// <copyright file="AttendanceReviewController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Attendance;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// What the personnel office reviews: the live presence board, the queue of approvals and the immutable audit log of the time entries. The
/// employees read their own audit entries with the module "attendance_self".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AttendanceReviewController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string SelfModule = "attendance_self";
    private const string OfficeModule = "attendance";
    private const int AuditPerPage = 50;

    /// <summary>Reads the live presence: the employees working, on a break or out, with the totals per state (state and department_id filters).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("presence", Name = "attendance.presence")]
    [ModuleAccess(OfficeModule)]
    [ProducesResponseType<ApiResponse<AttPresenceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Presence(CancellationToken cancellationToken)
    {
        var query = new GetPresenceQuery(AttendanceQuery.Text(Request.Query, "state"), AttendanceQuery.Uuid(Request.Query, "department_id"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.presence", "Team presence", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the pending corrections, the days with anomalies and the overtime to approve for a month (year, month, jurisdiction, employee_id).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("approvals", Name = "attendance.approvals")]
    [ModuleAccess(OfficeModule)]
    [ProducesResponseType<ApiResponse<AttApprovalsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approvals(CancellationToken cancellationToken)
    {
        var query = new GetApprovalsQuery(
            AttendanceQuery.Number(Request.Query, "year"),
            AttendanceQuery.Number(Request.Query, "month"),
            AttendanceQuery.Text(Request.Query, "jurisdiction"),
            AttendanceQuery.Uuid(Request.Query, "employee_id"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.approvals", "Approvals queue", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Lists the immutable audit log of the time entries (punches, daily entries, rectifications, approvals and rejections): the own entries for
    /// an employee, any or filtered ones for the personnel office (employee_id, time_entry_id, action, from, to).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("audit-logs", Name = "attendance.audit-logs.index")]
    [ModuleAccess(SelfModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AttAuditLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AuditLogs(CancellationToken cancellationToken)
    {
        var query = new ListAuditLogsQuery(
            GridRequestReader.Read(Request.Query, AuditPerPage),
            AttendanceQuery.Uuid(Request.Query, "employee_id"),
            AttendanceQuery.Uuid(Request.Query, "time_entry_id"),
            AttendanceQuery.Text(Request.Query, "action"),
            AttendanceQuery.Day(Request.Query, "from"),
            AttendanceQuery.Day(Request.Query, "to"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("att.message.audit_logs", "Audit log", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
