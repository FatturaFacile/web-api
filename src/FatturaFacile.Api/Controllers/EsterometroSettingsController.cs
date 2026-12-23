// <copyright file="EsterometroSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Esterometro;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Esterometro;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The settings of the self-invoices of the esterometro module (Laravel "SettingsController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/esterometro/settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EsterometroSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Shows the settings of the company, or the defaults when it never saved them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "esterometro.settings.show")]
    [ModuleAccess(EsterometroSelfInvoicesController.Module)]
    [ProducesResponseType<ApiResponse<SelfInvoiceSettingDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSelfInvoiceSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.settings_retrieved", "Esterometro settings retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the settings of the company; a field that is not sent keeps its value.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("", Name = "esterometro.settings.update")]
    [ModuleAccess(EsterometroSelfInvoicesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SelfInvoiceSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<SaveSelfInvoiceSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EsterometroPayload.SettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.settings_updated", "Esterometro settings updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
