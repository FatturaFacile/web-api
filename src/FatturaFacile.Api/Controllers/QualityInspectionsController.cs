// <copyright file="QualityInspectionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quality;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Quality inspection executions.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityInspectionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    /// <summary>Checks whether a source document can be released.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("release-check", Name = "quality.inspections.release-check")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ReleaseCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReleaseCheck(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        var sourceType = Text("source_type");
        Guid? sourceId = Guid.TryParse(Text("source_id"), out var id) ? id : null;
        var result = await mediator.Send(new CheckReleaseQuery(sourceType, sourceId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.release_check", "Release check", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the inspections.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("inspections", Name = "quality.inspections.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InspectionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        Guid? Id(string key) => Guid.TryParse(Request.Query[key], out var id) ? id : null;
        var query = new ListInspectionsQuery
        {
            Grid = GridRequestReader.Read(Request.Query),
            Status = Text("status"),
            Stage = Text("stage"),
            Result = Text("result"),
            ProductId = Id("product_id"),
            LotId = Id("lot_id"),
            SourceType = Text("source_type"),
            SourceId = Id("source_id"),
            ControlPlanId = Id("control_plan_id"),
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("quality.message.inspections", "Inspections", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Opens inspections by hand.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("inspections", Name = "quality.inspections.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InspectionDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<TriggerInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityInspectionPayload.TriggerAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.inspection_saved", "Inspection saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows an inspection.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("inspections/{id:guid}", Name = "quality.inspections.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InspectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetInspectionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.inspection", "Inspection", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records measurements and optionally closes the inspection.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("inspections/{id:guid}/measurements", Name = "quality.inspections.measurements")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InspectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Measurements(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordMeasurementsCommand> validator, CancellationToken cancellationToken)
    {
        var title = await messages.TranslateAsync("quality.message.inspection_failed", "Failed inspection", cancellationToken).ConfigureAwait(false);
        var command = await QualityInspectionPayload.MeasurementsAsync(id, title, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Concedes a failed inspection.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("inspections/{id:guid}/concede", Name = "quality.inspections.concede")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InspectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Concede(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ConcedeInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityInspectionPayload.ConcessionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Cancels an open inspection.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("inspections/{id:guid}/cancel", Name = "quality.inspections.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InspectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken) =>
        SavedAsync(new CancelInspectionCommand(id), cancellationToken);

    private async Task<IActionResult> SavedAsync(IRequest<InspectionDto> command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.inspection_saved", "Inspection saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
