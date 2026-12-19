// <copyright file="ExpenseReportEntriesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ExpenseManagement;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The lines, mileage claims and allowances of an expense report, its review workflow and its payout files, module "expense_management".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/expense-management/reports/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ExpenseReportEntriesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "expense_management";

    /// <summary>Adds a line to a draft or rejected expense report. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("lines", Name = "expense-management.lines.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseClaimLineDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreLine(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ExpenseEntryPayload.LineAsync(id, lineId: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces a line of a draft or rejected expense report.</summary>
    /// <param name="id">The report.</param>
    /// <param name="lineId">The line.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("lines/{lineId:guid}", Name = "expense-management.lines.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseClaimLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateLine(Guid id, Guid lineId, [FromBody] JsonElement body, [FromServices] IValidator<SaveLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ExpenseEntryPayload.LineAsync(id, lineId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a line from a draft or rejected expense report; the answer carries the new totals of the report.</summary>
    /// <param name="id">The report.</param>
    /// <param name="lineId">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("lines/{lineId:guid}", Name = "expense-management.lines.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DestroyLine(Guid id, Guid lineId, CancellationToken cancellationToken)
    {
        var totals = await mediator.Send(new DeleteLineCommand(id, lineId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.deleted", "Deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["report_totals"] = totals }));
    }

    /// <summary>Claims a journey on a draft or rejected expense report: the rate of the jurisdiction is applied and a mileage line is added. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("mileage-claims", Name = "expense-management.mileage.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseClaimLineDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreMileage(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateMileageClaimCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ExpenseEntryPayload.MileageAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Removes a mileage claim and its line from a draft or rejected expense report.</summary>
    /// <param name="id">The report.</param>
    /// <param name="claimId">The mileage claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("mileage-claims/{claimId:guid}", Name = "expense-management.mileage.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DestroyMileage(Guid id, Guid claimId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteMileageClaimCommand(id, claimId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.deleted", "Deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Downloads the file of a payout of the report (owners, administrators, accountants or expense_management.settle).</summary>
    /// <param name="id">The report.</param>
    /// <param name="payoutId">The payout.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("payouts/{payoutId:guid}/file", Name = "expense-management.payouts.file")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PayoutFile(Guid id, Guid payoutId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetPayoutFileQuery(id, payoutId), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Adds a per-diem allowance to a draft or rejected expense report. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("per-diems", Name = "expense-management.per-diems.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseClaimPerDiemDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StorePerDiem(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreatePerDiemCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ExpenseEntryPayload.PerDiemAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Removes a per-diem allowance from a draft or rejected expense report.</summary>
    /// <param name="id">The report.</param>
    /// <param name="perDiemId">The allowance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("per-diems/{perDiemId:guid}", Name = "expense-management.per-diems.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DestroyPerDiem(Guid id, Guid perDiemId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePerDiemCommand(id, perDiemId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.deleted", "Deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Sends a submitted expense report back to its owner with a reason (managers).</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("reject", Name = "expense-management.reports.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RejectReportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ExpenseEntryPayload.RejectAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.rejected", "Expense report rejected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Takes a submitted expense report under review (managers).</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("start-review", Name = "expense-management.reports.start-review")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> StartReview(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new StartReviewCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.review_started", "Review started.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Submits a draft or rejected expense report for approval (the owner and the managers).</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("submit", Name = "expense-management.reports.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseClaimDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitReportCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("expense_management.message.submitted", "Expense report submitted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
