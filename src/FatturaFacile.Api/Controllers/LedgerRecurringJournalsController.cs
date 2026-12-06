// <copyright file="LedgerRecurringJournalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The recurring journals of the general ledger (Laravel "RecurringJournalController", module "ledger"): templates that post a
/// journal every month, quarter or year. Reads need the read level of the module, every change the write level. Send an
/// "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/recurring-journals")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerRecurringJournalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 1000;

    /// <summary>
    /// Lists the templates by next run date ("status", grid protocol, "per_page" default and maximum 1000).
    /// </summary>
    /// <param name="status">The status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "general-ledger.recurring-journals.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecurringJournalDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRecurringJournalsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), status), cancellationToken).ConfigureAwait(false);
        return result.IsValues ? Ok(ApiResponse.Values(result.Values!)) : Ok(ApiResponse.Paged(result.Page!));
    }

    /// <summary>
    /// Saves a recurring journal template.
    /// </summary>
    /// <param name="body">The template.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template that was created.</returns>
    [HttpPost(Name = "general-ledger.recurring-journals.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecurringJournalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRecurringJournalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RecurringJournalPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var template = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.recurring_journal_saved", "Recurring journal saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(template, message));
    }

    /// <summary>
    /// Shows a template with its runs.
    /// </summary>
    /// <param name="id">The template identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    [HttpGet("{id:guid}", Name = "general-ledger.recurring-journals.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<RecurringJournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var template = await mediator.Send(new GetRecurringJournalQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template));
    }

    /// <summary>
    /// Changes the status of a template (active, paused or ended).
    /// </summary>
    /// <param name="id">The template identifier.</param>
    /// <param name="body">The body with the "status".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    [HttpPost("{id:guid}/status", Name = "general-ledger.recurring-journals.status")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecurringJournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Status(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ChangeRecurringJournalStatusCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RecurringJournalPayload.ToStatusAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var template = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.recurring_journal_status_changed", "Recurring journal status changed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, message));
    }

    /// <summary>
    /// Posts the next run of a template ("as_of" default today in the tenant time zone).
    /// </summary>
    /// <param name="id">The template identifier.</param>
    /// <param name="body">The optional body with the "as_of" date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal of the run (posted or waiting for approval).</returns>
    [HttpPost("{id:guid}/run", Name = "general-ledger.recurring-journals.run")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Run(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var command = new RunRecurringJournalCommand(id) { AsOf = LedgerAsOfPayload.Read(JsonBody.OrEmpty(body)) };
        var journal = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.recurring_journal_run_posted", "Recurring journal run posted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(journal, message));
    }
}
