// <copyright file="MobileWorkforceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Mobile;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Workforce;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The geofenced work sites and the shift calendar of the employees.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mobile")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MobileWorkforceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the active work sites of the company by name.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The work sites.</returns>
    [HttpGet("work-sites", Name = "mobile.work-sites.index")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkSiteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> WorkSites(CancellationToken cancellationToken)
    {
        var sites = await mediator.Send(new ListWorkSitesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sites, message));
    }

    /// <summary>
    /// Creates a work site ("name", "latitude", "longitude", "radius_meters" from 10 to 5000, "is_active"). Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The work site.</returns>
    [HttpPost("work-sites", Name = "mobile.work-sites.store")]
    [ModuleAccess(MobileModule.WorkSitesAdmin, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkSiteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreWorkSite([FromBody] JsonElement body, [FromServices] IValidator<CreateWorkSiteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MobileWorkforcePayload.CreateWorkSiteAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var site = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.work_site_created", "Work site created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(site, message));
    }

    /// <summary>Changes a work site; only the fields that are sent change.</summary>
    /// <param name="id">The work site.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved work site.</returns>
    [HttpPut("work-sites/{id:guid}", Name = "mobile.work-sites.update")]
    [ModuleAccess(MobileModule.WorkSitesAdmin, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkSiteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateWorkSite(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateWorkSiteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MobileWorkforcePayload.UpdateWorkSiteAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var site = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.work_site_updated", "Work site updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(site, message));
    }

    /// <summary>Deletes a work site.</summary>
    /// <param name="id">The work site.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("work-sites/{id:guid}", Name = "mobile.work-sites.destroy")]
    [ModuleAccess(MobileModule.WorkSitesAdmin, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyWorkSite(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWorkSiteCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.work_site_deleted", "Work site deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Lists the own shifts (this week and the next three by default; narrow it with "from" and "to"). The administrators of the
    /// attendance can read the shifts of another employee with "user_id".
    /// </summary>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shifts, the earliest first.</returns>
    [HttpGet("shifts", Name = "mobile.shifts.index")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ShiftDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Shifts([FromServices] IValidator<ListShiftsQuery> validator, CancellationToken cancellationToken)
    {
        var query = await MobileWorkforcePayload.ListShiftsAsync(Request.Query, validator, cancellationToken).ConfigureAwait(false);
        var shifts = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(shifts, message));
    }

    /// <summary>
    /// Plans a shift ("user_id", "work_site_id", "starts_at", "ends_at", "shift_type", "notes"). Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shift.</returns>
    [HttpPost("shifts", Name = "mobile.shifts.store")]
    [ModuleAccess(MobileModule.ShiftsAdmin, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShiftDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreShift([FromBody] JsonElement body, [FromServices] IValidator<CreateShiftCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MobileWorkforcePayload.CreateShiftAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var shift = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.shift_created", "Shift created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(shift, message));
    }

    /// <summary>Deletes a planned shift.</summary>
    /// <param name="id">The shift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("shifts/{id:guid}", Name = "mobile.shifts.destroy")]
    [ModuleAccess(MobileModule.ShiftsAdmin, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyShift(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteShiftCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.shift_deleted", "Shift deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
