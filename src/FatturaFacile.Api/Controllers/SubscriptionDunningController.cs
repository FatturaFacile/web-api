// <copyright file="SubscriptionDunningController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.SubscriptionBilling.Dunning;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The dunning policy of subscription billing, module "subscriptions" (Laravel "DunningController"): the days of delay at which an
/// unpaid subscription invoice escalates, and how often a collection is retried.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/subscriptions/dunning-policy")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionDunningController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Shows the dunning policy of the company: the saved one, or the built-in days while none is saved.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dunning policy.</returns>
    [HttpGet("", Name = "subscriptions.dunning-policy.show")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<DunningPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var policy = await mediator.Send(new GetDunningPolicyQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.dunning_policy_retrieved", "Dunning policy", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }

    /// <summary>
    /// Saves the dunning policy of the company; the days must grow from the soft reminder to the formal notice, the suspension and
    /// the termination. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The policy.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dunning policy.</returns>
    [HttpPut("", Name = "subscriptions.dunning-policy.update")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DunningPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<SaveDunningPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = SubscriptionBillingPayload.SaveDunningPolicy(body, validator);
        var policy = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.dunning_policy_saved", "Dunning policy saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }
}
