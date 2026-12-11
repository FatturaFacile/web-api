// <copyright file="SubscriptionBillingRunsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.SubscriptionBilling.BillingRuns;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The billing runs of subscription billing, module "subscriptions" (Laravel "UsageBillingController"): a run bills every period due of the
/// company through the sales invoice engine, one invoice per subscription and period however many times it runs.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/subscriptions/billing-runs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionBillingRunsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the billing runs, latest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of billing runs, or the distinct values of a column.</returns>
    [HttpGet("", Name = "subscriptions.billing-runs.index")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BillingRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBillingRunsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("subscription_billing.messages.billing_runs_retrieved", "Billing runs", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Bills every period due up to the run day plus the lookahead, for the company or one subscription. Send an "Idempotency-Key" header
    /// to make retries safe.
    /// </summary>
    /// <param name="body">The run day, the lookahead days and the subscription, all optional.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The billing run with its outcome.</returns>
    [HttpPost("", Name = "subscriptions.billing-runs.execute")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BillingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Execute([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ExecuteBillingRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SubscriptionBillingPayload.ExecuteBillingRunAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.billing_run_executed", "Billing run executed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>Shows a billing run with its outcome and errors.</summary>
    /// <param name="id">The billing run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run with its outcome.</returns>
    [HttpGet("{id:guid}", Name = "subscriptions.billing-runs.show")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<BillingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new GetBillingRunQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.billing_run_retrieved", "Billing run retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }
}
