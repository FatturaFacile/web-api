// <copyright file="WorkflowDefinitionGraphController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Workflows;
using FatturaFacile.Application.Workflows.Graph;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The nodes and transitions of a draft workflow definition.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(WorkflowRoutes.Definitions)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WorkflowDefinitionGraphController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Adds a node to a draft definition.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="body">The node.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/nodes", Name = "workflows.definitions.nodes.store")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowNodeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> StoreNode(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateWorkflowNodeCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowPayload.ReadNewNodeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("nodeSaved", "Node saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a node of a draft definition.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="nodeId">The node.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}/nodes/{nodeId:guid}", Name = "workflows.definitions.nodes.update")]
    [HttpPatch("{id:guid}/nodes/{nodeId:guid}", Name = "workflows.definitions.nodes.patch")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowNodeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateNode(
        Guid id,
        Guid nodeId,
        [FromBody] JsonElement body,
        [FromServices] IValidator<UpdateWorkflowNodeCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowPayload.ReadNodeChangeAsync(id, nodeId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("nodeSaved", "Node saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Removes a node from a draft definition.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="nodeId">The node.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}/nodes/{nodeId:guid}", Name = "workflows.definitions.nodes.destroy")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> DestroyNode(Guid id, Guid nodeId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWorkflowNodeCommand(id, nodeId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Adds a transition to a draft definition.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="body">The transition.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/transitions", Name = "workflows.definitions.transitions.store")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowTransitionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> StoreTransition(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateWorkflowTransitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowPayload.ReadNewTransitionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("transitionSaved", "Transition saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a transition of a draft definition.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="transitionId">The transition.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}/transitions/{transitionId:guid}", Name = "workflows.definitions.transitions.update")]
    [HttpPatch("{id:guid}/transitions/{transitionId:guid}", Name = "workflows.definitions.transitions.patch")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowTransitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateTransition(
        Guid id,
        Guid transitionId,
        [FromBody] JsonElement body,
        [FromServices] IValidator<UpdateWorkflowTransitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowPayload.ReadTransitionChangeAsync(id, transitionId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("transitionSaved", "Transition saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Removes a transition from a draft definition.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="transitionId">The transition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}/transitions/{transitionId:guid}", Name = "workflows.definitions.transitions.destroy")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> DestroyTransition(Guid id, Guid transitionId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWorkflowTransitionCommand(id, transitionId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(WorkflowRoutes.Messages + key, fallback, cancellationToken);
}
