// <copyright file="SubscriptionPlansController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.SubscriptionBilling.Plans;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The plans of subscription billing, module "subscriptions" (Laravel "PlanController"): the list, the creation with price tiers and
/// features, one plan and the change of its name, availability, VAT rate, trial, renewal increase and accounts. Prices and tiers do
/// not change once a plan exists: a new price is a new plan.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/subscriptions/plans")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionPlansController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = "subscriptions";

    private static readonly string[] Truthy = ["1", "true", "on", "yes"];

    /// <summary>Lists the plans of the company by name, with their tiers and features.</summary>
    /// <param name="interval">The billing interval to keep.</param>
    /// <param name="isActive">Keeps the available ("true") or the withdrawn plans; both when the parameter is left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of plans, or the distinct values of a column.</returns>
    [HttpGet("", Name = "subscriptions.plans.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PlanDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "interval")] string? interval, [FromQuery(Name = "is_active")] string? isActive, CancellationToken cancellationToken)
    {
        bool? active = isActive is null ? null : Truthy.Contains(isActive.Trim().ToLowerInvariant(), StringComparer.Ordinal);
        var result = await mediator.Send(new ListSubscriptionPlansQuery(GridRequestReader.Read(Request.Query), interval, active), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("subscription_billing.messages.plans_retrieved", "Plans", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a plan with its tiers and features. A tiered or volume plan needs a valid ladder of tiers (from 0, without gaps or
    /// overlaps, only the last one open-ended). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The plan.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the plan.</returns>
    [HttpPost("", Name = "subscriptions.plans.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSubscriptionPlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SubscriptionBillingPayload.CreatePlanAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var plan = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.plan_created", "Subscription plan created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(plan, message));
    }

    /// <summary>Shows a plan with its tiers and features.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan with its tiers and features.</returns>
    [HttpGet("{id:guid}", Name = "subscriptions.plans.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var plan = await mediator.Send(new GetSubscriptionPlanQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.plan_retrieved", "Plan retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, message));
    }

    /// <summary>
    /// Changes the name, description, availability, VAT rate of the next invoices, trial, renewal increase and accounts of a plan; a
    /// field that is not sent stays as it is. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan with its tiers and features.</returns>
    [HttpPut("{id:guid}", Name = "subscriptions.plans.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSubscriptionPlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SubscriptionBillingPayload.UpdatePlanAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var plan = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.plan_updated", "Subscription plan updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, message));
    }
}
