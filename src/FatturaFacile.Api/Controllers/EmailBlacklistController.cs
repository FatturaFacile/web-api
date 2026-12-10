// <copyright file="EmailBlacklistController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Reports.Blacklist;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The e-mail suppression list of the active company, module "system" (Laravel "EmailBlacklistController"): the company
/// entries and the global bounce and complaint entries, of which only the company entries can be removed.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/email-blacklist")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EmailBlacklistController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module guarding the endpoints.</summary>
    public const string Module = "system";

    private const int DefaultPerPage = 50;

    /// <summary>Lists the suppression list, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of entries, or the distinct values of a column.</returns>
    [HttpGet("", Name = "email-blacklist.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EmailBlacklistEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEmailBlacklistQuery(GridRequestReader.Read(Request.Query, DefaultPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("reports.messages.blacklist_retrieved", "Email blacklist retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Adds an address to the suppression list of the company, or updates its reason and note when it is already there. Send
    /// an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The address, reason and note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    [HttpPost("", Name = "email-blacklist.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EmailBlacklistEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] AddEmailBlacklistCommand body, CancellationToken cancellationToken)
    {
        var entry = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("reports.messages.blacklist_added", "Email added to blacklist", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(entry, message));
    }

    /// <summary>Removes an address of the company from the suppression list; global entries cannot be removed.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("{id:guid}", Name = "email-blacklist.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteEmailBlacklistEntryCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
