// <copyright file="ResponsibilityCenterTransfersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ResponsibilityCenters;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ResponsibilityCenters;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Internal transfers between responsibility centers (module "responsibility_centers").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ResponsibilityCenterRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ResponsibilityCenterTransfersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the transfers; "center_id", "from" and "to" filter them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("internal-transfers", Name = "responsibility-centers.transfers.index")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InternalTransferDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var list = new ListInternalTransfersQuery(GridRequestReader.Read(Request.Query), query.ReadGuid("center_id"), query.ReadDate("from"), query.ReadDate("to"));
        var result = await mediator.Send(list, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await MessageAsync("listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Records a transfer. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("internal-transfers", Name = "responsibility-centers.transfers.store")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InternalTransferDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RecordInternalTransferCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ResponsibilityCenterPayload.TransferAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("transfer_recorded", "The internal transfer was recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Deletes a transfer.</summary>
    /// <param name="id">The transfer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("internal-transfers/{id:guid}", Name = "responsibility-centers.transfers.destroy")]
    [ModuleAccess(ResponsibilityCenterRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteInternalTransferCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("transfer_deleted", "The internal transfer was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(ResponsibilityCenterRoutes.Messages + key, fallback, cancellationToken);
}
