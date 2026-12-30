// <copyright file="FiscalDevicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Fiscal devices: registry, connection test and status.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-printers")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalPrintersModule.Name)]
public sealed class FiscalDevicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>What the forms of the module offer.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("options", Name = "fiscal-printers.options")]
    [ProducesResponseType<ApiResponse<FiscalPrinterFormOptionsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Options(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFiscalPrinterFormOptionsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.options", "Options of the fiscal printers retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the fiscal devices.</summary>
    /// <param name="countryCode">"IT" or "CH".</param>
    /// <param name="status">The state.</param>
    /// <param name="search">Part of the name, serial number or address.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("devices", Name = "fiscal-printers.devices.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FiscalDeviceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "country_code")] string? countryCode, [FromQuery] string? status, [FromQuery(Name = "q")] string? search, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFiscalDevicesQuery(countryCode, status, search, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.listed", "Records retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>Shows a fiscal device.</summary>
    /// <param name="id">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("devices/{id:guid}", Name = "fiscal-printers.devices.show")]
    [ProducesResponseType<ApiResponse<FiscalDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFiscalDeviceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.device_shown", "Fiscal device retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a fiscal device.</summary>
    /// <param name="body">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("devices", Name = "fiscal-printers.devices.store")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalDeviceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] SaveFiscalDeviceCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.device_created", "Fiscal device created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Changes a fiscal device; only the values sent are applied.</summary>
    /// <param name="id">The device.</param>
    /// <param name="body">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("devices/{id:guid}", Name = "fiscal-printers.devices.update")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] SaveFiscalDeviceCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return UpdateCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Deletes a device without an open day.</summary>
    /// <param name="id">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("devices/{id:guid}", Name = "fiscal-printers.devices.destroy")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteFiscalDeviceCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.device_deleted", "Fiscal device deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Checks that a device answers.</summary>
    /// <param name="id">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("devices/{id:guid}/test-connection", Name = "fiscal-printers.devices.test-connection")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalConnectionTestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TestConnection(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestFiscalDeviceConnectionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.connection_tested", "Connection tested.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Asks a device for its status.</summary>
    /// <param name="id">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("devices/{id:guid}/status", Name = "fiscal-printers.devices.status")]
    [ProducesResponseType<ApiResponse<FiscalDeviceStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Status(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CheckFiscalDeviceStatusCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.status_checked", "Device status retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Closes the fiscal day of a device (Z closure).</summary>
    /// <param name="id">The device.</param>
    /// <param name="body">The day to close; today when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("devices/{id:guid}/z-closure", Name = "fiscal-printers.devices.z-closure")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalClosureDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ZClosure(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ExecuteFiscalZClosureCommand? body, CancellationToken cancellationToken)
    {
        var command = (body ?? new ExecuteFiscalZClosureCommand()) with { DeviceId = id };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.closure_executed", "Daily Z closure executed.", CancellationToken.None).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, SaveFiscalDeviceCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body.For(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.device_updated", "Fiscal device updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
