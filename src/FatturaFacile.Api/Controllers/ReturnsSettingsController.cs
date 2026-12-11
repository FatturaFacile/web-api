// <copyright file="ReturnsSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Returns;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Returns.Settings;
using FatturaFacile.Application.Returns.Warranties;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The return window, the reason codes and the reverse logistics configuration, module "returns" (Laravel "SettingsController" and
/// "ReverseLogisticsConfigController"). Everyone with access reads them; the writers of the module change them. Send an
/// "Idempotency-Key" header on the changes to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ReturnsModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnsSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the return window and the reason codes of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("settings", Name = "returns.settings.show")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<ReturnsSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetReturnsSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }

    /// <summary>Changes the return window.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpPut("settings", Name = "returns.settings.update")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReturnsSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdateReturnsSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReturnsPayload.SettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var settings = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.settings_saved", "The settings were saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, message));
    }

    /// <summary>Lists the reason codes; "active=true" lists only the codes a new return can use.</summary>
    /// <param name="active">Whether only the active codes are listed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reason codes.</returns>
    [HttpGet("reason-codes", Name = "returns.reasons.index")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ReasonCodeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Reasons([FromQuery(Name = "active")] string? active, CancellationToken cancellationToken)
    {
        var reasons = await mediator.Send(new ListReasonCodesQuery(ListWarrantiesQueryValidator.IsTruthy(active)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(reasons, message));
    }

    /// <summary>Adds a reason code (lowercase letters, digits and underscores, unique in the company).</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created reason code.</returns>
    [HttpPost("reason-codes", Name = "returns.reasons.store")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReasonCodeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreReason([FromBody] JsonElement body, [FromServices] IValidator<CreateReasonCodeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReturnsPayload.NewReasonAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var reason = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.reason_saved", "The reason code was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(reason, message));
    }

    /// <summary>Changes the label and the flags of a reason code; the code is fixed once created.</summary>
    /// <param name="id">The reason code identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reason code.</returns>
    [HttpPut("reason-codes/{id:guid}", Name = "returns.reasons.update")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReasonCodeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateReason(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateReasonCodeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReturnsPayload.ReasonAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var reason = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.reason_saved", "The reason code was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(reason, message));
    }

    /// <summary>Removes a reason code; a code used by a return is deactivated instead ("deleted": false).</summary>
    /// <param name="id">The reason code identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the code was removed.</returns>
    [HttpDelete("reason-codes/{id:guid}", Name = "returns.reasons.delete")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeleteReasonCodeResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteReason(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteReasonCodeCommand(id), cancellationToken).ConfigureAwait(false);
        var key = result.Deleted ? "returns.messages.reason_deleted" : "returns.messages.reason_deactivated";
        var fallback = result.Deleted ? "The reason code was removed." : "The reason code is in use and was deactivated.";
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the backend-seeded reverse logistics configuration: rules, reasons, grades and tax rules.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    [HttpGet("reverse-logistics/config", Name = "returns.reverse-logistics.config")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<ReverseLogisticsConfigDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ReverseLogistics(CancellationToken cancellationToken)
    {
        var config = await mediator.Send(new GetReverseLogisticsConfigQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(config, message));
    }
}
