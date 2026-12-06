// <copyright file="CustomsTaricCodesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Catalog;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Catalog.Common;
using FatturaFacile.Application.Catalog.CustomsTaric;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Catalog;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Customs tariff codes, reference data shared by every tenant (Laravel "CustomsTaricCodeController": any
/// authenticated user, no module guard).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/catalog/customs-taric-codes")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class CustomsTaricCodesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 15;
    private const string Resource = "customs_taric_code";

    /// <summary>
    /// Lists the codes by code ("search", "level", "is_active", "valid_on", grid protocol, "per_page" default 15).
    /// </summary>
    /// <param name="search">The text to search in the code and the descriptions.</param>
    /// <param name="level">The level filter.</param>
    /// <param name="isActive">The active flag filter ("1", "true", "on" or "yes" mean true).</param>
    /// <param name="validOn">The date the code must be valid on ("Y-m-d").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "catalog.customs-taric-codes.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsTaricCodeDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery] string? search,
        [FromQuery] string? level,
        [FromQuery(Name = "is_active")] string? isActive,
        [FromQuery(Name = "valid_on")] string? validOn,
        CancellationToken cancellationToken)
    {
        var query = new ListCustomsTaricCodesQuery(
            GridRequestReader.Read(Request.Query, DefaultPerPage),
            search,
            level,
            QueryFlags.Parse(isActive),
            DateOnly.TryParseExact(validOn, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Gets a code.
    /// </summary>
    /// <param name="id">The code identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The code.</returns>
    [HttpGet("{id:guid}", Name = "catalog.customs-taric-codes.show")]
    [ProducesResponseType<ApiResponse<CustomsTaricCodeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var code = await mediator.Send(new GetCatalogItemQuery<CustomsTaricCode, CustomsTaricCodeDto>(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(code, message));
    }

    /// <summary>
    /// Creates a code. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The code fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created code.</returns>
    [HttpPost(Name = "catalog.customs-taric-codes.store")]
    [ProducesResponseType<ApiResponse<CustomsTaricCodeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveCustomsTaricCodeCommand> validator, CancellationToken cancellationToken)
    {
        var payload = CustomsTaricCodePayload.Parse(body);
        var code = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("catalog.customs-taric-codes.show", new { id = code.Id, version = "1" }, ApiResponse.Success(code, message));
    }

    /// <summary>
    /// Updates the supplied fields of a code.
    /// </summary>
    /// <param name="id">The code identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated code.</returns>
    [HttpPut("{id:guid}", Name = "catalog.customs-taric-codes.update")]
    [HttpPatch("{id:guid}")]
    [ProducesResponseType<ApiResponse<CustomsTaricCodeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveCustomsTaricCodeCommand> validator, CancellationToken cancellationToken)
    {
        var payload = CustomsTaricCodePayload.Parse(body);
        var code = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(code, message));
    }

    /// <summary>
    /// Deletes a code.
    /// </summary>
    /// <param name="id">The code identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "catalog.customs-taric-codes.destroy")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCatalogItemCommand<CustomsTaricCode>(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
