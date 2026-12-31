// <copyright file="ChildcareStaffController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Childcare;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Childcare;

/// <summary>Staff hours.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/childcare")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ChildcareStaffController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "childcare";

    /// <summary>Records the hours of a staff member. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="command">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("staff-shifts", Name = "childcare.staff-shifts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChildcareStaffShiftDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreShift([FromBody] CreateChildcareStaffShiftCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.shift_created", "Shift recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Returns the minutes worked per staff member.</summary>
    /// <param name="month">The month, yyyy-MM.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("staff-hours", Name = "childcare.staff-hours")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChildcareStaffHoursDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StaffHours([FromQuery] string? month, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetChildcareStaffHoursQuery(month), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.staff_hours_loaded", "Staff hours retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
