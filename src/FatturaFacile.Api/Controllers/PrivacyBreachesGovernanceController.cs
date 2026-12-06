// <copyright file="PrivacyBreachesGovernanceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Privacy.Governance;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Governance.Breaches;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Data breach incidents with the 72 hour notification clock (Laravel "BreachIncidentController", module "system").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/privacy/breaches")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacyBreachesGovernanceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the privacy governance endpoints.
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// The page size of the privacy lists when "per_page" is missing.
    /// </summary>
    public const int DefaultPerPage = 50;

    /// <summary>
    /// Lists the incidents, newest detection first, with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "privacy.governance.breaches.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DataBreachIncidentDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDataBreachIncidentsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage)), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>
    /// Lists the incidents whose authority notification is pending, closest deadline first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The incidents.</returns>
    [HttpGet("active-countdown", Name = "privacy.governance.breaches.active-countdown")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DataBreachIncidentDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ActiveCountdown(CancellationToken cancellationToken)
    {
        var incidents = await mediator.Send(new ListActiveBreachCountdownQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.breach_countdown", "Active breach countdown retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(incidents, message));
    }

    /// <summary>
    /// Logs an incident. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The incident fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created incident.</returns>
    [HttpPost("", Name = "privacy.governance.breaches.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DataBreachIncidentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveDataBreachIncidentCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DataBreachIncidentPayload.Parse(body);
        var incident = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.breach_created", "Data breach incident logged successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(incident, message));
    }

    /// <summary>
    /// Updates an incident; every field is optional.
    /// </summary>
    /// <param name="id">The incident identifier.</param>
    /// <param name="body">The incident fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The incident.</returns>
    [HttpPut("{id:guid}", Name = "privacy.governance.breaches.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DataBreachIncidentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveDataBreachIncidentCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DataBreachIncidentPayload.Parse(body, id);
        var incident = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.breach_updated", "Data breach incident updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(incident, message));
    }

    /// <summary>
    /// Gets the pre-filled notification draft for the competent authorities.
    /// </summary>
    /// <param name="id">The incident identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier.</returns>
    [HttpGet("{id:guid}/notification-dossier", Name = "privacy.governance.breaches.notification-dossier")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BreachDossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Dossier(Guid id, CancellationToken cancellationToken)
    {
        var dossier = await mediator.Send(new GetBreachNotificationDossierQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.breach_dossier", "Breach notification dossier retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dossier, message));
    }
}
