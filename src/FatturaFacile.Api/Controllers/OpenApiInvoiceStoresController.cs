// <copyright file="OpenApiInvoiceStoresController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.OpenApiInvoice;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The Italian stores and the French Annuaire registration of a company configuration.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OaiRoutes.Root + "/configurations/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OpenApiInvoiceStoresController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Replaces the cash registers of a store.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="storeId">The store.</param>
    /// <param name="body">The cash registers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the updated configuration.</returns>
    [HttpPatch("stores/{storeId}", Name = "openapi-invoice.configurations.stores.update")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateStore(Guid id, string storeId, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var configuration = await mediator.Send(new UpdateOaiStoreCommand(id, storeId, OaiRoutes.Body(body)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(configuration, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Renames a cash register.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="storeId">The store.</param>
    /// <param name="cashRegisterId">The cash register.</param>
    /// <param name="body">The label.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the renamed configuration.</returns>
    [HttpPatch("stores/{storeId}/cash-registers/{cashRegisterId}", Name = "openapi-invoice.configurations.cash-registers.update")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateCashRegister(Guid id, string storeId, string cashRegisterId, [FromBody] OaiCashRegisterBody body, CancellationToken cancellationToken)
    {
        var command = new UpdateOaiCashRegisterCommand(id, storeId, cashRegisterId, body?.Label);
        var configuration = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(configuration, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Reads the Annuaire registration of a French company.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The registration.</returns>
    [HttpGet("annuaire", Name = "openapi-invoice.configurations.annuaire.show")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<JsonElement>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Annuaire(Guid id, CancellationToken cancellationToken)
    {
        var annuaire = await mediator.Send(new ReadOaiAnnuaireCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.loaded", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(annuaire, message));
    }

    /// <summary>Registers a French company at the directory.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="body">The registration with the mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The registration.</returns>
    [HttpPatch("annuaire", Name = "openapi-invoice.configurations.annuaire.update")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JsonElement>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateAnnuaire(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var annuaire = await mediator.Send(new UpdateOaiAnnuaireCommand(id, OaiRoutes.Body(body)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(annuaire, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Removes a French company from the directory.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success.</returns>
    [HttpDelete("annuaire", Name = "openapi-invoice.configurations.annuaire.destroy")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteAnnuaire(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteOaiAnnuaireCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.annuaire_deleted", "Removed from the Annuaire.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    private Task<string> SavedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("openapi_invoice.messages.saved", "Saved.", cancellationToken);
}
