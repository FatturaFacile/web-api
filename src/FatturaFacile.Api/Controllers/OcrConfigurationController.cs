// <copyright file="OcrConfigurationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.OcrExtraction;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The extraction settings of the company: its engines, thresholds and inbound e-mail address.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ocr-inbox/configuration")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OcrConfigurationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "ocr_settings";

    /// <summary>Reads the settings; the first read creates them with the inbound address of the company. API keys are never returned.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "ocr-inbox.configuration.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OcrConfigurationDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOcrConfigurationQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ocr_extraction.message.configuration_loaded", "OCR configuration retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the settings: primary_provider, fallback_provider, provider_settings (endpoint, model, api_key, languages by engine; an absent api_key keeps the stored one), auto_confirm_confidence_threshold (50 to 100) and auto_confirm_enabled.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("", Name = "ocr-inbox.configuration.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OcrConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdateOcrConfigurationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await OcrExtractionPayload.ConfigurationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ocr_extraction.message.configuration_saved", "OCR configuration saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
