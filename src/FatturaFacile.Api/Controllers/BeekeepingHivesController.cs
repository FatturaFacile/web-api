// <copyright file="BeekeepingHivesController.cs" company="Fattura Facile">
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
/// Hives, nuclei, queens and inspections.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/beekeeping")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BeekeepingHivesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BeekeepingApiariesController.Module;

    /// <summary>Lists the hives, optionally of one apiary or status.</summary>
    /// <param name="apiaryId">The apiary filter.</param>
    /// <param name="status">The status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The hives.</returns>
    [HttpGet("hives", Name = "beekeeping.hives.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<HiveDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "apiary_id")] string? apiaryId,
        [FromQuery] string? status,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListHivesQuery(apiaryId, status), cancellationToken).ConfigureAwait(false)));

    /// <summary>Returns one hive.</summary>
    /// <param name="id">The hive.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested hive.</returns>
    [HttpGet("hives/{id:guid}", Name = "beekeeping.hives.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<HiveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetHiveQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Resolves a scanned hive QR code.</summary>
    /// <param name="token">The QR token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The hive.</returns>
    [HttpGet("hives/by-qr/{token}", Name = "beekeeping.hives.by-qr")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<HiveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ByQr(string token, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetHiveByQrQuery(token), cancellationToken).ConfigureAwait(false)));

    /// <summary>Registers a hive or nucleus.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created hive.</returns>
    [HttpPost("hives", Name = "beekeeping.hives.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<HiveDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveHiveCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingPayload.HiveAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Updates a hive.</summary>
    /// <param name="id">The hive.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated hive.</returns>
    [HttpPut("hives/{id:guid}", Name = "beekeeping.hives.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<HiveDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveHiveCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingPayload.HiveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a hive.</summary>
    /// <param name="id">The hive.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpDelete("hives/{id:guid}", Name = "beekeeping.hives.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteHiveCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Returns the last 100 inspections of a hive.</summary>
    /// <param name="id">The hive.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inspections.</returns>
    [HttpGet("hives/{id:guid}/inspections", Name = "beekeeping.inspections.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<HiveInspectionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Inspections(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListHiveInspectionsQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Records an inspection of a hive.</summary>
    /// <param name="id">The hive.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inspection.</returns>
    [HttpPost("hives/{id:guid}/inspections", Name = "beekeeping.inspections.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<HiveInspectionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Inspect(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<RecordHiveInspectionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingPayload.InspectionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.inspectionSaved", "Inspection recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Records the same inspection on several hives of an apiary.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inspections.</returns>
    [HttpPost("inspections/batch", Name = "beekeeping.inspections.batch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<HiveInspectionDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Batch(
        [FromBody] JsonElement body,
        [FromServices] IValidator<RecordInspectionBatchCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingPayload.BatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.inspectionsSaved", "Inspections recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
