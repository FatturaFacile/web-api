// <copyright file="InventoryCarriersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The shipping carriers of the active tenant (Laravel "ShippingController" and "CarrierIntegrationController", module "inventory"):
/// the carrier drivers, the carriers with their protected connection settings, the connection test and the rate quotes.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryCarriersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the carrier drivers with the credential keys they read (never values), the label formats they print and whether they can
    /// quote rates or cancel a shipment with the carrier.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The drivers.</returns>
    [HttpGet("carrier-drivers", Name = "inventory.carrier-drivers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CarrierDriverDefinition>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Drivers(CancellationToken cancellationToken)
    {
        var drivers = await mediator.Send(new ListCarrierDriversQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.carriers.drivers_listed", "Carrier drivers retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(drivers, message));
    }

    /// <summary>
    /// Lists the carriers of the tenant and the carriers every tenant shares, by code. The secrets are never returned.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The carriers.</returns>
    [HttpGet("carriers", Name = "inventory.carriers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ShippingCarrierDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var carriers = await mediator.Send(new ListShippingCarriersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.carriers.listed", "Carriers retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(carriers, message));
    }

    /// <summary>
    /// Creates a carrier. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The code, the name, the driver, the contract number, the tracking URL template and the credentials.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new carrier.</returns>
    [HttpPost("carriers", Name = "inventory.carriers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShippingCarrierDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateShippingCarrierCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CarrierPayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var carrier = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.carriers.created", "Carrier created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(carrier, message));
    }

    /// <summary>
    /// Changes the connection settings of a carrier; the driver and the code never change, and a credential left out or sent empty
    /// keeps its stored value. A carrier shared by every tenant cannot be edited. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The carrier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated carrier.</returns>
    [HttpPut("carriers/{id:guid}", Name = "inventory.carriers.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ShippingCarrierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateShippingCarrierCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CarrierPayload.Update(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var carrier = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.carriers.updated", "Carrier updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(carrier, message));
    }

    /// <summary>
    /// Prices a parcel with a carrier that has a rating API (DHL Express, UPS, FedEx); the other drivers are refused with a 422.
    /// </summary>
    /// <param name="id">The carrier.</param>
    /// <param name="body">The recipient, the number of packages and the weight.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The services the carrier offers.</returns>
    [HttpPost("carriers/{id:guid}/rates", Name = "inventory.carriers.rates")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CarrierRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Rates(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<QuoteCarrierRatesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CarrierPayload.Rates(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var rates = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.carriers.rates_quoted", "Carrier rates retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rates, message));
    }

    /// <summary>
    /// Logs in with the stored credentials of a carrier. A carrier that refuses them or cannot be reached answers 502.
    /// </summary>
    /// <param name="id">The carrier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The driver of the carrier.</returns>
    [HttpPost("carriers/{id:guid}/test-connection", Name = "inventory.carriers.test-connection")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CarrierConnectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> TestConnection(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestCarrierConnectionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.carriers.connection_ok", "Carrier connection verified successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
