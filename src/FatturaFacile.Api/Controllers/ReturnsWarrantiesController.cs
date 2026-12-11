// <copyright file="ReturnsWarrantiesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Returns;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Returns.Warranties;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The warranty registry, module "returns" (Laravel "WarrantyController"): the units and batches sold with a warranty, their
/// validity and the expiring ones. Send an "Idempotency-Key" header on the changes to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ReturnsModule.Route + "/warranties")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnsWarrantiesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the warranties as a grid page, by end date.</summary>
    /// <param name="filters">The optional filters: status, product, customer, search, expiring and expired.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of warranties, or the distinct values of a column.</returns>
    [HttpGet("", Name = "returns.warranties.index")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WarrantyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] WarrantyFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Registers the warranty of a unit (serial number) or a batch (lot number) sold to a customer.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty.</returns>
    [HttpPost("", Name = "returns.warranties.store")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarrantyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateWarrantyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReturnsPayload.NewWarrantyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var warranty = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.warranty_saved", "The warranty was saved.", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("returns.warranties.show", new { id = warranty.Id, version = "1" }, ApiResponse.Success(warranty, message));
    }

    /// <summary>Gets a warranty with its validity today.</summary>
    /// <param name="id">The warranty identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty.</returns>
    [HttpGet("{id:guid}", Name = "returns.warranties.show")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<WarrantyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var warranty = await mediator.Send(new GetWarrantyQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(warranty, message));
    }

    /// <summary>Changes the period and the coverage of an active warranty.</summary>
    /// <param name="id">The warranty identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty.</returns>
    [HttpPut("{id:guid}", Name = "returns.warranties.update")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarrantyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateWarrantyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReturnsPayload.WarrantyAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var warranty = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.warranty_saved", "The warranty was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(warranty, message));
    }

    /// <summary>Checks whether the warranty covers a claim on a date (default today).</summary>
    /// <param name="id">The warranty identifier.</param>
    /// <param name="on">The date of the claim, "yyyy-MM-dd".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validity.</returns>
    [HttpGet("{id:guid}/validity", Name = "returns.warranties.validity")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<WarrantyValidityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Validity(Guid id, [FromQuery(Name = "on")] string? on, CancellationToken cancellationToken)
    {
        var validity = await mediator.Send(new CheckWarrantyValidityQuery(id, on), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(validity, message));
    }

    /// <summary>Voids a warranty: a void warranty covers nothing and cannot change.</summary>
    /// <param name="id">The warranty identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty.</returns>
    [HttpPost("{id:guid}/void", Name = "returns.warranties.void")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarrantyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Void(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<VoidWarrantyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReturnsPayload.VoidAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var warranty = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.warranty_voided", "The warranty was voided.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(warranty, message));
    }

    private async Task<IActionResult> ListAsync(WarrantyFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListWarrantiesQuery(GridRequestReader.Read(Request.Query), filters.Status, filters.ProductId, filters.ContactId, filters.Search, filters.Expiring, filters.Expired);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("returns.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
