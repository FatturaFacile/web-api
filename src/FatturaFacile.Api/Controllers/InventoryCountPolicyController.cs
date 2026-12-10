// <copyright file="InventoryCountPolicyController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.CountPolicy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The counting policy of the active tenant (Laravel "CountingSetupController", module "inventory"): the ABC shares, the count
/// cadences, the blind and recount rules, the approval levels and the ledger accounts of the count differences.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/count-policy")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryCountPolicyController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Gets the counting policy of the tenant, or the defaults while it has not saved one.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpGet("", Name = "inventory.count-policy.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CountPolicyDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var policy = await mediator.Send(new GetCountPolicyQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.count_policy.retrieved", "Count policy retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }

    /// <summary>
    /// Changes the supplied settings of the counting policy (an owner or admin decision); the policy is created on the first save. Send
    /// an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The settings to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved policy.</returns>
    [HttpPut("", Name = "inventory.count-policy.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CountPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdateCountPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountPolicyPayload.Update(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var policy = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.count_policy.updated", "Count policy updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }
}
