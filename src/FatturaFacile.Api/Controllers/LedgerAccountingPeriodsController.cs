// <copyright file="LedgerAccountingPeriodsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Periods;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The accounting period calendar, the posting locks and the close checklist. Posting into a period that is not open answers 409 with
/// the code "period.locked".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/accounting-periods")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerAccountingPeriodsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the accounting periods by date.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year filter.</param>
    /// <param name="ledgerType">The ledger filter.</param>
    /// <param name="status">The status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The periods.</returns>
    [HttpGet(Name = "general-ledger.accounting-periods.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccountingPeriodDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "fiscal_year_id")] Guid? fiscalYearId,
        [FromQuery(Name = "ledger_type")] string? ledgerType,
        [FromQuery] string? status,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(
            new GetPeriodsQuery { FiscalYearId = fiscalYearId, LedgerType = ledgerType, Status = status },
            cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Lists the fiscal calendar templates and the calendars of the tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calendars.</returns>
    [HttpGet("calendars", Name = "general-ledger.accounting-periods.calendars.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FiscalCalendarDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Calendars(CancellationToken cancellationToken)
    {
        var calendars = await mediator.Send(new GetFiscalCalendarsQuery(), cancellationToken).ConfigureAwait(false);
        var localized = new List<FiscalCalendarDto>(calendars.Count);
        foreach (var calendar in calendars)
        {
            var name = calendar.IsTemplate
                ? await messages.TranslateAsync("period.calendar.template." + calendar.Code, calendar.Name, cancellationToken).ConfigureAwait(false)
                : calendar.Name;
            localized.Add(calendar with { Name = name });
        }

        return Ok(ApiResponse.Success<IReadOnlyList<FiscalCalendarDto>>(localized));
    }

    /// <summary>
    /// Creates a fiscal calendar (needs "finance.year.close").
    /// </summary>
    /// <param name="command">The calendar.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created calendar.</returns>
    [HttpPost("calendars", Name = "general-ledger.accounting-periods.calendars.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalCalendarDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreCalendar([FromBody] CreateFiscalCalendarCommand command, CancellationToken cancellationToken)
    {
        var calendar = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_calendar_created", "Fiscal calendar created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(calendar, message));
    }

    /// <summary>
    /// Soft closes an open period (needs "finance.period.lock"): only the holders of that permission post to it afterwards.
    /// </summary>
    /// <param name="id">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The soft closed period.</returns>
    [HttpPost("{id:guid}/soft-close", Name = "general-ledger.accounting-periods.soft-close")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccountingPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SoftClose(Guid id, CancellationToken cancellationToken)
    {
        var period = await mediator.Send(new SoftClosePeriodCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.period_soft_closed", "Period soft closed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(period, message));
    }

    /// <summary>
    /// Closes a soft closed period, or locks one subledger of it ("subledger": "AR", "AP", "INVENTORY", "FIXED_ASSETS", ...).
    /// The period closes only once the controlled subledgers are locked (needs "finance.period.lock").
    /// </summary>
    /// <param name="id">The period.</param>
    /// <param name="body">The optional subledger.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The period after the lock.</returns>
    [HttpPost("{id:guid}/lock", Name = "general-ledger.accounting-periods.lock")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccountingPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lock(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        CancellationToken cancellationToken)
    {
        var subledger = new JsonFieldReader().ReadString(JsonBody.OrEmpty(body), "subledger").Value;
        var period = await mediator.Send(new LockPeriodCommand(id) { Subledger = subledger }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.period_locked", "Period locked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(period, message));
    }

    /// <summary>
    /// Reopens a closed period (needs "finance.period.reopen"). The reason is mandatory and audited. Refused while the next fiscal
    /// year has postings beyond its opening entries.
    /// </summary>
    /// <param name="id">The period.</param>
    /// <param name="body">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open period.</returns>
    [HttpPost("{id:guid}/reopen", Name = "general-ledger.accounting-periods.reopen")]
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
    /// Shows what still stands between a period and its close, with localized labels.
    /// </summary>
    /// <param name="id">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checklist.</returns>
    [HttpGet("{id:guid}/checklist", Name = "general-ledger.accounting-periods.checklist")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<CloseChecklistDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Checklist(Guid id, CancellationToken cancellationToken)
    {
        var checklist = await mediator.Send(new GetCloseChecklistQuery(id), cancellationToken).ConfigureAwait(false);
        var items = new List<CloseChecklistItemDto>(checklist.Items.Count);
        foreach (var item in checklist.Items)
        {
            var label = await messages.TranslateAsync(item.MessageKey, item.Label, cancellationToken).ConfigureAwait(false);
            items.Add(item with { Label = label });
        }

        return Ok(ApiResponse.Success(checklist with { Items = items }));
    }

    /// <summary>
    /// Shows the trial balance of the days of a period.
    /// </summary>
    /// <param name="id">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The trial balance.</returns>
    [HttpGet("{id:guid}/trial-balance", Name = "general-ledger.accounting-periods.trial-balance")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<TrialBalanceReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TrialBalance(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetTrialBalanceQuery(id), cancellationToken).ConfigureAwait(false)));
}
