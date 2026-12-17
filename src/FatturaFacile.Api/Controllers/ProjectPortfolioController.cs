// <copyright file="ProjectPortfolioController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Portfolio;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Resources;
using FatturaFacile.Application.ProjectManagement.Templates;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Portfolio overview, templates and resources of the projects, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectPortfolioController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";

    private const int ProjectsPerPage = 15;
    private const int ResourcesPerPage = 50;

    /// <summary>Reads the portfolio with its figures in meta.kpis.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("portfolio", Name = "projects.portfolio")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PortfolioItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Portfolio(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPortfolioQuery(GridRequestReader.Read(Request.Query, ProjectsPerPage), ProjectDeliveryPayload.Filter(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.Items.IsValues)
        {
            return Ok(ApiResponse.Values(result.Items.Values!));
        }

        var page = result.Items.Page!;
        var meta = new Dictionary<string, object?>(page.ToMeta(), StringComparer.Ordinal) { ["kpis"] = result.Kpis };
        var message = await messages.TranslateAsync("prj.message.portfolio", "Project portfolio", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Items, message, meta));
    }

    /// <summary>Opens a project with the WBS of a template (managers only).</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("from-template", Name = "projects.from-template")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProjectDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FromTemplate([FromBody] JsonElement body, [FromServices] IValidator<CreateProjectFromTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectDeliveryPayload.FromTemplateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.project_created", "Project created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the active templates.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("templates", Name = "projects.templates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProjectTemplateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Templates(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTemplatesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.templates", "Project templates", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves a template (managers only).</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("templates", Name = "projects.templates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProjectTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveTemplate([FromBody] JsonElement body, [FromServices] IValidator<SaveTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectDeliveryPayload.TemplateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.template_saved", "Template saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Deletes a template (managers only).</summary>
    /// <param name="templateId">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("templates/{templateId:guid}", Name = "projects.templates.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTemplate(Guid templateId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteTemplateCommand(templateId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the people with their rates and capacity.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("resources", Name = "projects.resources.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PersonResourceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Resources(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListResourcesQuery(GridRequestReader.Read(Request.Query, ResourcesPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("prj.message.resources", "Resources", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Sets rates and capacity of a member (managers only).</summary>
    /// <param name="userId">The person.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("resources/{userId:guid}", Name = "projects.resources.upsert")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PersonResourceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveResource(Guid userId, [FromBody] JsonElement body, [FromServices] IValidator<SaveResourceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectDeliveryPayload.ResourceAsync(userId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.resource_saved", "Resource saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
