// <copyright file="LeaveManagementApprovalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.LeaveManagement;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LeaveManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The approval chains, the delegations of approvals and the approvals that wait for the current user.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/leave-management")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LeaveManagementApprovalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "leave_management";
    private const int ConfigurationPerPage = 200;

    /// <summary>Lists the approval chains by leave type.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("approval-chains", Name = "leave-management.approval-chains.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LmChainDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Chains(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListApprovalChainsQuery(GridRequestReader.Read(Request.Query, ConfigurationPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("lm.message.approval_chains", "Approval chains", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates the approval chain of a leave type (one to three steps).</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("approval-chains", Name = "leave-management.approval-chains.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LmChainDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreChain([FromBody] JsonElement body, [FromServices] IValidator<SaveApprovalChainCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeaveManagementPayload.ChainAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.approval_chain_saved", "Approval chain saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces an approval chain and its steps.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("approval-chains/{id:guid}", Name = "leave-management.approval-chains.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LmChainDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateChain(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveApprovalChainCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeaveManagementPayload.ChainAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.approval_chain_saved", "Approval chain saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an approval chain; the requests in flight keep their steps.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("approval-chains/{id:guid}", Name = "leave-management.approval-chains.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyChain(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteApprovalChainCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the approval delegations: the own ones, or all of them for a manager.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("approval-delegations", Name = "leave-management.approval-delegations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LmDelegationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delegations(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDelegationsQuery(GridRequestReader.Read(Request.Query, ConfigurationPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("lm.message.approval_delegations", "Approval delegations", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Delegates the approvals to a substitute for a period.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("approval-delegations", Name = "leave-management.approval-delegations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LmDelegationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreDelegation([FromBody] JsonElement body, [FromServices] IValidator<CreateDelegationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeaveManagementPayload.DelegationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.approval_delegation_saved", "Approval delegation saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Revokes a delegation.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("approval-delegations/{id:guid}", Name = "leave-management.approval-delegations.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LmDelegationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeDelegation(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RevokeDelegationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.approval_delegation_revoked", "Approval delegation revoked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the approval steps that wait for the current user, as approver or as substitute.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("approvals/pending", Name = "leave-management.approvals.pending")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LmApprovalStepDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Pending(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPendingApprovalsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("lm.message.pending_approvals", "Pending approvals", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
