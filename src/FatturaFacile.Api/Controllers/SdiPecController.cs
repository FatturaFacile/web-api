// <copyright file="SdiPecController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sdi.Connection;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The certified mailbox check (Laravel "SdiChannelController@testConnection", module "system", owners and administrators).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/italy/sdi-pec")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SdiPecController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "system";

    /// <summary>
    /// Logs in to the outgoing and incoming servers of the certified mailbox. Nothing is sent.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the outcome of both servers, also when a check fails.</returns>
    [HttpPost("test-connection", Name = "italy.sdi-pec.test-connection")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PecConnectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> TestConnection(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestPecConnectionQuery(), cancellationToken).ConfigureAwait(false);
        var message = result.Ok
            ? await messages.TranslateAsync("sdi.messages.connection_ok", "Certified mailbox connection verified", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("sdi.messages.connection_failed", "Certified mailbox connection failed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
