// <copyright file="SubscriptionUsageController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SubscriptionBilling;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Application.SubscriptionBilling.Usage;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The metered usage of subscription billing, module "subscriptions" (Laravel "UsageBillingController"): the usage records of the metered
/// lines, billed in arrears with the next invoice of the subscription.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/subscriptions/usage")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionUsageController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the usage records, latest first.</summary>
    /// <param name="subscriptionId">The subscription to keep.</param>
    /// <param name="metricCode">The metric to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of usage records, or the distinct values of a column.</returns>
    [HttpGet("", Name = "subscriptions.usage.index")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UsageEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "subscription_id")] Guid? subscriptionId,
        [FromQuery(Name = "metric_code")] string? metricCode,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListUsageEventsQuery(GridRequestReader.Read(Request.Query), subscriptionId, metricCode), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("subscription_billing.messages.usage_retrieved", "Usage events", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Records a usage event on a metered line of a live subscription; the same idempotency key returns the event already recorded. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The line, the metric, the quantity, the moment, the key and the free data.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the usage record.</returns>
    [HttpPost("", Name = "subscriptions.usage.record")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<UsageEventDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RecordUsageCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SubscriptionBillingPayload.RecordUsageAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var usage = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.usage_recorded", "Usage recorded successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(usage, message));
    }
}
