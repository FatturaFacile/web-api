// <copyright file="ResourcePlanningSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ResourceCapacity;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ResourceCapacity;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Utilization targets and holiday calendars, module "resource_planning".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/resource-planning")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ResourcePlanningSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "resource_planning";

    private const int RowsPerPage = 200;

    /// <summary>Lists the utilization targets.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("utilization-targets", Name = "resource-planning.targets.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Targets(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRpTargetsQuery(GridRequestReader.Read(Request.Query, RowsPerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "rp.message.targets", "Utilization targets retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sets a utilization target.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("utilization-targets", Name = "resource-planning.targets.set")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SetTarget([FromBody] JsonElement body, [FromServices] IValidator<SetRpTargetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RpPayload.TargetAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.target_saved", "Utilization target saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Resolves the holidays of a working location.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("holidays", Name = "resource-planning.holidays.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Holidays(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRpHolidaysQuery(Text("country"), Text("region"), Text("municipality"), Text("year")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.holidays", "Holidays retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the recorded local holidays.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("local-holidays", Name = "resource-planning.local-holidays.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> LocalHolidays(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRpLocalHolidaysQuery(GridRequestReader.Read(Request.Query, RowsPerPage)), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "rp.message.local_holidays", "Local holidays retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records a local holiday.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("local-holidays", Name = "resource-planning.local-holidays.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreLocalHoliday([FromBody] JsonElement body, [FromServices] IValidator<CreateRpLocalHolidayCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RpPayload.LocalHolidayAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.local_holiday_added", "Local holiday added.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Removes a local holiday of the tenant.</summary>
    /// <param name="id">The holiday.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("local-holidays/{id:guid}", Name = "resource-planning.local-holidays.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyLocalHoliday(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRpLocalHolidayCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;

    private async Task<IActionResult> ListedAsync<T>(GridResult<T> result, string key, string fallback, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var page = result.Page!;
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Items, message, page.ToMeta()));
    }
}
