// <copyright file="PrivacyProcessingActivitiesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Compliance.Activities;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The record of processing activities (GDPR art. 30, nLPD art. 12; Laravel "PrivacyComplianceController", module "system").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/privacy/processing-activities")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacyProcessingActivitiesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the privacy endpoints (owners and administrators).
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Lists the processing activities, by title.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activities.</returns>
    [HttpGet("", Name = "settings.privacy.processing-activities.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrivacyProcessingActivityDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var activities = await mediator.Send(new ListPrivacyProcessingActivitiesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(activities, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Registers a processing activity. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The activity fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity.</returns>
    [HttpPost("", Name = "settings.privacy.processing-activities.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyProcessingActivityDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePrivacyProcessingActivityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePrivacyProcessingActivityCommand(
            reader.ReadString(body, "title").Value,
            reader.ReadString(body, "purpose").Value,
            reader.ReadString(body, "legal_basis").Value,
            reader.ReadStringList(body, "data_categories").Value,
            reader.ReadStringList(body, "subject_categories").Value,
            reader.ReadStringList(body, "recipients").Value,
            reader.ReadStringList(body, "cross_border_countries").Value,
            reader.ReadString(body, "transfer_safeguards").Value,
            reader.ReadString(body, "retention_period").Value,
            reader.ReadString(body, "security_measures").Value,
            reader.ReadString(body, "status").Value);
        var activity = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(activity, await messages.TranslateAsync("privacy.messages.activity_registered", "Processing activity registered in Art. 30 GDPR / Art. 12 nLPD RoPA", cancellationToken).ConfigureAwait(false)));
    }
}
