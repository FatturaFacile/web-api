// <copyright file="TaxEngineVatRatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TaxEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TaxEngine;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The time-versioned VAT codes of the international tax engine (module "tax_engine").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax-engine/vat-rates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TaxEngineVatRatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = TaxEngineDeterminationController.Module;

    /// <summary>Lists the VAT codes with their rate history.</summary>
    /// <param name="country">The jurisdiction; "EU-27" for every Member State.</param>
    /// <param name="category">The category.</param>
    /// <param name="onDate">Keeps the codes with a rate on this day.</param>
    /// <param name="search">A text of the code or name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The codes.</returns>
    [HttpGet(Name = "tax-engine.vat-rates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaxVatRateCodeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery] string? country,
        [FromQuery] string? category,
        [FromQuery(Name = "on_date")] string? onDate,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTaxVatRatesQuery(country, category, onDate, search), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a validity interval; a shared code is copied into the company first. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The VAT code.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The code with its intervals.</returns>
    [HttpPost("{id:guid}/intervals", Name = "tax-engine.vat-rates.intervals.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxVatCodeIntervalsDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreInterval(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveTaxVatRateIntervalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxEnginePayload.IntervalAsync(body, id, intervalId: null, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.interval_saved", "The rate interval was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a validity interval of a VAT code.</summary>
    /// <param name="id">The VAT code.</param>
    /// <param name="intervalId">The interval.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The code with its intervals.</returns>
    [HttpPut("{id:guid}/intervals/{intervalId:guid}", Name = "tax-engine.vat-rates.intervals.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxVatCodeIntervalsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateInterval(Guid id, Guid intervalId, [FromBody] JsonElement body, [FromServices] IValidator<SaveTaxVatRateIntervalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxEnginePayload.IntervalAsync(body, id, intervalId, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.interval_saved", "The rate interval was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a validity interval of a VAT code of the company.</summary>
    /// <param name="intervalId">The interval.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("intervals/{intervalId:guid}", Name = "tax-engine.vat-rates.intervals.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyInterval(Guid intervalId, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteTaxVatRateIntervalCommand(intervalId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.interval_deleted", "The rate interval was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }
}
