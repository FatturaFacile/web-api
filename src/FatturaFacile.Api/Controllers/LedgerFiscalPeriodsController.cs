// <copyright file="LedgerFiscalPeriodsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalPeriods;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The fiscal periods of the tenant (Laravel "FiscalPeriodController" and "PeriodCloseController", module "ledger"): the period list,
/// closing and reopening, and the close checklist with the tasks of the users.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/fiscal-periods")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerFiscalPeriodsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the fiscal periods by number, optionally those of one fiscal year ("fiscal_year_id"). The list is not paged.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fiscal periods.</returns>
    [HttpGet(Name = "general-ledger.fiscal-periods.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FiscalPeriodDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery(Name = "fiscal_year_id")] string? fiscalYearId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListFiscalPeriodsQuery(fiscalYearId), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Creates an open fiscal period in a fiscal year of the tenant. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The period fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created fiscal period.</returns>
    [HttpPost(Name = "general-ledger.fiscal-periods.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalPeriodDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateFiscalPeriodCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FiscalPeriodPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var period = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_period_created", "Fiscal Period created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(period, message));
    }

    /// <summary>
    /// Shows a fiscal period.
    /// </summary>
    /// <param name="id">The fiscal period identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fiscal period.</returns>
    [HttpGet("{id:guid}", Name = "general-ledger.fiscal-periods.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<FiscalPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetFiscalPeriodQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Closes the fiscal period so that no further journal can be posted to it and locks every subledger. Refused with 409 while the
    /// close checklist has blocking items; a period that is closed already is returned as it is.
    /// </summary>
    /// <param name="id">The fiscal period identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed fiscal period.</returns>
    [HttpPost("{id:guid}/close", Name = "general-ledger.fiscal-periods.close")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var period = await mediator.Send(new CloseFiscalPeriodCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_period_closed", "Fiscal Period closed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(period, message));
    }

    /// <summary>
    /// Reopens a closed fiscal period and unlocks its subledgers (needs "finance.period.reopen"). The "reason" of the body is
    /// mandatory and audited. Refused with 409 when its fiscal year is closed or the next year has postings.
    /// </summary>
    /// <param name="id">The fiscal period identifier.</param>
    /// <param name="body">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reopened fiscal period.</returns>
    [HttpPost("{id:guid}/reopen", Name = "general-ledger.fiscal-periods.reopen")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccountingPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reopen(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        CancellationToken cancellationToken)
    {
        var reason = new JsonFieldReader().ReadString(JsonBody.OrEmpty(body), "reason").Value;
        var period = await mediator.Send(new ReopenPeriodCommand(id) { Reason = reason }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_period_reopened", "Fiscal Period reopened successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(period, message));
    }

    /// <summary>
    /// Shows the close checklist of a fiscal period: the automatic checks read from the journals and the tasks of the users;
    /// "can_close" tells whether the close endpoint will accept the period.
    /// </summary>
    /// <param name="id">The fiscal period identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checklist.</returns>
    [HttpGet("{id:guid}/close-checklist", Name = "general-ledger.fiscal-periods.close-checklist")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<PeriodCloseChecklistDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CloseChecklist(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetPeriodCloseChecklistQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Adds a task to the close checklist of an open period (a blocking task, the default, must be done or waived before the period
    /// can be closed). Refused with 409 when the period is closed. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The fiscal period identifier.</param>
    /// <param name="body">The task fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created task.</returns>
    [HttpPost("{id:guid}/close-tasks", Name = "general-ledger.fiscal-periods.close-tasks.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PeriodCloseTaskDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreTask(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddPeriodCloseTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PeriodCloseTaskPayload.Parse(body).ToAddAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var task = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.period_close_task_added", "Close task added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(task, message));
    }

    /// <summary>
    /// Marks a close task done, waived (a note with the reason is required) or open again; who did it and when are recorded.
    /// Refused with 409 when the period is closed.
    /// </summary>
    /// <param name="id">The fiscal period identifier.</param>
    /// <param name="taskId">The task identifier.</param>
    /// <param name="body">The status and the note.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated task.</returns>
    [HttpPost("{id:guid}/close-tasks/{taskId:guid}/status", Name = "general-ledger.fiscal-periods.close-tasks.status")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PeriodCloseTaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateTaskStatus(Guid id, Guid taskId, [FromBody] JsonElement body, [FromServices] IValidator<UpdatePeriodCloseTaskStatusCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PeriodCloseTaskPayload.Parse(body).ToStatusAsync(id, taskId, validator, cancellationToken).ConfigureAwait(false);
        var task = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.period_close_task_updated", "Close task updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }
}
