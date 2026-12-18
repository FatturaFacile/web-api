// <copyright file="ProjectReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Closing;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Reports;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Forecast, profitability and closure of a project, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";

    /// <summary>Shows the forecast to completion of a project.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/forecast", Name = "projects.forecast.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ProjectForecastDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Forecast(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProjectForecastQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.project_forecast", "Project forecast", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows the profitability of a project.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/profitability", Name = "projects.profitability")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ProjectProfitabilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Profitability(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProjectProfitabilityQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.project_profitability", "Project profitability", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists what prevents the closure of a project and what deserves attention.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/closure-checks", Name = "projects.closure-checks")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ClosureChecksDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ClosureChecks(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetClosureChecksQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.closure_checks", "Closure checks", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Closes a project after its checks and books the final settlement.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/close", Name = "projects.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProjectDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<CloseProjectCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectRevenuePayload.CloseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.project_closed", "Project closed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
