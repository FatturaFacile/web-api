// <copyright file="ArubaSummaryController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The dashboard of the Aruba module and the alignment of the company with Aruba.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/aruba")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ArubaSummaryController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>Counts the invoices, the notifications and the pending requests of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("summary", Name = "aruba.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ArubaSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetArubaSummaryQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.summary", "Aruba summary retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Aligns the company with Aruba: the issued invoices follow their state and notifications, the received invoices are copied. The work is done in the request and the answer is 202 with what changed.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("sync", Name = "aruba.sync")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaSyncResultDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncArubaCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.sync_done", "Aruba synchronized.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }
}
