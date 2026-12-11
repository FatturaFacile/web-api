// <copyright file="InventoryPortalRequestsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Portal;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The movement requests the customers send from the portal (Laravel "PortalMovementRequestController", module "inventory"): the
/// warehouse lists them and approves or rejects each one.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/portal-requests")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryPortalRequestsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the movement requests, oldest first, with the grid protocol; "status" keeps one status ("pending", "approved" or "rejected").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of requests, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.portal-requests.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PortalMovementRequestDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListPortalMovementRequestsQuery(GridRequestReader.Read(Request.Query), InventoryQuery.Text(Request.Query, "status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.portal_requests.listed", "Movement requests retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Approves a pending request: a withdrawal or a transfer reserves the stock for the customer, a return waits for the goods and
    /// reserves nothing. A request that was decided already, or stock that cannot cover it, is a 422. Send an "Idempotency-Key" header
    /// to make retries safe.
    /// </summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The optional decision note.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved request.</returns>
    [HttpPost("{id:guid}/approve", Name = "inventory.portal-requests.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PortalMovementRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ApprovePortalMovementRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(PortalRequestPayload.Approve(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var decided = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.portal_requests.approved", "Movement request approved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(decided, message));
    }

    /// <summary>
    /// Rejects a pending request. A request that was decided already is a 422. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The optional decision note.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rejected request.</returns>
    [HttpPost("{id:guid}/reject", Name = "inventory.portal-requests.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PortalMovementRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RejectPortalMovementRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(PortalRequestPayload.Reject(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var decided = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.portal_requests.rejected", "Movement request rejected successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(decided, message));
    }
}
