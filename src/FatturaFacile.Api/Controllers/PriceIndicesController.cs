// <copyright file="PriceIndicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.RecurringContracts;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.RecurringContracts.PriceIndices;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The published price index values (ISTAT FOI, Swiss CPI) that contract indexations read, module "invoicing" (Laravel
/// "PriceIndexRateController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/price-indices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PriceIndicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Resource = "price_index_rate";
    private const int DefaultPerPage = 24;

    /// <summary>Lists the rates as a grid page, newest month first; "index_type" and "period" narrow the list.</summary>
    /// <param name="indexType">The index to keep.</param>
    /// <param name="period">The month to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of rates, or the distinct values of a column.</returns>
    [HttpGet("", Name = "price-indices.index")]
    [ModuleAccess(RecurringContractsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PriceIndexRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "index_type")] string? indexType,
        [FromQuery(Name = "period")] string? period,
        CancellationToken cancellationToken)
    {
        var query = new ListPriceIndexRatesQuery(
            GridRequestReader.Read(Request.Query, DefaultPerPage),
            indexType,
            period);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Stores the value of an index for a month; a value that exists for the index and the month is replaced, so the answer is
    /// always 200. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored rate.</returns>
    [HttpPost("", Name = "price-indices.store")]
    [ModuleAccess(RecurringContractsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PriceIndexRateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<UpsertPriceIndexRateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RecurringContractsPayload.RateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rate = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rate, message));
    }
}
