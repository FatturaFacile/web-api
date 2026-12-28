// <copyright file="BeekeepingVarroaController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Beekeeping;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Beekeeping;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The veterinary anti-varroa register and the withdrawal locks.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/beekeeping")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BeekeepingVarroaController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BeekeepingApiariesController.Module;

    /// <summary>Lists the hives of an apiary locked by a withdrawal period today.</summary>
    /// <param name="id">The apiary.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("apiaries/{id:guid}/locks", Name = "beekeeping.apiaries.locks")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BeekeepingLockDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Locks(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListApiaryLocksQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Returns the treatment register.</summary>
    /// <param name="apiaryId">The apiary filter.</param>
    /// <param name="year">The year filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("varroa/treatments", Name = "beekeeping.varroa.treatments.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VarroaTreatmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Treatments([FromQuery(Name = "apiary_id")] string? apiaryId, [FromQuery] string? year, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListVarroaTreatmentsQuery(apiaryId, year), cancellationToken).ConfigureAwait(false)));

    /// <summary>Registers a treatment.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("varroa/treatments", Name = "beekeeping.varroa.treatments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VarroaTreatmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register(
        [FromBody] JsonElement body,
        [FromServices] IValidator<RegisterVarroaTreatmentCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingRegisterPayload.TreatmentAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.treatmentRegistered", "Treatment registered: withdrawal period calculated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Lists the mite drop counts.</summary>
    /// <param name="hiveId">The hive filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("varroa/counts", Name = "beekeeping.varroa.counts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VarroaCountDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Counts([FromQuery(Name = "hive_id")] string? hiveId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListVarroaCountsQuery(hiveId), cancellationToken).ConfigureAwait(false)));

    /// <summary>Records a mite drop count.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("varroa/counts", Name = "beekeeping.varroa.counts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VarroaCountCreatedDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordCount(
        [FromBody] JsonElement body,
        [FromServices] IValidator<RecordVarroaCountCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingRegisterPayload.CountAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
