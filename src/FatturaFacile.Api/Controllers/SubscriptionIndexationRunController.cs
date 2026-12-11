// <copyright file="SubscriptionIndexationRunController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.SubscriptionBilling.Indexation;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The adjustments the indexation of the subscriptions applied and the processing of the ones that are due, module "subscriptions"
/// (Laravel "IndexationController::adjustments" and "process").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/subscriptions/indexation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionIndexationRunController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the price adjustments applied, with their recalculation sheet, latest effective day first, up to 200.</summary>
    /// <param name="subscriptionId">The subscription to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustments.</returns>
    [HttpGet("adjustments", Name = "subscriptions.indexation.adjustments")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IndexationAdjustmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Adjustments([FromQuery(Name = "subscription_id")] Guid? subscriptionId, CancellationToken cancellationToken)
    {
        var adjustments = await mediator.Send(new ListIndexationAdjustmentsQuery(subscriptionId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.adjustments_retrieved", "Indexation adjustments", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(adjustments, message));
    }

    /// <summary>
    /// Applies the adjustment of every subscription whose indexation day has come; the ones whose index is not published yet are reported
    /// as skipped. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The day the indexations are due on, which may be omitted.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustments applied and the subscriptions skipped.</returns>
    [HttpPost("process", Name = "subscriptions.indexation.process")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IndexationProcessResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Process([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ProcessSubscriptionIndexationsCommand> validator, CancellationToken cancellationToken)
    {
        var command = SubscriptionBillingPayload.ProcessIndexations(JsonBody.OrEmpty(body), validator);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.indexation_processed", "Indexations processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
