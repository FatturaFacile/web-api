// <copyright file="AccountsPayableRunsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Payables;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Payables;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The payment runs (distinte di pagamento) of the accounts payable module: proposal, approval by the CFO and execution of the
/// supplier payments (modules "accounts_payable" and "accounts_payable_approval").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/accounts-payable/payment-runs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AccountsPayableRunsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the payment runs, newest first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of runs, without their rows.</returns>
    [HttpGet("", Name = "accounts-payable.payment-runs.index")]
    [ModuleAccess(AccountsPayableController.PayablesModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListPaymentRunsQuery(GridRequestReader.Read(Request.Query), PaymentRunsFilterPayload.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("payables.messages.payment_runs_retrieved", "Payment runs retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Previews a payment run without saving it.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan of the run.</returns>
    [HttpPost("preview", Name = "accounts-payable.payment-runs.preview")]
    [ModuleAccess(AccountsPayableController.PayablesModule)]
    [ProducesResponseType<ApiResponse<PaymentRunPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewPaymentRunQuery> validator, CancellationToken cancellationToken)
    {
        var payload = PaymentRunCriteriaPayload.Parse(body);
        var plan = await mediator.Send(await payload.EnsurePreviewAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.payment_run_previewed", "Payment run previewed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, message));
    }

    /// <summary>
    /// Prepares a draft payment run and reserves its open items.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft run.</returns>
    [HttpPost("", Name = "accounts-payable.payment-runs.store")]
    [ModuleAccess(AccountsPayableController.PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePaymentRunCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PaymentRunCriteriaPayload.Parse(body);
        var run = await mediator.Send(await payload.EnsureCreateAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.payment_run_created", "Payment run prepared.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Shows a payment run with its rows, transfers and offsets.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run with its rows, transfers and offsets.</returns>
    [HttpGet("{id:guid}", Name = "accounts-payable.payment-runs.show")]
    [ModuleAccess(AccountsPayableController.PayablesModule)]
    [ProducesResponseType<ApiResponse<PaymentRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new GetPaymentRunQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.payment_run_retrieved", "Payment run retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Sends a draft run to the CFO.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run awaiting approval.</returns>
    [HttpPost("{id:guid}/submit", Name = "accounts-payable.payment-runs.submit")]
    [ModuleAccess(AccountsPayableController.PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new SubmitPaymentRunCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.payment_run_submitted", "Payment run sent for CFO approval.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Takes a run back from the CFO.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft run.</returns>
    [HttpPost("{id:guid}/recall", Name = "accounts-payable.payment-runs.recall")]
    [ModuleAccess(AccountsPayableController.PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Recall(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new RecallPaymentRunCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.payment_run_recalled", "Payment run taken back to draft.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Approves a pending run (not the person who prepared or submitted it).
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The authorized run.</returns>
    [HttpPost("{id:guid}/approve", Name = "accounts-payable.payment-runs.approve")]
    [ModuleAccess(AccountingPayablesController.ApprovalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new ApprovePaymentRunCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.payment_run_approved", "Payment run authorized.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Rejects a pending run, which frees its items.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="body">The JSON body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rejected run.</returns>
    [HttpPost("{id:guid}/reject", Name = "accounts-payable.payment-runs.reject")]
    [ModuleAccess(AccountingPayablesController.ApprovalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RejectPaymentRunCommand> validator,
        CancellationToken cancellationToken)
    {
        var payload = PaymentRunReasonPayload.Parse(JsonBody.OrEmpty(body));
        var run = await mediator.Send(await payload.EnsureRejectAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.payment_run_rejected", "Payment run rejected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Executes an authorized run: the payments are recorded and the items closed.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The executed run.</returns>
    [HttpPost("{id:guid}/execute", Name = "accounts-payable.payment-runs.execute")]
    [ModuleAccess(AccountsPayableController.PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Execute(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new ExecutePaymentRunCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.payment_run_executed", "Payment run executed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Cancels a run that was not executed.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="body">The JSON body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled run.</returns>
    [HttpPost("{id:guid}/cancel", Name = "accounts-payable.payment-runs.cancel")]
    [ModuleAccess(AccountsPayableController.PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<CancelPaymentRunCommand> validator,
        CancellationToken cancellationToken)
    {
        var payload = PaymentRunReasonPayload.Parse(JsonBody.OrEmpty(body));
        var run = await mediator.Send(await payload.EnsureCancelAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.payment_run_cancelled", "Payment run cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Takes an invoice out of a draft run: the credit notes, the cash discount and the transfers are worked out again.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="itemId">The open item of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recalculated run.</returns>
    [HttpDelete("{id:guid}/items/{itemId:guid}", Name = "accounts-payable.payment-runs.items.destroy")]
    [ModuleAccess(AccountsPayableController.PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RemoveItem(Guid id, Guid itemId, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new RemovePaymentRunItemCommand(id, itemId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.payment_run_item_removed", "The invoice was removed and the payment run recalculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }
}
