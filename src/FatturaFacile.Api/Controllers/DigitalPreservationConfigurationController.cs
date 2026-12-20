// <copyright file="DigitalPreservationConfigurationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DigitalPreservation;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The setup of the digital preservation: the configuration, the connection to the conservator, the figures and the procedure dossiers.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/preservation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DigitalPreservationConfigurationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "digital_preservation";

    /// <summary>Reads the configuration of the digital preservation. The credentials are never returned, only has_credentials and has_tsa_credentials; a company that never saved one gets the defaults.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("configuration", Name = "digital-preservation.configuration.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PreservationConfigurationDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowConfiguration(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPreservationConfigurationQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.configuration_retrieved", "Preservation configuration retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the configuration (owners and administrators). The body needs jurisdiction (it, ch or both), provider (local, aruba, infocert, namirial or swisscom), auto_seal_frequency (manual, daily, weekly or monthly), default_retention_years (10 to 50) and is_active; it may carry credentials and tsa_credentials (objects of strings; left out they are kept, an empty object clears them), preservation_officer_name, preservation_officer_tax_code and tsa_url (a public https address). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("configuration", Name = "digital-preservation.configuration.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateConfiguration([FromBody] JsonElement body, [FromServices] IValidator<SavePreservationConfigurationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DigitalPreservationPayload.SaveConfigurationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.configuration_saved", "Preservation configuration saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Tests the connection to the conservator of the configuration. An unreachable conservator is a 200 with ok false.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("configuration/test-connection", Name = "digital-preservation.configuration.test")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationConnectionDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> TestConnection(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestPreservationConnectionCommand(), cancellationToken).ConfigureAwait(false);
        var message = result.Ok
            ? await messages.TranslateAsync("digital_preservation.message.connection_ok", TestPreservationConnectionCommandHandler.SuccessMessage, cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("digital_preservation.message.connection_failed", TestPreservationConnectionCommandHandler.FailureMessage, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result with { Message = message }, message));
    }

    /// <summary>Reads the figures of the digital preservation: the batches by state, the documents, the periodic checks, the configuration and the dossier in force.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dashboard", Name = "digital-preservation.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PreservationDashboardDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPreservationDashboardQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.dashboard_retrieved", "Preservation dashboard retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the versions of the procedure dossier (the GeBueV procedure documentation), the newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("gebuev/dossiers", Name = "digital-preservation.gebuev.dossiers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProcedureDossierDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dossiers(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListProcedureDossiersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.dossiers_listed", "Procedure dossiers retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Writes a new draft version of the procedure dossier. The body needs title (200 characters at most), organisation_description, responsibilities, process_description, technical_description, security_measures and periodic_check_policy (20000 characters at most each), and valid_from (Y-m-d). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("gebuev/dossiers", Name = "digital-preservation.gebuev.dossiers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProcedureDossierDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreDossier([FromBody] JsonElement body, [FromServices] IValidator<CreateProcedureDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DigitalPreservationPayload.CreateDossierAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.dossier_created", "Procedure dossier created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Approves a draft procedure dossier (owners and administrators); the dossier in force becomes superseded. A dossier that is not a draft answers 409.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("gebuev/dossiers/{id:guid}/approve", Name = "digital-preservation.gebuev.dossiers.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProcedureDossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ApproveDossier(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApproveProcedureDossierCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("digital_preservation.message.dossier_approved", "Procedure dossier approved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
