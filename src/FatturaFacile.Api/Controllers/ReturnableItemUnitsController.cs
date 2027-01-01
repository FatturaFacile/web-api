// <copyright file="ReturnableItemUnitsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ReturnableItems;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The serialized units, module "rti".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rti/units")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnableItemUnitsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = ReturnableItemsController.Module;

    /// <summary>The units.</summary>
    /// <param name="status">Status filter.</param>
    /// <param name="typeId">Container type filter.</param>
    /// <param name="holderType">Current holder kind filter.</param>
    /// <param name="holderId">Current holder identifier filter.</param>
    /// <param name="warehouseId">Warehouse filter.</param>
    /// <param name="search">Text searched in the codes and names.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One parameter per query string filter.")]
    [HttpGet("", Name = "rti.units.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Index(
        [FromQuery] string? status,
        [FromQuery(Name = "rti_container_type_id")] Guid? typeId,
        [FromQuery(Name = "holder_type")] string? holderType,
        [FromQuery(Name = "holder_id")] Guid? holderId,
        [FromQuery(Name = "warehouse_id")] Guid? warehouseId,
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiUnitsQuery(status, typeId, holderType, holderId, warehouseId, search, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>Reads a scanned code.</summary>
    /// <param name="code">Serial number, QR code or RFID EPC.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("scan/{code}", Name = "rti.units.scan")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Scan(string code, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ScanRtiUnitQuery(code), cancellationToken).ConfigureAwait(false)));

    /// <summary>One unit.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("{id:guid}", Name = "rti.units.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiUnitQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>The history of a unit.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("{id:guid}/timeline", Name = "rti.units.timeline")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Timeline(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiUnitTimelineQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Registers a unit.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("", Name = "rti.units.store")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Store([FromBody] RtiUnitInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveRtiUnitCommand(Id: null, input), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(data, await MessageAsync("unit_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Registers a numbered batch.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("generate", Name = "rti.units.generate")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Generate([FromBody] RtiGenerateUnitsInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new GenerateRtiUnitsCommand(input), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(data, await MessageAsync("units_generated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a unit.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPut("{id:guid}", Name = "rti.units.update")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Update(Guid id, [FromBody] RtiUnitInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveRtiUnitCommand(id, input), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("unit_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a unit without history.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpDelete("{id:guid}", Name = "rti.units.destroy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new DeleteRtiUnitCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("unit_deleted", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, CancellationToken cancellationToken) =>
        messages.TranslateAsync("RTI.MSG." + key, "Operation successful", cancellationToken);
}
