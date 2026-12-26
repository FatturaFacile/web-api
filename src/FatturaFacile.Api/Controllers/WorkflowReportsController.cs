// <copyright file="WorkflowReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Workflows.Reports;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The service level reports of the approvals, for owners and administrators.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(WorkflowRoutes.SlaReport)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WorkflowReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The report of the steps opened between "from" and "to".</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "workflows.inbox.sla-report")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<WorkflowSlaReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SlaReport(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new GetWorkflowSlaReportQuery(query.ReadDate("from"), query.ReadDate("to")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(WorkflowRoutes.Messages + "slaReportLoaded", "SLA report retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The report as "format" xlsx or pdf.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export", Name = "workflows.inbox.sla-report.export")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var file = await mediator
            .Send(new ExportWorkflowSlaReportQuery(query.ReadText("format"), query.ReadDate("from"), query.ReadDate("to")), cancellationToken)
            .ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
