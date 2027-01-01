// <copyright file="SupplierCatalogOriginStatusesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SupplierCatalogs;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The declared origins, module "supplier_catalog".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SupplierCatalogHttp.Route + "/origin-statuses")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierCatalogOriginStatusesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The origins.</summary>
    /// <param name="supplierId">The supplier id.</param>
    /// <param name="itemId">The item id.</param>
    /// <param name="preferentialStatus">The preferential status.</param>
    /// <param name="originCountry">The origin country.</param>
    /// <param name="page">The page number.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("", Name = "supplier-catalog.origin-statuses.index")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "supplier_id")] Guid? supplierId,
        [FromQuery(Name = "item_id")] Guid? itemId,
        [FromQuery(Name = "preferential_status")] string? preferentialStatus,
        [FromQuery(Name = "origin_country")] string? originCountry,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListOriginStatusesQuery(supplierId, itemId, preferentialStatus, originCountry, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>One origin.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("{id:guid}", Name = "supplier-catalog.origin-statuses.show")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOriginStatusQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Declares an origin.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("", Name = "supplier-catalog.origin-statuses.store")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] OriginStatusInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveOriginStatusCommand(Id: null, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.origin_status_saved", "Origin saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes an origin.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPut("{id:guid}", Name = "supplier-catalog.origin-statuses.update")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] OriginStatusInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveOriginStatusCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.origin_status_saved", "Origin saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an origin.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpDelete("{id:guid}", Name = "supplier-catalog.origin-statuses.destroy")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteOriginStatusCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.origin_status_deleted", "Origin deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
