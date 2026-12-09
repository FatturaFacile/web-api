// <copyright file="AiSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiCognitive;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Settings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The AI governance settings of the company: the provider setup, the zero-click policy of every workflow and the consent to external
/// providers. Owners and administrators only (module "ai_admin").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai/settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Shows the provider setup of the company (secrets are never returned), the automation rules of every workflow with their effective
    /// policy, the supported providers with their defaults and whether the company allowed external AI providers.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("", Name = "ai.settings.show")]
    [ModuleAccess(AiCognitiveModule.Admin)]
    [ProducesResponseType<ApiResponse<AiSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetAiSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.settings_loaded", "AI settings loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }

    /// <summary>
    /// Configures one provider: local Ollama, or a hosted provider on the API key of the company (stored encrypted). Sets the PII masking,
    /// the highest data classification the provider may receive and the token and rate limits.
    /// </summary>
    /// <param name="provider">The provider: ollama, openai, anthropic, gemini or azure_openai.</param>
    /// <param name="body">The setup.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The setup without its secrets.</returns>
    [HttpPut("providers/{provider}", Name = "ai.settings.providers.update")]
    [ModuleAccess(AiCognitiveModule.Admin, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AiProviderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateProvider(string provider, [FromBody] JsonElement body, [FromServices] IValidator<ConfigureAiProviderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.ConfigureProviderAsync(provider, body, validator, cancellationToken).ConfigureAwait(false);
        var saved = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.provider_saved", "AI provider saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(saved, message));
    }

    /// <summary>
    /// Sets the zero-click policy of a workflow: auto-execute when the confidence is at or above the threshold and the amount below the
    /// limit, otherwise the item waits in the review workbench.
    /// </summary>
    /// <param name="workflow">The workflow.</param>
    /// <param name="body">The policy.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved rule.</returns>
    [HttpPut("rules/{workflow}", Name = "ai.settings.rules.update")]
    [ModuleAccess(AiCognitiveModule.Admin, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AutomationRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateRule(string workflow, [FromBody] JsonElement body, [FromServices] IValidator<ConfigureAutomationRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiCognitivePayload.ConfigureRuleAsync(workflow, body, validator, cancellationToken).ConfigureAwait(false);
        var saved = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_cognitive.messages.rule_saved", "Automation rule saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(saved, message));
    }
}
