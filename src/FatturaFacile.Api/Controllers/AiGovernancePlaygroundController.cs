// <copyright file="AiGovernancePlaygroundController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiGovernance;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.AiGovernance.Options;
using FatturaFacile.Application.AiGovernance.Playground;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The sandbox of the data protection officer (no model is called) and the option lists of the AI governance screens.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai-governance")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiGovernancePlaygroundController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Previews the personal data found in a text, the placeholders and the route it would take, without calling a model, storing a
    /// vault entry or writing to the register (module "ai_governance", read). The text is never stored or logged.
    /// </summary>
    /// <param name="body">The body: "text" and optionally "data_sensitivity_class", "feature_code", "redaction_mode", "action_category".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpPost("playground/test-redaction", Name = "ai-governance.playground.test-redaction")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType<ApiResponse<RedactionPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TestRedaction([FromBody] JsonElement body, [FromServices] IValidator<TestRedactionQuery> validator, CancellationToken cancellationToken)
    {
        var query = await AiGovernancePayload.TestRedactionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.redaction_tested", "The redaction was tested.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>
    /// Reads the values of the enumerations the AI governance screens use (the labels come from the dictionary; module
    /// "ai_governance_self").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The option lists.</returns>
    [HttpGet("options", Name = "ai-governance.options")]
    [ModuleAccess(AiGovernanceModule.SelfService)]
    [ProducesResponseType<ApiResponse<OptionsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Options(CancellationToken cancellationToken)
    {
        var options = await mediator.Send(new GetOptionsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(options, message));
    }
}
