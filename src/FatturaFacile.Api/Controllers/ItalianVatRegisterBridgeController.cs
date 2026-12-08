// <copyright file="ItalianVatRegisterBridgeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Bridge;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Brings the closed days of corrispettivi to the receipts register (Laravel "VatRegisterBridgeController", module
/// "italian_vat").
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/register-bridge")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatRegisterBridgeController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Records the closed days of a period; a day already recorded adds nothing.
    /// </summary>
    /// <param name="body">The period.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines recorded, already present and skipped.</returns>
    [HttpPost("corrispettivi", Name = "italian-vat.bridge.corrispettivi")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatBridgeResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Corrispettivi([FromBody] JsonElement body, [FromServices] IValidator<RecordCorrispettiviCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatRegisterPayloads.ReadCorrispettiviAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(await mediator.Send(command, cancellationToken).ConfigureAwait(false)));
    }
}
