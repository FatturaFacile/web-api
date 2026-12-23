// <copyright file="IntrastatTransmissionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Intrastat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The transmissions of the INTRASTAT declarations (Laravel "TransmissionController", module "intrastat").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intrastat/declarations/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntrastatTransmissionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = IntrastatCodesController.Module;

    /// <summary>Lists the attempts to transmit a declaration, the latest first.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("transmissions", Name = "intrastat.declarations.transmissions")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntrastatTransmissionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListIntrastatTransmissionsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.transmissions_listed", "INTRA transmissions retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Writes the file of a validated declaration and delivers it through the "sandbox" (default) or "adm" channel, recording the
    /// attempt; a protocol marks the declaration as submitted, a channel failure answers 502. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("transmit", Name = "intrastat.declarations.transmit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntrastatTransmissionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Transmit(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<TransmitIntrastatDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntrastatPayload.TransmitAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.declaration_transmitted", "INTRA declaration transmission recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
