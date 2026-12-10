// <copyright file="MobileSyncController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Mobile;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Sync;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The incremental (delta) sync that feeds the offline cache of the app.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mobile/sync")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MobileSyncController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the entities the signed-in user may sync offline and the size of a page.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The "entities" and the "page_size".</returns>
    [HttpGet("", Name = "mobile.sync.entities")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<MobileSyncListing>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Entities(CancellationToken cancellationToken)
    {
        var listing = await mediator.Send(new ListSyncEntitiesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(listing, message));
    }

    /// <summary>
    /// Reads the records of an entity changed since "updated_since", a cursor-paged page ("cursor", "limit" up to 500) at a time. A
    /// completed pass refreshes the server-side manifest of the device. The deleted records come as identifiers in "deleted".
    /// </summary>
    /// <param name="entity">The entity, as the list of entities names it.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of records.</returns>
    [HttpGet("{entity}", Name = "mobile.sync.delta")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<MobileSyncDelta>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Delta(string entity, [FromServices] IValidator<GetSyncDeltaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MobileReadPayload.SyncDeltaAsync(entity, Request.Query, validator, cancellationToken).ConfigureAwait(false);
        var delta = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.delta_sync", "Delta sync", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(delta, message));
    }
}
