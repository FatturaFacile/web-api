// <copyright file="SubscriptionContractLifecycleController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SubscriptionBilling;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Application.SubscriptionBilling.Subscriptions;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The life of a subscription contract, module "subscriptions" (Laravel "SubscriptionController"): billing, pause, suspension,
/// reactivation, cancellation, plan and quantity changes with their proration, and the billed periods.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sub/contracts/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionContractLifecycleController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Bills the periods of the subscription that are due today: one invoice per period, none when billed again. The "error" meta
    /// carries the failure that stopped the billing. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The subscription.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The periods invoiced.</returns>
    [HttpPost("bill", Name = "sub.contracts.bill")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InvoiceScheduleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Bill(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new BillSubscriptionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_billed", "Invoices created", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Invoices, message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["error"] = result.Error }));
    }

    /// <summary>Pauses a live subscription, optionally until a day. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The reason and the day the pause ends, which may be omitted.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated subscription with its lines and versions.</returns>
    [HttpPost("pause", Name = "sub.contracts.pause")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pause(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<PauseSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SubscriptionBillingPayload.PauseAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var subscription = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_paused", "Subscription paused successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subscription, message));
    }

    /// <summary>Suspends a live subscription until it is reactivated. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The reason, which may be omitted.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated subscription with its lines and versions.</returns>
    [HttpPost("suspend", Name = "sub.contracts.suspend")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Suspend(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<SuspendSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var command = SubscriptionBillingPayload.Suspend(id, JsonBody.OrEmpty(body), validator);
        var subscription = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_suspended", "Subscription suspended successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subscription, message));
    }

    /// <summary>Resumes a paused or suspended subscription. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated subscription with its lines and versions.</returns>
    [HttpPost("reactivate", Name = "sub.contracts.reactivate")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reactivate(Guid id, CancellationToken cancellationToken)
    {
        var subscription = await mediator.Send(new ReactivateSubscriptionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_reactivated", "Subscription reactivated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subscription, message));
    }

    /// <summary>Moves the subscription to a plan costing more per period. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The new plan, the quantity, the effective day and the reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated subscription with its lines and versions.</returns>
    [HttpPost("upgrade", Name = "sub.contracts.upgrade")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Upgrade(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpgradeSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SubscriptionBillingPayload.UpgradeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var subscription = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_upgraded", "Subscription upgraded successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subscription, message));
    }

    /// <summary>Moves the subscription to a plan costing less per period. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The new plan, the quantity, the effective day and the reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated subscription with its lines and versions.</returns>
    [HttpPost("downgrade", Name = "sub.contracts.downgrade")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Downgrade(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DowngradeSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SubscriptionBillingPayload.DowngradeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var subscription = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_downgraded", "Subscription downgraded successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subscription, message));
    }

    /// <summary>Changes the seats of the plan line, prorated. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The quantity, the effective day and the reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated subscription with its lines and versions.</returns>
    [HttpPost("quantity", Name = "sub.contracts.quantity")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Quantity(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ChangeSubscriptionQuantityCommand> validator, CancellationToken cancellationToken)
    {
        var command = SubscriptionBillingPayload.ChangeQuantity(id, body, validator);
        var subscription = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_quantity_changed", "Subscription quantity changed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subscription, message));
    }

    /// <summary>Shows what a plan or quantity change would invoice (positive) or credit (negative), without applying it.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="newPlanId">The plan after the change.</param>
    /// <param name="quantity">The quantity after the change.</param>
    /// <param name="effectiveDate">The day the change takes effect.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proration.</returns>
    [HttpGet("proration-preview", Name = "sub.contracts.proration-preview")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<ProrationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ProrationPreview(
        Guid id,
        [FromQuery(Name = "new_plan_id")] Guid? newPlanId,
        [FromQuery(Name = "quantity")] decimal? quantity,
        [FromQuery(Name = "effective_date")] DateOnly? effectiveDate,
        CancellationToken cancellationToken)
    {
        var proration = await mediator.Send(new GetSubscriptionProrationQuery(id, newPlanId, quantity, effectiveDate), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.proration_retrieved", "Proration", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proration, message));
    }

    /// <summary>Cancels the subscription immediately or at the end of the term. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The reason, its code, the kind of cancellation, the day and the refund.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated subscription with its lines and versions.</returns>
    [HttpPost("cancel", Name = "sub.contracts.cancel")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CancelSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var command = SubscriptionBillingPayload.Cancel(id, body, validator);
        var subscription = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_cancelled", "Subscription cancelled successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subscription, message));
    }

    /// <summary>Lists the billed periods, proration invoices, credit notes and failed attempts of the subscription, oldest first.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The billed periods.</returns>
    [HttpGet("invoices", Name = "sub.contracts.invoices")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InvoiceScheduleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Invoices(Guid id, CancellationToken cancellationToken)
    {
        var periods = await mediator.Send(new ListSubscriptionInvoicesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.contract_invoices_retrieved", "Subscription invoices", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(periods, message));
    }
}
