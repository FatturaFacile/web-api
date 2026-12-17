// <copyright file="ManufacturingCockpitController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProductionPlanning;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Controllers;

/// <summary>The plant cockpit, the machine state stream and the production genealogy, module "manufacturing".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ManufacturingCockpitController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "manufacturing";

    /// <summary>Reads the cockpit.</summary>
    /// <param name="windowDays">The days of the KPI window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("cockpit", Name = "manufacturing.cockpit")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CockpitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Cockpit([FromQuery(Name = "window_days")] string? windowDays, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCockpitQuery(Number(windowDays, 30)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.cockpit", "Manufacturing cockpit", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Streams the machine states as server-sent events: a "machines" event at once and on every change, heartbeats in
    /// between. The stream ends after "seconds" (at most 55) and the client reconnects.
    /// </summary>
    /// <param name="seconds">The length of the stream.</param>
    /// <param name="interval">The seconds between reads.</param>
    /// <param name="json">The JSON options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stream.</returns>
    [HttpGet("machines/stream", Name = "manufacturing.machines.stream")]
    [ModuleAccess(Module)]
    [Produces("text/event-stream")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Stream([FromQuery(Name = "seconds")] string? seconds, [FromQuery(Name = "interval")] string? interval, [FromServices] IOptions<JsonOptions> json, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(json);
        return StreamCoreAsync(seconds, interval, json.Value.JsonSerializerOptions, cancellationToken);
    }

    /// <summary>Reads the genealogy of a production order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("production-orders/{id:guid}/genealogy", Name = "manufacturing.production_orders.genealogy")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ProductionGenealogyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Genealogy(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProductionGenealogyQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.genealogy", "Production genealogy", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private static int Number(string? value, int fallback) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : fallback;

    private async Task<IActionResult> StreamCoreAsync(string? seconds, string? interval, JsonSerializerOptions options, CancellationToken cancellationToken)
    {
        var length = TimeSpan.FromSeconds(Math.Clamp(Number(seconds, 50), 1, 55));
        var pause = TimeSpan.FromSeconds(Math.Clamp(Number(interval, 3), 1, 10));
        Response.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache, no-transform";
        Response.Headers["X-Accel-Buffering"] = "no";
        await Response.WriteAsync("retry: 3000\n\n", cancellationToken).ConfigureAwait(false);
        var started = TimeProvider.System.GetTimestamp();
        string? last = null;
        while (true)
        {
            var states = await mediator.Send(new GetMachineStatesQuery(), cancellationToken).ConfigureAwait(false);
            var payload = JsonSerializer.Serialize(states, options);
            await Response.WriteAsync(string.Equals(payload, last, StringComparison.Ordinal) ? ": heartbeat\n\n" : $"event: machines\ndata: {payload}\n\n", cancellationToken).ConfigureAwait(false);
            await Response.Body.FlushAsync(cancellationToken).ConfigureAwait(false);
            last = payload;
            if (TimeProvider.System.GetElapsedTime(started) + pause >= length)
            {
                return new EmptyResult();
            }

            await Task.Delay(pause, cancellationToken).ConfigureAwait(false);
        }
    }
}
