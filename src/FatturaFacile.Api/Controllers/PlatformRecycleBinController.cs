// <copyright file="PlatformRecycleBinController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Platform.RecycleBin;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The soft-deleted records of an allowlisted set of types, restored or destroyed by owners and administrators. Every
/// restore and destruction is written to the audit ledger.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/platform/recycle-bin")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess("platform")]
public sealed class PlatformRecycleBinController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the types with their counts.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("types", Name = "api.v1.platform.recycle-bin.types")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecycleBinTypeDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Types(CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new ListRecycleBinTypesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("platform.recycle_bin", "Recycle bin loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    /// <summary>Lists the deleted records of one type.</summary>
    /// <param name="type">The type.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("", Name = "api.v1.platform.recycle-bin.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecycleBinRecordDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? type, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new ListRecycleBinQuery(type, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("platform.recycle_bin", "Recycle bin loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(data, message));
    }

    /// <summary>Restores a deleted record.</summary>
    /// <param name="type">The type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{type}/{id:guid}/restore", Name = "api.v1.platform.recycle-bin.restore")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecycleBinRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Restore(string type, Guid id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new RestoreRecycleBinRecordCommand(type, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("platform.recycle_bin_restored", "Record restored.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    /// <summary>Destroys a deleted record for good.</summary>
    /// <param name="type">The type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("{type}/{id:guid}", Name = "api.v1.platform.recycle-bin.destroy")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(string type, Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new PurgeRecycleBinRecordCommand(type, id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
