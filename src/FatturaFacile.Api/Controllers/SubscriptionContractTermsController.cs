// <copyright file="SubscriptionContractTermsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.SubscriptionBilling.Indexation;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The collection and price terms of a subscription contract, module "subscriptions" (Laravel "SubscriptionController" dunning routes
/// and "IndexationController"): failed collections, the dunning cases, and the indexation clause with its preview and application.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sub/contracts/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionContractTermsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Records a failed collection of an invoice of the subscription: it opens or updates the dunning case and schedules the next
    /// retry. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The invoice and the reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the dunning case.</returns>
    [HttpPost("collection-failures", Name = "sub.contracts.collection-failures")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DunningRecordDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CollectionFailure(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordCollectionFailureCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SubscriptionBillingPayload.CollectionFailureAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var record = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.collection_failure_recorded", "Collection failure recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(record, message));
    }

    /// <summary>Lists the dunning cases of the subscription, latest first.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dunning cases.</returns>
    [HttpGet("dunning", Name = "sub.contracts.dunning")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DunningRecordDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Dunning(Guid id, CancellationToken cancellationToken)
    {
        var cases = await mediator.Send(new ListSubscriptionDunningQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.dunning_cases_retrieved", "Dunning cases", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(cases, message));
    }

    /// <summary>
    /// Sets, changes or removes (a null "indexation_type") the indexation clause. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The index, the ratio, the cap, the base month and the first indexation day.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The clause.</returns>
    [HttpPut("indexation", Name = "sub.contracts.indexation.configure")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IndexationClauseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Configure(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ConfigureSubscriptionIndexationCommand> validator, CancellationToken cancellationToken)
    {
        var command = SubscriptionBillingPayload.ConfigureIndexation(id, body, validator);
        var clause = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.indexation_clause_saved", "Indexation clause saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(clause, message));
    }

    /// <summary>Shows the recalculation sheet of the indexation at a day, without applying it.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="effectiveDate">The day the adjustment takes effect.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sheet.</returns>
    [HttpGet("indexation/preview", Name = "sub.contracts.indexation.preview")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<IndexationSheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(Guid id, [FromQuery(Name = "effective_date")] DateOnly? effectiveDate, CancellationToken cancellationToken)
    {
        var sheet = await mediator.Send(new PreviewSubscriptionIndexationQuery(id, effectiveDate), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.indexation_previewed", "Indexation recalculation sheet", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sheet, message));
    }

    /// <summary>
    /// Applies the indexation of the cycle (once per cycle). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The effective day, which may be omitted.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the adjustment.</returns>
    [HttpPost("indexation/apply", Name = "sub.contracts.indexation.apply")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IndexationAdjustmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Apply(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ApplySubscriptionIndexationCommand> validator, CancellationToken cancellationToken)
    {
        var command = SubscriptionBillingPayload.ApplyIndexation(id, JsonBody.OrEmpty(body), validator);
        var adjustment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.indexation_applied", "Indexation applied", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(adjustment, message));
    }
}
