// <copyright file="WorkflowDelegationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Workflows.Delegations;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The out-of-office delegations.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(WorkflowRoutes.Delegations)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WorkflowDelegationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The delegations of the caller.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "workflows.delegations.index")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowDelegationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWorkflowDelegationsQuery(GridRequestReader.Read(Request.Query, 100)), cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("delegationsListed", "Delegations retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Delegates the approvals of the caller.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "workflows.delegations.store")]
    [ModuleAccess(WorkflowRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowDelegationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateWorkflowDelegationCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowConfigurationPayload.ReadDelegationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("delegationCreated", "Delegation created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Revokes an own delegation.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "workflows.delegations.destroy")]
    [ModuleAccess(WorkflowRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<bool>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RevokeWorkflowDelegationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("delegationRevoked", "Delegation revoked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(WorkflowRoutes.Messages + key, fallback, cancellationToken);
}
