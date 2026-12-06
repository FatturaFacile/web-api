// <copyright file="SbcPricingSubscriptionController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SalesBoundedContext;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;
using FatturaFacile.Application.Sales.BoundedContext.Subscriptions;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Pricing guardrails and recurring subscriptions (Laravel "PricingAndSubscriptionController"), module "sales_bounded_context". Every list uses the grid protocol and every record belongs to the active tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales-bounded-context")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SbcPricingSubscriptionController(ISender mediator, ResourceMessages messages) : SbcControllerBase(mediator, messages)
{
    /// <summary>
    /// Lists the pricing guardrail records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("pricing-guardrails", Name = "sales-bounded-context.pricing-guardrails.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcPricingGuardrailDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> PricingGuardrailsIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcPricingGuardrailDto>("sbc_pricing_guardrail", cancellationToken);

    /// <summary>
    /// Evaluates a price rule against the margin guardrail ("POST /api/v1/sales-bounded-context/pricing-guardrails"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("pricing-guardrails", Name = "sales-bounded-context.pricing-guardrails.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcPricingGuardrailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PricingGuardrailsStore([FromBody] JsonElement body, [FromServices] IValidator<EvaluatePricingGuardrailCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EvaluatePricingGuardrailPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_pricing_guardrail", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Approves the margin override of a guardrail (403 unless the user is an owner, admin, accountant or sales manager). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The identifier of the record.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated record.</returns>
    [HttpPost("pricing-guardrails/{id:guid}/approve-override", Name = "sales-bounded-context.pricing-guardrails.approve-override")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcPricingGuardrailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PricingGuardrailsApproveOverride(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body, [FromServices] IValidator<ApprovePricingOverrideCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ApprovePricingOverridePayload.Parse(body, id).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await UpdatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_pricing_guardrail", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the recurring subscription records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("subscriptions", Name = "sales-bounded-context.subscriptions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcRecurringSubscriptionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> SubscriptionsIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcRecurringSubscriptionDto>("sbc_subscription", cancellationToken);

    /// <summary>
    /// Activates a recurring subscription ("POST /api/v1/sales-bounded-context/subscriptions"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("subscriptions", Name = "sales-bounded-context.subscriptions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcRecurringSubscriptionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubscriptionsStore([FromBody] JsonElement body, [FromServices] IValidator<CreateSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreateSubscriptionPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_subscription", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Applies a lifecycle action to a subscription (pause, resume, upgrade, downgrade, revalue index, cancel). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The identifier of the record.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated record.</returns>
    [HttpPost("subscriptions/{id:guid}/transition", Name = "sales-bounded-context.subscriptions.transition")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcRecurringSubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubscriptionsTransition(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body, [FromServices] IValidator<TransitionSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TransitionSubscriptionPayload.Parse(body, id).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await UpdatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_subscription", cancellationToken).ConfigureAwait(false);
    }
}
