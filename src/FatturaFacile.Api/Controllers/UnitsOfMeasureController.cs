// <copyright file="UnitsOfMeasureController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Catalog;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Catalog.Common;
using FatturaFacile.Application.Catalog.Units;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Units of measure: the shared ones plus those of the active tenant (Laravel "UnitOfMeasureController", module
/// "invoicing"). Shared units are read-only for tenant users.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/catalog/units")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class UnitsOfMeasureController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the units.
    /// </summary>
    public const string Module = "invoicing";

    private const string Resource = "unit_of_measure";

    /// <summary>
    /// Lists the units by code.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The units.</returns>
    [HttpGet(Name = "catalog.units.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UnitOfMeasureDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var units = await mediator.Send(new ListCatalogItemsQuery<UnitOfMeasure, UnitOfMeasureDto>(u => u.Code), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(units, message));
    }

    /// <summary>
    /// Gets a unit.
    /// </summary>
    /// <param name="id">The unit identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The unit.</returns>
    [HttpGet("{id:guid}", Name = "catalog.units.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<UnitOfMeasureDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var unit = await mediator.Send(new GetCatalogItemQuery<UnitOfMeasure, UnitOfMeasureDto>(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(unit, message));
    }

    /// <summary>
    /// Creates a unit. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The unit fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created unit.</returns>
    [HttpPost(Name = "catalog.units.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UnitOfMeasureDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveUnitOfMeasureCommand> validator, CancellationToken cancellationToken)
    {
        var payload = UnitOfMeasurePayload.Parse(body);
        var unit = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("catalog.units.show", new { id = unit.Id, version = "1" }, ApiResponse.Success(unit, message));
    }

    /// <summary>
    /// Updates the supplied fields of a unit.
    /// </summary>
    /// <param name="id">The unit identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated unit.</returns>
    [HttpPut("{id:guid}", Name = "catalog.units.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UnitOfMeasureDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveUnitOfMeasureCommand> validator, CancellationToken cancellationToken)
    {
        var payload = UnitOfMeasurePayload.Parse(body);
        var unit = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(unit, message));
    }

    /// <summary>
    /// Deletes a unit.
    /// </summary>
    /// <param name="id">The unit identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "catalog.units.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCatalogItemCommand<UnitOfMeasure>(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
