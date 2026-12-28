// <copyright file="AssociationCatalogsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Catalogs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The configuration records of the module: years, types, fee plans, resources, donors and the rest.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/catalogs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationCatalogsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the entries of a catalog (grid protocol).</summary>
    /// <param name="catalog">The catalog name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of entries.</returns>
    [HttpGet("{catalog}", Name = "associations.catalogs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IReadOnlyDictionary<string, object>>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(string catalog, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCatalogQuery(catalog, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.catalog_loaded", "Entries retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates an entry of a catalog.</summary>
    /// <param name="catalog">The catalog name.</param>
    /// <param name="payload">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the entry.</returns>
    [HttpPost("{catalog}", Name = "associations.catalogs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, object>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(string catalog, [FromBody] JsonElement payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateCatalogEntryCommand(catalog, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.catalog_entry_created", "Entry created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Shows an entry of a catalog.</summary>
    /// <param name="catalog">The catalog name.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    [HttpGet("{catalog}/{id:guid}", Name = "associations.catalogs.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, object>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(string catalog, Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCatalogEntryQuery(catalog, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.catalog_entry_loaded", "Entry retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Updates the fields sent; generic entries are read-only.</summary>
    /// <param name="catalog">The catalog name.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="payload">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    [HttpPut("{catalog}/{id:guid}", Name = "associations.catalogs.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, object>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(string catalog, Guid id, [FromBody] JsonElement payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateCatalogEntryCommand(catalog, id, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.catalog_entry_updated", "Entry updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an entry of a catalog; generic entries are read-only.</summary>
    /// <param name="catalog">The catalog name.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 when deleted.</returns>
    [HttpDelete("{catalog}/{id:guid}", Name = "associations.catalogs.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(string catalog, Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCatalogEntryCommand(catalog, id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
