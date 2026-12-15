// <copyright file="CurrencyRatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Currencies.Rates;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The exchange rates of the company, module "currencies" (Laravel "CurrencyRateController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/currencies/rates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CurrencyRatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = "currencies";

    /// <summary>Gives the rate that applies on a day.</summary>
    /// <param name="from">The source currency.</param>
    /// <param name="to">The target currency.</param>
    /// <param name="date">The day, Y-m-d.</param>
    /// <param name="rateType">The kind.</param>
    /// <param name="contractReference">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    [HttpGet("resolve", Name = "currencies.rates.resolve")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ResolvedRateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve(
        [FromQuery(Name = "base")] string? from,
        [FromQuery(Name = "quote")] string? to,
        [FromQuery(Name = "date")] string? date,
        [FromQuery(Name = "rate_type")] string? rateType,
        [FromQuery(Name = "contract_reference")] string? contractReference,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ResolveRateQuery(from, to, date, rateType, contractReference), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.rate_resolved", "Exchange rate", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Exports every version of the rates of a period as CSV or XLSX.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="format">"csv" or "xlsx".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export", Name = "currencies.rates.export")]
    [ModuleAccess(Module)]
    [Produces("text/csv", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export([FromQuery(Name = "from")] string? from, [FromQuery(Name = "to")] string? to, [FromQuery(Name = "format")] string? format, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportRatesQuery(from, to, format), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Lists the rates in force.</summary>
    /// <param name="from">The source currency.</param>
    /// <param name="to">The target currency.</param>
    /// <param name="rateType">The kind.</param>
    /// <param name="first">The first day.</param>
    /// <param name="last">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of rates.</returns>
    [HttpGet(Name = "currencies.rates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExchangeRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "base")] string? from,
        [FromQuery(Name = "quote")] string? to,
        [FromQuery(Name = "rate_type")] string? rateType,
        [FromQuery(Name = "from")] string? first,
        [FromQuery(Name = "to")] string? last,
        CancellationToken cancellationToken)
    {
        var query = new ListRatesQuery(GridRequestReader.Read(Request.Query)) { Base = from, Quote = to, RateType = rateType, From = first, To = last };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.rates_retrieved", "Exchange rates", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Records a manual rate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The rate.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the rate.</returns>
    [HttpPost(Name = "currencies.rates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExchangeRateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateManualRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasurySmartPayload.RateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.rate_stored", "Exchange rate stored", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
