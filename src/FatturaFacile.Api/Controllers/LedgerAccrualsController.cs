// <copyright file="LedgerAccrualsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The accruals and deferrals of the general ledger (Laravel "AccrualController", module "ledger"): rateo and risconto entries on a
/// cut-off date, the year-end closing and reversal automation, the schedule summary and its reconciliation export. Reads need the read
/// level of the module, every change the write level. Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/accruals")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerAccrualsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 1000;

    /// <summary>
    /// Lists the accruals by cut-off date ("accrual_type", "cutoff_date", grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "general-ledger.accruals.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccrualDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var cutoff = reader.ReadDate("cutoff_date");
        reader.ThrowIfInvalid();
        var query = new ListAccrualsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), reader.ReadString("accrual_type"), cutoff);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return result.IsValues ? Ok(ApiResponse.Values(result.Values!)) : Ok(ApiResponse.Paged(result.Page!));
    }

    /// <summary>
    /// Posts an accrual or deferral.
    /// </summary>
    /// <param name="body">The accrual.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accrual that was posted.</returns>
    [HttpPost(Name = "general-ledger.accruals.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccrualDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateAccrualCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AccrualPayload.ReadStoreAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var accrual = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.accrual_posted", "Accrual posted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(accrual, message));
    }

    /// <summary>
    /// Previews the split of an amount between the closed year and the next ones, without posting.
    /// </summary>
    /// <param name="body">The amount, the coverage and the cut-off.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calculation.</returns>
    [HttpPost("preview", Name = "general-ledger.accruals.preview")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccrualCalculation>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewAccrualQuery> validator, CancellationToken cancellationToken)
    {
        var query = await AccrualPayload.ReadPreviewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var calculation = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(calculation));
    }

    /// <summary>
    /// Posts the year-end accrual and deferral entries of the schedule items.
    /// </summary>
    /// <param name="body">The year, the items and the balance sheet accounts.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was posted, skipped and refused.</returns>
    [HttpPost("closing-entries", Name = "general-ledger.accruals.closing-entries")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccrualClosingResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ClosingEntries([FromBody] JsonElement body, [FromServices] IValidator<GenerateAccrualClosingEntriesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AccrualPayload.ReadClosingAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.accrual_closing_processed", "Year-end accrual closing entries processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Posts the reversal entries of accruals and deferrals.
    /// </summary>
    /// <param name="body">The year, the accruals and the reversal date.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was reversed, skipped and refused.</returns>
    [HttpPost("reversals", Name = "general-ledger.accruals.reversals")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccrualReversalsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reversals([FromBody] JsonElement body, [FromServices] IValidator<GenerateAccrualReversalsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AccrualPayload.ReadReversalsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.accrual_reversals_processed", "Accrual reversal entries processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Summarizes the accrual schedule of a fiscal year with its KPIs.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    [HttpGet("summary", Name = "general-ledger.accruals.summary")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<AccrualSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(AccrualPayload.ReadSummary(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary));
    }

    /// <summary>
    /// Exports the accrual schedule for the reconciliation ("format" csv or xlsx).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("reconciliation-export", Name = "general-ledger.accruals.reconciliation-export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReconciliationExport(CancellationToken cancellationToken)
    {
        var file = await mediator.Send(AccrualPayload.ReadExport(Request.Query), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Shows an accrual with the journal entry.
    /// </summary>
    /// <param name="id">The accrual identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accrual.</returns>
    [HttpGet("{id:guid}", Name = "general-ledger.accruals.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<AccrualDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var accrual = await mediator.Send(new GetAccrualQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(accrual));
    }
}
