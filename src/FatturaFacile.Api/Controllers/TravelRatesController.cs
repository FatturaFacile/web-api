// <copyright file="TravelRatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Travel;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Travel;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The per-diem and mileage rate tables of the company, per jurisdiction (IT, CH), country and year.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/travel/rates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TravelRatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "travel";
    private const int TablePerPage = 200;

    /// <summary>Lists the per-diem rate table, latest year first (jurisdiction, year and scope narrow the list).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("per-diem", Name = "travel.rates.per-diem.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TravelPerDiemRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> PerDiemIndex(CancellationToken cancellationToken)
    {
        var query = new ListPerDiemRatesQuery(
            GridRequestReader.Read(Request.Query, TablePerPage),
            Raw("jurisdiction"),
            Year(),
            Raw("scope"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("travel.message.per_diem_rates", "Per-diem rates", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a per-diem rate.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("per-diem", Name = "travel.rates.per-diem.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelPerDiemRateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PerDiemStore([FromBody] JsonElement body, [FromServices] IValidator<SavePerDiemRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.PerDiemRateAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.per_diem_rate_saved", "Per-diem rate saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces a per-diem rate.</summary>
    /// <param name="id">The rate.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("per-diem/{id:guid}", Name = "travel.rates.per-diem.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelPerDiemRateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PerDiemUpdate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePerDiemRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.PerDiemRateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.per_diem_rate_saved", "Per-diem rate saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a per-diem rate.</summary>
    /// <param name="id">The rate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("per-diem/{id:guid}", Name = "travel.rates.per-diem.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PerDiemDestroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePerDiemRateCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the mileage rate table, latest year first (jurisdiction, year and vehicle_type narrow the list).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("mileage", Name = "travel.rates.mileage.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TravelMileageRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> MileageIndex(CancellationToken cancellationToken)
    {
        var query = new ListMileageRatesQuery(
            GridRequestReader.Read(Request.Query, TablePerPage),
            Raw("jurisdiction"),
            Year(),
            Raw("vehicle_type"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("travel.message.mileage_rates", "Mileage rates", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a mileage rate.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("mileage", Name = "travel.rates.mileage.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelMileageRateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MileageStore([FromBody] JsonElement body, [FromServices] IValidator<SaveMileageRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.MileageRateAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.mileage_rate_saved", "Mileage rate saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces a mileage rate.</summary>
    /// <param name="id">The rate.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("mileage/{id:guid}", Name = "travel.rates.mileage.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelMileageRateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MileageUpdate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveMileageRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.MileageRateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.mileage_rate_saved", "Mileage rate saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a mileage rate.</summary>
    /// <param name="id">The rate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("mileage/{id:guid}", Name = "travel.rates.mileage.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MileageDestroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteMileageRateCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Adds the reference rates of a jurisdiction and year that the company does not have yet.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("defaults", Name = "travel.rates.defaults")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TravelSeedResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Defaults([FromBody] JsonElement body, [FromServices] IValidator<SeedTravelRatesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TravelPayload.SeedAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("travel.message.rates_seeded", "Reference rates added", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string Raw(string key) => Request.Query[key].ToString();

    private int? Year() =>
        int.TryParse(Raw("year"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var year) ? year : null;
}
