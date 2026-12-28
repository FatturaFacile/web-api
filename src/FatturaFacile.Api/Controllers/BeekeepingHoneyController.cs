// <copyright file="BeekeepingHoneyController.cs" company="Fattura Facile">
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
/// The honey room: super intakes, extraction batches, analysis, jarring and HACCP traceability.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/beekeeping")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BeekeepingHoneyController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BeekeepingApiariesController.Module;

    private static readonly string[] TruthyValues = ["1", "true", "on", "yes"];

    /// <summary>Lists the super intakes.</summary>
    /// <param name="pending">"1" or "true" to keep only the supers not yet extracted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("intakes", Name = "beekeeping.intakes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SuperIntakeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Intakes([FromQuery] string? pending, CancellationToken cancellationToken)
    {
        var pendingOnly = TruthyValues.Contains(pending, StringComparer.OrdinalIgnoreCase);
        return Ok(ApiResponse.Success(await mediator.Send(new ListSuperIntakesQuery(pendingOnly), cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Records a super intake.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("intakes", Name = "beekeeping.intakes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SuperIntakeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreIntake(
        [FromBody] JsonElement body,
        [FromServices] IValidator<RecordSuperIntakeCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingHoneyPayload.IntakeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.intakeRecorded", "Super intake recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Lists the extraction batches.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("batches", Name = "beekeeping.batches.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExtractionBatchDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Batches(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListExtractionBatchesQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Opens an extraction batch.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("batches", Name = "beekeeping.batches.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExtractionBatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreBatch(
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateExtractionBatchCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingHoneyPayload.BatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.batchCreated", "Extraction batch created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Returns one extraction batch with intakes and jarring runs.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("batches/{id:guid}", Name = "beekeeping.batches.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ExtractionBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowBatch(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetExtractionBatchQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Records the maturation and laboratory analysis of a batch.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("batches/{id:guid}/analysis", Name = "beekeeping.batches.analysis")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExtractionBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Analysis(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<RecordBatchAnalysisCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingHoneyPayload.AnalysisAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.analysisRecorded", "Analysis recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a jarring run and deducts the packaging stock.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("batches/{id:guid}/jarring", Name = "beekeeping.batches.jarring")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JarringRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Jar(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<RecordJarringRunCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingHoneyPayload.JarringAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.jarringRecorded", "Jarring recorded and stock deducted.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Traces a jar lot back to its batch, supers, apiaries and treatments.</summary>
    /// <param name="lotCode">The jar lot code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("traceability/backward/{lotCode}", Name = "beekeeping.traceability.backward")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TraceabilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TraceBackward(string lotCode, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new TraceBackwardQuery(lotCode), cancellationToken).ConfigureAwait(false)));

    /// <summary>Traces an apiary, intake or batch forward to the jar lots.</summary>
    /// <param name="type">"apiary" (default), "intake" or "batch".</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("traceability/forward", Name = "beekeeping.traceability.forward")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TraceabilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TraceForward([FromQuery] string? type, [FromQuery] string? id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new TraceForwardQuery(type, id), cancellationToken).ConfigureAwait(false)));
}
