// <copyright file="AttendanceExportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Attendance;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.HumanResources.TimeReports;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The inspection-ready exports: the SECO / ArG audit of Switzerland and the LUL / D.Lgs. 66/2003 audit of Italy, as a file download in CSV,
/// Excel, JSON or PDF. The personnel office (module "attendance") exports them.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance")]
[RequireTenantContext]
public sealed class AttendanceExportsController(ISender mediator) : ControllerBase
{
    private const string OfficeModule = "attendance";

    /// <summary>Exports the inspection audit of one labour law (jurisdiction, from, to, employee_id, department_id, format).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("audit-export", Name = "attendance.audit-export")]
    [ModuleAccess(OfficeModule)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Audit(CancellationToken cancellationToken)
    {
        var query = new ExportAuditQuery(
            AttendanceQuery.Text(Request.Query, "jurisdiction"),
            AttendanceQuery.Day(Request.Query, "from"),
            AttendanceQuery.Day(Request.Query, "to"),
            AttendanceQuery.Uuid(Request.Query, "employee_id"),
            AttendanceQuery.Uuid(Request.Query, "department_id"),
            AttendanceQuery.Text(Request.Query, "format"));
        return Download(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Exports the Italian monthly attendance matrix (month=YYYY-MM, employee_id, department_id, format).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("exports/lul", Name = "attendance.exports.lul")]
    [ModuleAccess(OfficeModule)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lul(CancellationToken cancellationToken)
    {
        var query = new ExportLulQuery(
            AttendanceQuery.Text(Request.Query, "month"),
            AttendanceQuery.Uuid(Request.Query, "employee_id"),
            AttendanceQuery.Uuid(Request.Query, "department_id"),
            AttendanceQuery.Text(Request.Query, "format"));
        return Download(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Exports the SECO / OLL 1 inspection audit of Switzerland with the rectification log (from, to, employee_id, department_id, format).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("exports/seco", Name = "attendance.exports.seco")]
    [ModuleAccess(OfficeModule)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Seco(CancellationToken cancellationToken)
    {
        var query = new ExportSecoQuery(
            AttendanceQuery.Day(Request.Query, "from"),
            AttendanceQuery.Day(Request.Query, "to"),
            AttendanceQuery.Uuid(Request.Query, "employee_id"),
            AttendanceQuery.Uuid(Request.Query, "department_id"),
            AttendanceQuery.Text(Request.Query, "format"));
        return Download(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    private FileContentResult Download(TimeExportFile file)
    {
        Response.Headers.CacheControl = "no-store";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
