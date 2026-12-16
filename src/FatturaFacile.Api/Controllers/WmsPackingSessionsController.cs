// <copyright file="WmsPackingSessionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.PackingWorkbench;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The packing workbench, module "wms" (Laravel "PackingWorkbenchController"): the universal scan, the batch ventilation, the
/// packing sessions with their parcels, the automatic cartonization, the one-click closure and the packing list.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/packing")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsPackingSessionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Resolves a cart compartment, a tote, a wave number or an order number and opens its packing session.</summary>
    /// <param name="body">The station and the scanned text.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The packing session, with what the scan matched.</returns>
    [HttpPost("scan", Name = "wms.packing.scan")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PackingSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Scan([FromBody] JsonElement body, [FromServices] IValidator<ScanPackingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPackingPayload.ScanAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "packing_scanned", "Packing session opened", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Tells which orders of a wave a scanned product belongs to.</summary>
    /// <param name="body">The wave and the scanned text.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item and the orders that still need it.</returns>
    [HttpPost("ventilation", Name = "wms.packing.ventilation")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<VentilationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ventilation([FromBody] JsonElement body, [FromServices] IValidator<VentilatePackingQuery> validator, CancellationToken cancellationToken)
    {
        var query = await WmsPackingPayload.VentilateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "packing_ventilation_retrieved", "Ventilation targets", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the packing sessions, latest first.</summary>
    /// <param name="status">The status to keep.</param>
    /// <param name="waveId">The wave to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of sessions, or the distinct values of a column.</returns>
    [HttpGet("sessions", Name = "wms.packing.sessions.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PackingSessionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, [FromQuery(Name = "wave_id")] string? waveId, CancellationToken cancellationToken)
    {
        var query = new ListPackingSessionsQuery(GridRequestReader.Read(Request.Query)) { Status = status, WaveId = waveId };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.packing_sessions_retrieved", "Packing sessions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows a packing session with the order, what is left to pack, the parcels and the next order.</summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session in full.</returns>
    [HttpGet("sessions/{id:guid}", Name = "wms.packing.sessions.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PackingSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        await RespondAsync(await mediator.Send(new GetPackingSessionQuery(id), cancellationToken).ConfigureAwait(false), "packing_session_retrieved", "Packing session retrieved", cancellationToken).ConfigureAwait(false);

    /// <summary>Adds the next parcel to a session.</summary>
    /// <param name="id">The session.</param>
    /// <param name="body">The packaging type; may be left out.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parcel created.</returns>
    [HttpPost("sessions/{id:guid}/parcels", Name = "wms.packing.sessions.parcels.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShipmentParcelDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddParcel(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<AddPackingParcelCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPackingPayload.AddParcelAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var parcel = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.packing_parcel_added", "Parcel added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(parcel, message));
    }

    /// <summary>Proposes the parcels of what is left to pack, or opens them with that content.</summary>
    /// <param name="id">The session.</param>
    /// <param name="body">The options: apply, replace_open and carton_codes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal and, when applied, the parcels created.</returns>
    [HttpPost("sessions/{id:guid}/cartonize", Name = "wms.packing.sessions.cartonize")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CartonizeResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cartonize(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<CartonizePackingSessionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPackingPayload.CartonizeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "packing_cartonized", "Cartonization completed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes the packed order: delivery note, packing list and the next order of the wave.</summary>
    /// <param name="id">The session.</param>
    /// <param name="body">The format of the labels; may be left out.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closure.</returns>
    [HttpPost("sessions/{id:guid}/close", Name = "wms.packing.sessions.close")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PackingCloseResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<ClosePackingSessionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPackingPayload.CloseSessionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "packing_session_closed", "Order packed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Cancels an open session and discards its parcels.</summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled session.</returns>
    [HttpPost("sessions/{id:guid}/cancel", Name = "wms.packing.sessions.cancel")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PackingSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken) =>
        await RespondAsync(await mediator.Send(new CancelPackingSessionCommand(id), cancellationToken).ConfigureAwait(false), "packing_session_cancelled", "Packing session cancelled", cancellationToken).ConfigureAwait(false);

    /// <summary>Reads the packing list of an order.</summary>
    /// <param name="id">The session.</param>
    /// <param name="format">"json" (default), "html" or "pdf".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The packing list.</returns>
    [HttpGet("sessions/{id:guid}/packing-list", Name = "wms.packing.sessions.packing-list")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PackingSessionListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PackingList(Guid id, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        var document = await mediator.Send(new GetPackingSessionListQuery(id, format?.ToLowerInvariant()), cancellationToken).ConfigureAwait(false);
        if (document.Data is { } list)
        {
            return await RespondAsync(list, "packing_list_retrieved", "Packing list retrieved", cancellationToken).ConfigureAwait(false);
        }

        if (document.Html is { } html)
        {
            return Content(html, "text/html; charset=utf-8");
        }

        Response.Headers.ContentDisposition = $"inline; filename=\"{document.FileName}\"";
        return File(document.Pdf.ToArray(), "application/pdf");
    }

    private async Task<IActionResult> RespondAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("wms.messages." + key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
