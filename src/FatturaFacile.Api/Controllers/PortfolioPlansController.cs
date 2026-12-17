// <copyright file="PortfolioPlansController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.PortfolioPlans;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The project portfolio: projects, templates and baselines, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/project-portfolio")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PortfolioPlansController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";

    private const int ProjectsPerPage = 100;

    /// <summary>Lists the projects with the portfolio figures.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "project-portfolio.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PflOverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        var grid = GridRequestReader.Read(Request.Query, ProjectsPerPage);
        var result = await mediator.Send(new GetPflOverviewQuery(grid, Text("status"), Text("project_type"), Text("search")), cancellationToken).ConfigureAwait(false);
        if (result.Items.IsValues)
        {
            return Ok(ApiResponse.Values(result.Items.Values!));
        }

        var page = result.Items.Page!;
        var message = await messages.TranslateAsync("pfl.message.overview", "Portfolio overview retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new PflOverviewDto { Kpis = result.Kpis, Projects = page.Items }, message, page.ToMeta()));
    }

    /// <summary>Lists the project templates.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("templates", Name = "project-portfolio.templates")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PflProjectDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Templates(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPflTemplatesQuery(GridRequestReader.Read(Request.Query, ProjectsPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var page = result.Page!;
        var message = await messages.TranslateAsync("pfl.message.templates", "Project templates retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Items, message, page.ToMeta()));
    }

    /// <summary>Creates a project.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "project-portfolio.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePflProjectCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PortfolioPlanPayload.CreationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.project_created", "Project created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Creates a project from a template.</summary>
    /// <param name="template">The template.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("templates/{template:guid}/instantiate", Name = "project-portfolio.instantiate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Instantiate(Guid template, [FromBody] JsonElement body, [FromServices] IValidator<InstantiatePflTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PortfolioPlanPayload.InstantiationAsync(template, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.created_from_template", "Project created from template.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows the Gantt tree of a project.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{project:guid}", Name = "project-portfolio.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid project, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPflTreeQuery(project), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.tree", "Project Gantt tree retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a project.</summary>
    /// <param name="project">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{project:guid}", Name = "project-portfolio.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid project, [FromBody] JsonElement body, [FromServices] IValidator<UpdatePflProjectCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PortfolioPlanPayload.ChangeAsync(project, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.project_updated", "Project updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a project.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{project:guid}", Name = "project-portfolio.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid project, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePflProjectCommand(project), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.project_deleted", "Project deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success((object?)null, message));
    }

    /// <summary>Captures a baseline.</summary>
    /// <param name="project">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{project:guid}/baselines", Name = "project-portfolio.baselines.capture")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Capture(Guid project, [FromBody] JsonElement body, [FromServices] IValidator<CapturePflBaselineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PortfolioPlanPayload.BaselineAsync(project, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.baseline_captured", "Project baseline captured.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Compares a baseline with the current plan.</summary>
    /// <param name="project">The project.</param>
    /// <param name="baseline">The baseline.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{project:guid}/baselines/{baseline:guid}/variance", Name = "project-portfolio.baselines.variance")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Variance(Guid project, Guid baseline, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPflVarianceQuery(project, baseline), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.variance", "Baseline variance calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
