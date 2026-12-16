// <copyright file="WmsPickingTaskLinesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.PickingTasks;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The stops of the pick tasks, module "wms" (Laravel "PickingTaskLineController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/picking/task-lines")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsPickingTaskLinesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Checks a scan against the next step of a stop.</summary>
    /// <param name="id">The stop.</param>
    /// <param name="body">The scan.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/scan", Name = "wms.picking.task-lines.scan")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PickingScanResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Scan(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ScanPickingTaskLineQuery> validator, CancellationToken cancellationToken)
    {
        var query = await WmsPickingTaskPayload.ScanAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(query, "picking_scan_checked", "Scan checked", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Confirms a stop.</summary>
    /// <param name="id">The stop.</param>
    /// <param name="body">The quantity taken; the requested one when absent.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/confirm", Name = "wms.picking.task-lines.confirm")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingTaskLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<ConfirmPickingTaskLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPickingTaskPayload.ConfirmLineAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "picking_line_confirmed", "Pick line confirmed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows what a short pick would post.</summary>
    /// <param name="id">The stop.</param>
    /// <param name="body">The quantity found and the reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/short/preview", Name = "wms.picking.task-lines.short-preview")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PickingShortPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ShortPreview(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PreviewPickingShortQuery> validator, CancellationToken cancellationToken)
    {
        var query = await WmsPickingTaskPayload.PreviewShortAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(query, "picking_short_previewed", "Short pick previewed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes a stop with less than requested.</summary>
    /// <param name="id">The stop.</param>
    /// <param name="body">The quantity found and the reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/short", Name = "wms.picking.task-lines.short")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingShortResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CloseShort(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ShortPickingTaskLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPickingTaskPayload.ShortAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "picking_line_short", "Pick line closed short", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Puts a stop aside.</summary>
    /// <param name="id">The stop.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/skip", Name = "wms.picking.task-lines.skip")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingTaskLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Skip(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new SkipPickingTaskLineCommand(id), "picking_line_skipped", "Pick line put aside", cancellationToken);

    private async Task<IActionResult> RespondAsync<T>(IRequest<T> request, string key, string fallback, CancellationToken cancellationToken)
        where T : notnull
    {
        var data = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages." + key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
