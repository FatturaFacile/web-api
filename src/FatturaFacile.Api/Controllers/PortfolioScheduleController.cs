// <copyright file="PortfolioScheduleController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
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

/// <summary>WBS nodes, links and critical path of the project portfolio.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/project-portfolio")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PortfolioScheduleController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";

    /// <summary>Recalculates the roll-up and the critical path.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{project:guid}/recalculate-cpm", Name = "project-portfolio.recalculate-cpm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Recalculate(Guid project, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RecalculatePflCriticalPathCommand(project), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.cpm_recalculated", "Critical path recalculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success((object?)null, message));
    }

    /// <summary>Adds a WBS node.</summary>
    /// <param name="project">The project.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{project:guid}/wbs-nodes", Name = "project-portfolio.wbs-nodes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreNode(Guid project, [FromBody] JsonElement body, [FromServices] IValidator<CreatePflWbsNodeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PortfolioSchedulePayload.NodeAsync(project, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.node_created", "WBS node created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a WBS node.</summary>
    /// <param name="project">The project.</param>
    /// <param name="node">The node.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{project:guid}/wbs-nodes/{node:guid}", Name = "project-portfolio.wbs-nodes.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateNode(Guid project, Guid node, [FromBody] JsonElement body, [FromServices] IValidator<UpdatePflWbsNodeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PortfolioSchedulePayload.NodeChangeAsync(project, node, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.node_updated", "WBS node updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a WBS node with its descendants.</summary>
    /// <param name="project">The project.</param>
    /// <param name="node">The node.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{project:guid}/wbs-nodes/{node:guid}", Name = "project-portfolio.wbs-nodes.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyNode(Guid project, Guid node, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePflWbsNodeCommand(project, node), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.node_deleted", "WBS node deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success((object?)null, message));
    }

    /// <summary>Moves a WBS node.</summary>
    /// <param name="project">The project.</param>
    /// <param name="node">The node.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{project:guid}/wbs-nodes/{node:guid}/move", Name = "project-portfolio.wbs-nodes.move")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MoveNode(Guid project, Guid node, [FromBody] JsonElement body, [FromServices] IValidator<MovePflWbsNodeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PortfolioSchedulePayload.MoveAsync(project, node, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.node_moved", "WBS node moved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Links two WBS nodes.</summary>
    /// <param name="project">The project.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{project:guid}/dependencies", Name = "project-portfolio.dependencies.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreDependency(Guid project, [FromBody] JsonElement body, [FromServices] IValidator<CreatePflDependencyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PortfolioSchedulePayload.LinkAsync(project, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.dependency_linked", "Task dependency linked.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a link.</summary>
    /// <param name="project">The project.</param>
    /// <param name="dependency">The link.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{project:guid}/dependencies/{dependency:guid}", Name = "project-portfolio.dependencies.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateDependency(Guid project, Guid dependency, [FromBody] JsonElement body, [FromServices] IValidator<UpdatePflDependencyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PortfolioSchedulePayload.LinkChangeAsync(project, dependency, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.dependency_updated", "Task dependency updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a link.</summary>
    /// <param name="project">The project.</param>
    /// <param name="dependency">The link.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{project:guid}/dependencies/{dependency:guid}", Name = "project-portfolio.dependencies.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyDependency(Guid project, Guid dependency, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePflDependencyCommand(project, dependency), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pfl.message.dependency_unlinked", "Task dependency unlinked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success((object?)null, message));
    }
}
