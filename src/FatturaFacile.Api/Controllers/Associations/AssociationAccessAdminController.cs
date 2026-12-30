// <copyright file="AssociationAccessAdminController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.AccessAdmin;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The staff side of access control: readers, access log and occupancy.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationAccessAdminController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the readers (grid protocol).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of readers.</returns>
    [HttpGet("access-devices", Name = "associations.access-devices.index")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccessDeviceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Devices(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAccessDevicesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.devices_loaded", "Readers retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Registers a reader; its secret is shown only in this response.</summary>
    /// <param name="payload">The reader.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the reader and its secret.</returns>
    [HttpPost("access-devices", Name = "associations.access-devices.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RegisteredAccessDeviceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Register([FromBody] RegisterAssociationDevicePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RegisterCoreAsync(payload, cancellationToken);
    }

    /// <summary>Disables a reader.</summary>
    /// <param name="id">The device identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reader.</returns>
    [HttpPost("access-devices/{id:guid}/deactivate", Name = "associations.access-devices.deactivate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccessDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeactivateAccessDeviceCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.device_deactivated", "Reader disabled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows how many people are in an area.</summary>
    /// <param name="id">The area identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The occupancy and capacity.</returns>
    [HttpGet("access-areas/{id:guid}/occupancy", Name = "associations.access-areas.occupancy")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AreaOccupancyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Occupancy(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAreaOccupancyQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.occupancy_loaded", "Occupancy retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Replaces the secret of a reader; shown only in this response.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Secret replaced.</returns>
    [HttpPost("access-devices/{id:guid}/rotate-secret", Name = "associations.access-devices.rotate-secret")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RotatedDeviceSecretDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RotateSecret(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RotateAccessDeviceSecretCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.secret_rotated", "Secret replaced", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the access log (grid protocol).</summary>
    /// <param name="areaId">Only this area.</param>
    /// <param name="memberId">Only this member.</param>
    /// <param name="decision">Only this decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Access log retrieved.</returns>
    [HttpGet("access-logs", Name = "associations.access-logs.index")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccessLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Logs([FromQuery(Name = "area_id")] Guid? areaId, [FromQuery(Name = "member_id")] Guid? memberId, [FromQuery] string? decision, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAccessLogsQuery(GridRequestReader.Read(Request.Query), areaId, memberId, decision), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.access_logs_loaded", "Access log retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> RegisterCoreAsync(RegisterAssociationDevicePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new RegisterAccessDeviceCommand(payload.AreaId ?? Guid.Empty, payload.Name ?? string.Empty, payload.Direction),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.device_registered", "Reader registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
