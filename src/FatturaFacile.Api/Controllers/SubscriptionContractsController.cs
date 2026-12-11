// <copyright file="SubscriptionContractsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.SubscriptionBilling.Subscriptions;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The subscription contracts of subscription billing, module "subscriptions" (Laravel "SubscriptionController"): the list, the
/// creation from a plan, one subscription with its lines and versions, and the activation of a subscription that waited for an approval.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sub/contracts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionContractsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the subscriptions of the company, newest first.</summary>
    /// <param name="search">A text found in the number, the name, the plan name or the customer name.</param>
    /// <param name="status">The status to keep.</param>
    /// <param name="customerId">The customer to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of subscriptions, or the distinct values of a column.</returns>
    [HttpGet("", Name = "sub.contracts.index")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SubscriptionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "search")] string? search,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "customer_id")] Guid? customerId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSubscriptionsQuery(GridRequestReader.Read(Request.Query), search, status, customerId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("subscription_billing.messages.subscriptions_retrieved", "Subscriptions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a subscription of a customer to an available plan: in trial when the plan (or the request) gives trial days, active
    /// otherwise. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The customer, the plan, the start date, the terms and the added lines.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the subscription.</returns>
    [HttpPost("", Name = "sub.contracts.store")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SubscriptionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SubscriptionBillingPayload.CreateSubscriptionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var subscription = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_created", "Subscription created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(subscription, message));
    }

    /// <summary>Shows a subscription with its plan, lines and versions.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subscription with its plan, lines and versions.</returns>
    [HttpGet("{id:guid}", Name = "sub.contracts.show")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<SubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var subscription = await mediator.Send(new GetSubscriptionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_retrieved", "Subscription retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subscription, message));
    }

    /// <summary>
    /// Activates a subscription that waits for an approval (pending or draft); any other status answers 422. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The subscription.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subscription with its plan, lines and versions.</returns>
    [HttpPost("{id:guid}/activate", Name = "sub.contracts.activate")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        var subscription = await mediator.Send(new ActivateSubscriptionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.subscription_activated", "Subscription activated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subscription, message));
    }
}
