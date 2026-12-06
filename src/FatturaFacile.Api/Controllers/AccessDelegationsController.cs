// <copyright file="AccessDelegationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Iam.Delegations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The access delegations of the active tenant: a member lends their permissions to another member for a period.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/access/delegations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AccessDelegationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the delegations.
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Lists the delegations.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delegations.</returns>
    [HttpGet(Name = "settings.access.delegations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DelegationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var delegations = await mediator.Send(new ListDelegationsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(delegations, await messages.TranslateAsync("iam.delegations.listed", "Delegations retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Creates a delegation. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The fields of the delegation.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delegation.</returns>
    [HttpPost(Name = "settings.access.delegations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DelegationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] FluentValidation.IValidator<CreateDelegationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var modules = reader.ReadStringList(body, "modules");
        var command = new CreateDelegationCommand
        {
            DelegateId = reader.ReadGuid(body, "delegate_id").Value,
            DelegatorId = reader.ReadGuid(body, "delegator_id").Value,
            StartsAt = reader.ReadDate(body, "starts_at").Value,
            EndsAt = reader.ReadDate(body, "ends_at").Value,
            Modules = modules.Value,
            Reason = reader.ReadString(body, "reason").Value,
        };
        var delegation = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("iam.delegations.created", "Delegation created successfully.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(delegation, message));
    }

    /// <summary>
    /// Revokes a delegation.
    /// </summary>
    /// <param name="id">The delegation identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "settings.access.delegations.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RevokeDelegationCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await messages.TranslateAsync("iam.delegations.revoked", "Delegation revoked successfully.", cancellationToken).ConfigureAwait(false)));
    }
}
