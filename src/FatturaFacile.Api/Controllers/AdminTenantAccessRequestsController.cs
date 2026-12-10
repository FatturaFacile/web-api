// <copyright file="AdminTenantAccessRequestsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Platform administration of the requests of users to join a company (Laravel "Admin\TenantAccessRequestController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/tenant-access-requests")]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public sealed class AdminTenantAccessRequestsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the requests of the users that verified their e-mail address, oldest first ("status" defaults to pending).
    /// Supports the grid query parameters.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requests with pagination meta.</returns>
    [HttpGet(Name = "admin.tenant-access-requests.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TenantAccessRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromServices] IValidator<ListTenantAccessRequestsQuery> validator, CancellationToken cancellationToken)
    {
        var fields = Request.Query.ToJsonObject();
        var reader = new JsonFieldReader();
        var query = new ListTenantAccessRequestsQuery(reader.ReadString(fields, "status").Value, reader.ReadInt(fields, "per_page").Value, GridRequestReader.Read(Request.Query));
        var result = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>
    /// Approves a request: the requester joins the requested company, created when it does not exist yet.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The optional "role".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decided request.</returns>
    [HttpPost("{id:guid}/approve", Name = "admin.tenant-access-requests.approve")]
    [ProducesResponseType<ApiResponse<TenantAccessRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ApproveTenantAccessRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveTenantAccessRequestCommand(id)
        {
            Role = reader.ReadString(body, "role").Value,
            TenantId = reader.ReadGuid(body, "tenant_id"),
        };
        return await DecideAsync(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Approves a request by giving the requester access to an existing company ("tenant_id", optional "role").
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The "tenant_id" and the optional "role".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decided request.</returns>
    [HttpPost("{id:guid}/move", Name = "admin.tenant-access-requests.move")]
    [ProducesResponseType<ApiResponse<TenantAccessRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Move(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MoveTenantAccessRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MoveTenantAccessRequestCommand(id, reader.ReadGuid(body, "tenant_id").Value)
        {
            Role = reader.ReadString(body, "role").Value,
        };
        return await DecideAsync(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Rejects a request (optional "reason", at most 500 characters).
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The optional "reason".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decided request.</returns>
    [HttpPost("{id:guid}/reject", Name = "admin.tenant-access-requests.reject")]
    [ProducesResponseType<ApiResponse<TenantAccessRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectTenantAccessRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectTenantAccessRequestCommand(id)
        {
            Reason = reader.ReadString(body, "reason").Value,
            Role = reader.ReadString(body, "role").Value,
            TenantId = reader.ReadGuid(body, "tenant_id"),
        };
        return await DecideAsync(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> DecideAsync(IRequest<TenantAccessRequestDto> command, CancellationToken cancellationToken)
    {
        var decided = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(decided, await messages.TranslateAsync("registration.messages.request_decided", "The request has been decided", cancellationToken).ConfigureAwait(false)));
    }
}
