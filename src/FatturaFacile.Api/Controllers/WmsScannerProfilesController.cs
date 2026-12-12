// <copyright file="WmsScannerProfilesController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.ScannerProfiles;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The scanner hardware profiles, module "wms" (Laravel "ScannerProfileController"): list, create, show, change and delete the
/// Zebra DataWedge, Honeywell, Datalogic, UHF RFID, camera and keyboard wedge settings that devices share.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/scanner-profiles")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsScannerProfilesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the scanner profiles by code.</summary>
    /// <param name="vendorDriver">The driver to keep.</param>
    /// <param name="search">Part of the code or the name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of profiles, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.scanner-profiles.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScannerProfileDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "vendor_driver")] string? vendorDriver,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListScannerProfilesQuery(GridRequestReader.Read(Request.Query), vendorDriver, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.scanner_profiles_retrieved", "Scanner profiles", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a scanner profile; a default profile is the one a new device of the same driver is given.</summary>
    /// <param name="body">The profile.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile created.</returns>
    [HttpPost("", Name = "wms.scanner-profiles.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScannerProfileDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateScannerProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsScanningPayload.CreateProfileAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var profile = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.scanner_profile_created", "Scanner profile created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(profile, message));
    }

    /// <summary>Reads a scanner profile with its settings.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile with its settings.</returns>
    [HttpGet("{id:guid}", Name = "wms.scanner-profiles.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<ScannerProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var profile = await mediator.Send(new GetScannerProfileQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.scanner_profile_retrieved", "Scanner profile retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(profile, message));
    }

    /// <summary>Changes a scanner profile: only the fields that are sent change.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile with its settings.</returns>
    [HttpPut("{id:guid}", Name = "wms.scanner-profiles.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScannerProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateScannerProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsScanningPayload.UpdateProfileAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var profile = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.scanner_profile_updated", "Scanner profile updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(profile, message));
    }

    /// <summary>Deletes a scanner profile that no device uses.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.scanner-profiles.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteScannerProfileCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
