// <copyright file="WmsCarrierServicesController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.CarrierServices;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The services of the shipping carriers with their cut-off, volumetric divisor and rate card, module "wms" (Laravel
/// "Enterprise\CarrierServiceController"): list, create, show, change and delete.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/carrier-services")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsCarrierServicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the carrier services by code.</summary>
    /// <param name="shippingCarrierId">The carrier to keep.</param>
    /// <param name="search">Part of the code or the name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of services, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.carrier-services.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CarrierServiceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "shipping_carrier_id")] string? shippingCarrierId,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCarrierServicesQuery(GridRequestReader.Read(Request.Query), shippingCarrierId, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.carrier_services_retrieved", "Carrier services", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a service of a shipping carrier. The code is unique in the company, the cut-off is "H:i", the volumetric divisor is
    /// between 1000 and 20000 and the rate card holds up to 500 lines. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The service.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the service.</returns>
    [HttpPost("", Name = "wms.carrier-services.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CarrierServiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCarrierServiceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.CreateCarrierServiceAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var service = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.carrier_service_created", "Carrier service created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(service, message));
    }

    /// <summary>Shows a carrier service with its carrier.</summary>
    /// <param name="id">The service.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The service with its carrier.</returns>
    [HttpGet("{id:guid}", Name = "wms.carrier-services.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<CarrierServiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var service = await mediator.Send(new GetCarrierServiceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.carrier_service_retrieved", "Carrier service retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(service, message));
    }

    /// <summary>
    /// Changes a carrier service; a field that is not sent stays as it is, a rate card that is sent replaces the old one and the
    /// carrier never changes. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The service.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The service as it is now.</returns>
    [HttpPut("{id:guid}", Name = "wms.carrier-services.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CarrierServiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCarrierServiceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.UpdateCarrierServiceAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var service = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.carrier_service_updated", "Carrier service updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(service, message));
    }

    /// <summary>Deletes a carrier service (soft delete). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The service.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 without content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.carrier-services.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCarrierServiceCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
