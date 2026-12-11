// <copyright file="ReturnsWarrantyClaimsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Returns;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Returns.Claims;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The warranty claims of the returns module (Laravel "WarrantyClaimController"): a customer claims a defect under a warranty, an approver accepts or refuses it and the claim is resolved.
/// Send an "Idempotency-Key" header on the changes to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ReturnsModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnsWarrantyClaimsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the warranty claims as a grid page, the latest claim first.</summary>
    /// <param name="filters">The optional filters: status, warranty and return authorisation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of warranty claims, or the distinct values of a column.</returns>
    [HttpGet("claims", Name = "returns.claims.index")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WarrantyClaimDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] WarrantyClaimFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Opens a warranty claim on a warranty, optionally tied to the return authorisation that brings the goods back.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty claim.</returns>
    [HttpPost("claims", Name = "returns.claims.store")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarrantyClaimDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateWarrantyClaimCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WarrantyClaimPayload.NewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.claim_saved", "The warranty claim was saved.", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("returns.claims.show", new { id = created.Id, version = "1" }, ApiResponse.Success(created, message));
    }

    /// <summary>Gets a warranty claim.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty claim.</returns>
    [HttpGet("claims/{id:guid}", Name = "returns.claims.show")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<WarrantyClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var claim = await mediator.Send(new GetWarrantyClaimQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(claim, message));
    }

    /// <summary>Accepts an open claim; a claim the warranty did not cover is accepted only with "override_validity" by an approver.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty claim.</returns>
    [HttpPost("claims/{id:guid}/accept", Name = "returns.claims.accept")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarrantyClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Accept(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AcceptWarrantyClaimCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WarrantyClaimPayload.AcceptAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var claim = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.claim_accepted", "The warranty claim was accepted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(claim, message));
    }

    /// <summary>Refuses an open claim with a reason.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty claim.</returns>
    [HttpPost("claims/{id:guid}/reject", Name = "returns.claims.reject")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarrantyClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectWarrantyClaimCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WarrantyClaimPayload.RejectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var claim = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.claim_rejected", "The warranty claim was rejected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(claim, message));
    }

    /// <summary>Resolves an accepted claim.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty claim.</returns>
    [HttpPost("claims/{id:guid}/resolve", Name = "returns.claims.resolve")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarrantyClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve(Guid id, CancellationToken cancellationToken)
    {
        var claim = await mediator.Send(new ResolveWarrantyClaimCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.claim_resolved", "The warranty claim was resolved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(claim, message));
    }

    private async Task<IActionResult> ListAsync(WarrantyClaimFilterQuery filters, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWarrantyClaimsQuery(GridRequestReader.Read(Request.Query), filters.Status, filters.WarrantyId, filters.RmaId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("returns.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
