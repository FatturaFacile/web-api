// <copyright file="AnalyticalEntriesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AnalyticalAccounting;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AnalyticalAccounting.Entries;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The management (analytical) ledger of the analytical accounting (Mod 018): drill-down list, manual adjustments with allocation vectors and reversal, module "analytical_accounting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/analytical/entries")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticalEntriesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AnalyticalCentersController.Module;

    /// <summary>
    /// Lists the entries, the most recent first, with their lines; filters "entry_type", "period_key", "source_type", "source_id",
    /// "apportionment_run_id", "gl_journal_entry_id", "invoice_id", "cost_center_id", "profit_center_id", "project_id" and "product_line_id".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of entries.</returns>
    [HttpGet(Name = "analytical.entries.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEntriesQuery(GridRequestReader.Read(Request.Query), AnalyticalEntryPayload.Filter(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("analyticalApi.message.entries", "Analytical entries", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Gets one entry with its lines.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry with its lines.</returns>
    [HttpGet("{id:guid}", Name = "analytical.entries.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EntryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEntryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.entry", "Analytical entry", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Posts a manual adjustment to the analytical ledger; the general ledger is never written. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new entry with its lines.</returns>
    [HttpPost(Name = "analytical.entries.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<PostEntryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AnalyticalEntryPayload.EntryAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.entry_saved", "Analytical entry posted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reverses an entry with a compensating entry; the optional body field "reason" becomes its description. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversal entry with its lines.</returns>
    [HttpPost("{id:guid}/reverse", Name = "analytical.entries.reverse")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reverse(Guid id, [FromServices] IValidator<ReverseEntryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AnalyticalEntryPayload.ReverseAsync(id, Request, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.entry_reversed", "Analytical entry reversed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
