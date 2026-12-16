// <copyright file="DebtCollectionPaymentPlansController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DebtCollection;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DebtCollection.PaymentPlans;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The payment plans (piani di rientro) agreed with customers; dunning is suspended while a plan is active. Module "debt_collection".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/debt-collection/payment-plans")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DebtCollectionPaymentPlansController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = DebtCollectionPoliciesController.Module;

    /// <summary>Lists the payment plans, newest first. Query filter: customer_id.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment plans.</returns>
    [HttpGet(Name = "debt-collection.plans.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentPlanDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(DebtLegalPayload.Plans(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a payment plan; dunning is suspended while it is active. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment plan.</returns>
    [HttpPost(Name = "debt-collection.plans.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePaymentPlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DebtLegalPayload.PlanAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.plan_saved", "The payment plan was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Completes ("complete"), defaults ("default") or cancels ("cancel") an active payment plan.</summary>
    /// <param name="id">The payment plan.</param>
    /// <param name="step">The transition, from the route: complete, default or cancel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed payment plan.</returns>
    [HttpPost("{id:guid}/{transition:regex(^complete$|^default$|^cancel$)}", Name = "debt-collection.plans.transition")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transition(Guid id, [FromRoute(Name = "transition")] string step, CancellationToken cancellationToken)
    {
        var status = step switch
        {
            "complete" => DunningPlanStatuses.Completed,
            "default" => DunningPlanStatuses.Defaulted,
            _ => DunningPlanStatuses.Cancelled,
        };
        var result = await mediator.Send(new TransitionPaymentPlanCommand(id, status), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.plan_updated", "The payment plan was updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
