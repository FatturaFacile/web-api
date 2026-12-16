// <copyright file="WmsPackingParcelsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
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
/// The parcels of the packing workbench, module "wms" (Laravel "PackingWorkbenchController"): change, weigh, close, delete and
/// print the label.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/packing/parcels")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsPackingParcelsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Sets the packaging, the dimensions and the content of an open parcel.</summary>
    /// <param name="id">The parcel.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parcel as changed.</returns>
    [HttpPut("{id:guid}", Name = "wms.packing.parcels.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShipmentParcelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<UpdatePackingParcelCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPackingPayload.UpdateParcelAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "packing_parcel_updated", "Parcel updated", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the weight of an open parcel.</summary>
    /// <param name="id">The parcel.</param>
    /// <param name="body">The source and the weight.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parcel as weighed.</returns>
    [HttpPost("{id:guid}/weight", Name = "wms.packing.parcels.weight")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShipmentParcelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Weight(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordParcelWeightCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPackingPayload.WeightAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "packing_parcel_weighed", "Weight recorded", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes a parcel: it gets its SSCC and its carrier label.</summary>
    /// <param name="id">The parcel.</param>
    /// <param name="body">The format of the label; may be left out.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parcel as closed.</returns>
    [HttpPost("{id:guid}/close", Name = "wms.packing.parcels.close")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShipmentParcelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<ClosePackingParcelCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPackingPayload.CloseParcelAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), "packing_parcel_closed", "Parcel closed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Removes an open parcel and its content.</summary>
    /// <param name="id">The parcel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.packing.parcels.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePackingParcelCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Prints the carrier label of a closed parcel.</summary>
    /// <param name="id">The parcel.</param>
    /// <param name="format">"zpl" (default) or "pdf".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The label file.</returns>
    [HttpGet("{id:guid}/label", Name = "wms.packing.parcels.label")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Label(Guid id, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        var label = await mediator.Send(new GetPackingParcelLabelQuery(id, format?.ToLowerInvariant()), cancellationToken).ConfigureAwait(false);
        Response.Headers.ContentDisposition = $"inline; filename=\"{label.FileName}\"";
        return File(label.Content.ToArray(), label.ContentType);
    }

    private async Task<IActionResult> RespondAsync(ShipmentParcelDto parcel, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("wms.messages." + key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(parcel, message));
    }
}
