// <copyright file="InventoryOptimizationConsortiaController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.InventoryOptimization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.InventoryOptimization;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The purchasing consortia, their members, demand runs and statements, module "inventory".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory-optimization")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryOptimizationConsortiaController(ISender mediator, ResourceMessages messages) : InventoryOptimizationControllerBase(messages)
{
    /// <summary>The consortia of the company.</summary>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("consortia", Name = "inventory-optimization.consortia.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Consortia(
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListConsortiaQuery(page, perPage), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result));
    }

    /// <summary>Creates a consortium.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("consortia", Name = "inventory-optimization.consortia.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Create([FromBody] CreateConsortiumCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CreateCoreAsync(body, cancellationToken);
    }

    /// <summary>One consortium.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("consortia/{id:guid}", Name = "inventory-optimization.consortia.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Consortium(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetConsortiumQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>Changes a consortium.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("consortia/{id:guid}", Name = "inventory-optimization.consortia.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateConsortiumCommand body,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return UpdateCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Replaces the price breaks.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("consortia/{id:guid}/price-breaks", Name = "inventory-optimization.consortia.price-breaks")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> PriceBreaks(
        Guid id,
        [FromBody] SyncPriceBreaksCommand body,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return PriceBreaksCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Invites a company; it takes part only after accepting.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("consortia/{id:guid}/members", Name = "inventory-optimization.consortia.members.invite")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Invite(
        Guid id,
        [FromBody] InviteConsortiumMemberCommand body,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return InviteCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Sets the fixed share of a member.</summary>
    /// <param name="id">The record.</param>
    /// <param name="memberId">The member.</param>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("consortia/{id:guid}/members/{memberId:guid}", Name = "inventory-optimization.consortia.members.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> UpdateMember(
        Guid id,
        Guid memberId,
        [FromBody] ShareBody body,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return UpdateMemberCoreAsync(id, memberId, body, cancellationToken);
    }

    /// <summary>Removes a member other than the coordinator.</summary>
    /// <param name="id">The record.</param>
    /// <param name="memberId">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("consortia/{id:guid}/members/{memberId:guid}", Name = "inventory-optimization.consortia.members.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RemoveMember(
        Guid id,
        Guid memberId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RemoveConsortiumMemberCommand(id, memberId), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_member_removed", "Member removed.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The demand runs of a consortium.</summary>
    /// <param name="id">The record.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("consortia/{id:guid}/runs", Name = "inventory-optimization.consortia.runs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Runs(
        Guid id,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListConsortiumRunsQuery(id, page, perPage), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result));
    }

    /// <summary>Consolidates the demand of the members and allocates the cost.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("consortia/{id:guid}/runs", Name = "inventory-optimization.consortia.runs.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GenerateRun(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GenerateConsortiumRunCommand(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_run_generated", "Run generated.", StatusCodes.Status201Created, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>A run with its lines.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("consortium-runs/{id:guid}", Name = "inventory-optimization.consortium-runs.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Run(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetConsortiumRunQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>Approves a draft run.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("consortium-runs/{id:guid}/approve", Name = "inventory-optimization.consortium-runs.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ApproveRun(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ChangeConsortiumRunCommand(id, ConsortiumRunAction.Approve), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_run_approved", "Run approved.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates the purchase requisition draft of an approved run.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("consortium-runs/{id:guid}/order", Name = "inventory-optimization.consortium-runs.order")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> OrderRun(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ChangeConsortiumRunCommand(id, ConsortiumRunAction.Order), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_run_ordered", "Run ordered.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Cancels a draft or approved run.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("consortium-runs/{id:guid}/cancel", Name = "inventory-optimization.consortium-runs.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelRun(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ChangeConsortiumRunCommand(id, ConsortiumRunAction.Cancel), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_run_cancelled", "Run cancelled.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The allocation statement of every member.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("consortium-runs/{id:guid}/statements", Name = "inventory-optimization.consortium-runs.statements")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RunStatements(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRunStatementsQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>What the company is charged by its consortia.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("consortium-statements", Name = "inventory-optimization.consortium-statements.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> OwnStatements(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOwnStatementsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>The invitations and memberships of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("consortium-invitations", Name = "inventory-optimization.consortium-invitations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Invitations(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListConsortiumInvitationsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>Accepts or declines an invitation, or withdraws.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("consortium-invitations/{id:guid}/respond", Name = "inventory-optimization.consortium-invitations.respond")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Respond(
        Guid id,
        [FromBody] DecisionBody body,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return RespondCoreAsync(id, body, cancellationToken);
    }

    private async Task<IActionResult> CreateCoreAsync(CreateConsortiumCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_saved", "Consortium saved.", StatusCodes.Status201Created, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, UpdateConsortiumCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_saved", "Consortium saved.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> PriceBreaksCoreAsync(Guid id, SyncPriceBreaksCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { ConsortiumId = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_saved", "Consortium saved.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> InviteCoreAsync(Guid id, InviteConsortiumMemberCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { ConsortiumId = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_member_invited", "Company invited.", StatusCodes.Status201Created, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> UpdateMemberCoreAsync(Guid id, Guid memberId, ShareBody body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateConsortiumMemberCommand(id, memberId, body.SharePct), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_saved", "Consortium saved.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> RespondCoreAsync(Guid id, DecisionBody body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RespondConsortiumInvitationCommand(id, body.Decision), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "consortium_invitation_answered", "Answer recorded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }
}
