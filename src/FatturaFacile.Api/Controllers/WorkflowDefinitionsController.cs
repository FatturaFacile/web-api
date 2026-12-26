// <copyright file="WorkflowDefinitionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Workflows;
using FatturaFacile.Application.Workflows.Definitions;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The workflow definitions: versioned drafts that are published once their graph is valid.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(WorkflowRoutes.Definitions)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WorkflowDefinitionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private static readonly HashSet<string> Truthy = new(["1", "true", "on", "yes"], StringComparer.OrdinalIgnoreCase);

    /// <summary>Lists the definitions of the company.</summary>
    /// <param name="isActive">Only active ("1", "true") or only inactive definitions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "workflows.definitions.index")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowDefinitionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "is_active")] string? isActive, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(
            new ListWorkflowDefinitionsQuery(
                GridRequestReader.Read(Request.Query),
                query.ReadText("target_entity_type"),
                string.IsNullOrEmpty(isActive) ? null : Truthy.Contains(isActive),
                query.ReadText("search")),
            cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("definitionsListed", "Workflow definitions retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Gets a definition with its graph; the "ETag" header carries its lock version.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "workflows.definitions.show")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<WorkflowDefinitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWorkflowDefinitionQuery(id), cancellationToken).ConfigureAwait(false);
        SetEntityTag(result);
        return Ok(ApiResponse.Success(result, await MessageAsync("definitionLoaded", "Workflow definition retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates a draft definition, optionally with its graph and published at once.</summary>
    /// <param name="body">The definition.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "workflows.definitions.store")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowDefinitionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateWorkflowDefinitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowPayload.ReadCreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        SetEntityTag(result);
        var message = await MessageAsync("definitionCreated", "Workflow definition created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a definition; send "If-Match" with the lock version read to detect concurrent changes.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "workflows.definitions.update")]
    [HttpPatch("{id:guid}", Name = "workflows.definitions.patch")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowDefinitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<UpdateWorkflowDefinitionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowPayload.ReadUpdateAsync(id, Request.Headers.IfMatch.ToString(), body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        SetEntityTag(result);
        return Ok(ApiResponse.Success(result, await MessageAsync("definitionUpdated", "Workflow definition updated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Archives a definition.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "workflows.definitions.destroy")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWorkflowDefinitionCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Validates the graph and publishes the definition as the active version of its code.</summary>
    /// <param name="id">The definition.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/publish", Name = "workflows.definitions.publish")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowDefinitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Publish(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PublishWorkflowDefinitionCommand(id), cancellationToken).ConfigureAwait(false);
        SetEntityTag(result);
        return Ok(ApiResponse.Success(result, await MessageAsync("definitionPublished", "Workflow definition published", cancellationToken).ConfigureAwait(false)));
    }

    private void SetEntityTag(WorkflowDefinitionDto definition) =>
        Response.Headers.ETag = string.Create(CultureInfo.InvariantCulture, $"\"{definition.LockVersion}\"");

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(WorkflowRoutes.Messages + key, fallback, cancellationToken);
}
