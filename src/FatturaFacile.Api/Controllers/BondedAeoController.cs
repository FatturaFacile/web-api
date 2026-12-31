// <copyright file="BondedAeoController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BondedWarehouses;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BondedWarehouses;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// AEO compliance console.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The resource messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bonded-warehouses")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BondedAeoController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BondedWarehousesController.Module;

    /// <summary>AEO compliance figures.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("aeo/dashboard", Name = "bonded-warehouses.aeo.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AeoDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetAeoDashboardQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>The AEO audit log.</summary>
    /// <param name="filter">The query string.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("aeo/audits", Name = "bonded-warehouses.aeo.audits")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AeoAuditDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Audits([FromQuery] BondedRegisterFilter filter, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(BondedRegisterQueries.Audits(filter), cancellationToken).ConfigureAwait(false)));

    /// <summary>Runs the reconciliation of the physical stock with the customs book and the compliance checks.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("aeo/reconciliation", Name = "bonded-warehouses.aeo.reconciliation")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AeoReconciliationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconcile(
        [FromBody] JsonElement body,
        [FromServices] IValidator<RunAeoReconciliationCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.ReconciliationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.reconciliationDone", "The AEO reconciliation was run.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
