// <copyright file="AnalyticalSchedulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AnalyticalAccounting;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AnalyticalAccounting.Schedules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The step-down schedules of the analytical accounting (Mod 018): the ordered cascade of sending centers with their drivers, module "analytical_accounting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/analytical/schedules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticalSchedulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AnalyticalCentersController.Module;

    /// <summary>Lists the schedules by name, a page at a time, with their steps.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of schedules.</returns>
    [HttpGet(Name = "analytical.schedules.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScheduleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSchedulesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("analyticalApi.message.schedules", "Apportionment schedules", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a step-down schedule with its steps. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new schedule.</returns>
    [HttpPost(Name = "analytical.schedules.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScheduleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AnalyticalSchedulePayload.ScheduleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.schedule_saved", "Apportionment schedule saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets one schedule with its steps.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schedule with its steps.</returns>
    [HttpGet("{id:guid}", Name = "analytical.schedules.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetScheduleQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.schedule", "Apportionment schedule", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a schedule; its steps are replaced by the ones sent.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved schedule.</returns>
    [HttpPut("{id:guid}", Name = "analytical.schedules.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AnalyticalSchedulePayload.ScheduleChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.schedule_saved", "Apportionment schedule saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a schedule and its steps (soft delete); the runs that followed it are kept.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("{id:guid}", Name = "analytical.schedules.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteScheduleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
