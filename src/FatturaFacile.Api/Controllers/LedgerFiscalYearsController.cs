// <copyright file="LedgerFiscalYearsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Closing;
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
/// The fiscal years of the tenant (Laravel "FiscalYearController", "FinancialAnalysisController::carryForward" and
/// "YearEndClosingWorkflowController", module "ledger"): the year list with its periods, the year-end closing (close, reopen,
/// carry forward, AGM approval) and the 4-stage closing workflow per ledger book.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/fiscal-years")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerFiscalYearsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 200;

    /// <summary>
    /// Lists the fiscal years by year code (newest first), each with its periods; the grid protocol applies (the page size is capped at 200).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fiscal years.</returns>
    [HttpGet(Name = "general-ledger.fiscal-years.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FiscalYearDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFiscalYearsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage)), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>
    /// Creates an open fiscal year without periods. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The year fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created fiscal year.</returns>
    [HttpPost(Name = "general-ledger.fiscal-years.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalYearDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateFiscalYearCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FiscalYearPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var year = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_year_created", "Fiscal Year created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(year, message));
    }

    /// <summary>
    /// Shows a fiscal year with its periods.
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fiscal year.</returns>
    [HttpGet("{id:guid}", Name = "general-ledger.fiscal-years.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<FiscalYearDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetFiscalYearQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Closes the fiscal year: every period up to 12 must be closed; the result of the income statement moves to retained earnings,
    /// the year is locked and its balances are carried forward to the next year. Refused with 409 when it cannot be closed.
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing run.</returns>
    [HttpPost("{id:guid}/close", Name = "general-ledger.fiscal-years.close")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FinancialClosingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new CloseFiscalYearCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_year_closed", "Fiscal Year closed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Reopens a closed fiscal year before the general assembly approves it (CO Art. 958 / 698) and reverses its closing entries.
    /// The body carries the "reason" (3 to 500 characters).
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="body">The body with the reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reopened fiscal year.</returns>
    [HttpPost("{id:guid}/reopen", Name = "general-ledger.fiscal-years.reopen")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalYearDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reopen(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ReopenFiscalYearCommand> validator,
        CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new GetFiscalYearQuery(id), cancellationToken).ConfigureAwait(false);
        var command = await FiscalYearActionPayload.Parse(JsonBody.OrEmpty(body)).ToReopenAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var year = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_year_reopened", "Fiscal Year reopened successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(year, message));
    }

    /// <summary>
    /// Records the approval of the closed fiscal year at the general assembly (CO Art. 698 / 958), locking it against reopening. The
    /// optional body carries the "resolution_reference". Refused with 409 until the year is closed.
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved fiscal year.</returns>
    [HttpPost("{id:guid}/approve-agm", Name = "general-ledger.fiscal-years.approve-agm")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalYearDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ApproveAgm(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ApproveFiscalYearAgmCommand> validator,
        CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new GetFiscalYearQuery(id), cancellationToken).ConfigureAwait(false);
        var command = await FiscalYearActionPayload.Parse(JsonBody.OrEmpty(body)).ToApproveAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var year = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_year_agm_approved", "Fiscal Year approved at AGM and permanently locked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(year, message));
    }

    /// <summary>
    /// Posts the balances of a closed year as the opening entry of the next one. Closing a year already does it when the next year
    /// exists or is a calendar year; this call covers the other cases. Repeating it returns the same entry.
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry identifier and number (null when nothing was carried forward).</returns>
    [HttpPost("{id:guid}/carry-forward", Name = "general-ledger.fiscal-years.carry-forward")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CarryForwardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CarryForward(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new CarryForwardFiscalYearCommand(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Shows the status of the 4-stage year-end workflow of a year in a ledger book (query "ledger": 01 statutory, 02 tax, 03 ifrs;
    /// default 01): period lock, net result, closing and opening, each completed, ready or blocked.
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="ledger">The ledger book.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workflow status.</returns>
    [HttpGet("{id:guid}/closing-workflow", Name = "general-ledger.fiscal-years.closing-workflow")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<YearEndWorkflowStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ClosingWorkflow(
        Guid id,
        [FromQuery(Name = "ledger")] string? ledger,
        [FromServices] IValidator<GetClosingWorkflowQuery> validator,
        CancellationToken cancellationToken)
    {
        var query = await ClosingWorkflowPayload.Parse(JsonBody.OrEmpty(body: null), ledger).ToStatusAsync(id, validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Runs a stage (1 to 4) of the year-end workflow in a ledger book ("ledger" in the body or the query string). A stage already
    /// completed is returned as recorded; a stage cannot run before the earlier ones (409).
    /// </summary>
    /// <param name="id">The fiscal year identifier.</param>
    /// <param name="stage">The stage number.</param>
    /// <param name="ledger">The ledger book, when not sent in the body.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the stage was completed before, and the stage.</returns>
    [HttpPost("{id:guid}/closing-workflow/stages/{stage:int}", Name = "general-ledger.fiscal-years.closing-workflow.run")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<YearEndStageRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RunStage(
        Guid id,
        int stage,
        [FromQuery(Name = "ledger")] string? ledger,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RunClosingStageCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ClosingWorkflowPayload.Parse(JsonBody.OrEmpty(body), ledger).ToRunAsync(id, stage, validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(await mediator.Send(command, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Opens a fiscal year and its periods from a fiscal calendar (needs "finance.year.close").
    /// </summary>
    /// <param name="command">The calendar and the year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fiscal year.</returns>
    [HttpPost("open", Name = "general-ledger.fiscal-years.open")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalYearDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Open([FromBody] OpenFiscalYearCommand command, CancellationToken cancellationToken)
    {
        var year = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_year_opened", "Fiscal Year opened successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(year, message));
    }

    /// <summary>
    /// Runs the year-end close: closing entries to retained earnings and opening entries of the next year. Running it again changes
    /// nothing. Refused with 409 while periods, subledgers or the currency revaluation are open (needs "finance.year.close").
    /// </summary>
    /// <param name="id">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing run.</returns>
    [HttpPost("{id:guid}/year-end-close", Name = "general-ledger.fiscal-years.year-end-close")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FinancialClosingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> YearEndClose(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new RunYearEndCloseCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_year_closed", "Fiscal Year closed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Reverses the year-end close. Refused with 409 once the next year has postings beyond its opening entries.
    /// </summary>
    /// <param name="id">The fiscal year.</param>
    /// <param name="body">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reopened year.</returns>
    [HttpPost("{id:guid}/year-end-close/reverse", Name = "general-ledger.fiscal-years.year-end-close.reverse")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalYearDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReverseYearEndClose(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        CancellationToken cancellationToken)
    {
        var reason = new JsonFieldReader().ReadString(JsonBody.OrEmpty(body), "reason").Value;
        var year = await mediator.Send(new ReverseYearEndCloseCommand(id) { Reason = reason }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.fiscal_year_reopened", "Fiscal Year reopened successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(year, message));
    }
}
