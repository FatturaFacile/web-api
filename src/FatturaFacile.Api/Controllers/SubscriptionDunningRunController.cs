// <copyright file="SubscriptionDunningRunController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Application.SubscriptionBilling.Dunning;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The daily dunning of the subscription invoices, module "subscriptions" (Laravel "DunningController::run").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/subscriptions/dunning/run")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionDunningRunController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Runs the dunning of the company: closes the cases of the paid invoices, announces the collection retries that are due and escalates
    /// the overdue invoices along the policy. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The retries announced, the escalations, the cases resolved and the invoices that failed.</returns>
    [HttpPost("", Name = "subscriptions.dunning.run")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DunningRunResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Run(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RunSubscriptionDunningCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.dunning_executed", "Dunning executed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
