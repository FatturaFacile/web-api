// <copyright file="SubscriptionIndexationController.cs" company="Fattura Facile">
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

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The inflation indices of subscription billing, module "subscriptions" (Laravel "IndexationController"): the values of the ISTAT FOI
/// and LIK indices the indexation of the subscriptions reads.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/subscriptions/indexation/indices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionIndexationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the recorded index values, latest month first, up to 240.</summary>
    /// <param name="indexType">The index to keep: istat_foi or lik.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The index values.</returns>
    [HttpGet("", Name = "subscriptions.indexation.indices")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InflationIndexDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "index_type")] string? indexType, CancellationToken cancellationToken)
    {
        var indices = await mediator.Send(new ListInflationIndicesQuery(indexType), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.indices_retrieved", "Inflation indices", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(indices, message));
    }

    /// <summary>
    /// Records the value of an index for a month; recording again for the same month replaces the value. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The index, the month ("yyyy-MM"), the value, the base period and the source.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the index value.</returns>
    [HttpPost("", Name = "subscriptions.indexation.indices.store")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InflationIndexDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RecordInflationIndexCommand> validator, CancellationToken cancellationToken)
    {
        var command = SubscriptionBillingPayload.RecordIndex(body, validator);
        var index = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.index_recorded", "Index recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(index, message));
    }
}
