// <copyright file="SubscriptionRevenueController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.SubscriptionBilling.Revenue;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The IFRS 15 revenue contracts of the subscriptions and the recognition of their deferred revenue, module "subscriptions" (Laravel
/// "RevenueRecognitionController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/subscriptions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SubscriptionRevenueController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the revenue contracts, latest inception first.</summary>
    /// <param name="status">The status to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of revenue contracts, or the distinct values of a column.</returns>
    [HttpGet("revenue-contracts", Name = "subscriptions.revenue-contracts.index")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RevenueContractDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRevenueContractsQuery(GridRequestReader.Read(Request.Query), status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("subscription_billing.messages.revenue_contracts_retrieved", "Revenue contracts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows a revenue contract with its performance obligations and monthly slices.</summary>
    /// <param name="id">The revenue contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract with its obligations.</returns>
    [HttpGet("revenue-contracts/{id:guid}", Name = "subscriptions.revenue-contracts.show")]
    [ModuleAccess(SubscriptionPlansController.Module)]
    [ProducesResponseType<ApiResponse<RevenueContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var contract = await mediator.Send(new GetRevenueContractQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.revenue_contract_retrieved", "Revenue contract retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Posts the deferred revenue due up to a day, one ledger entry per month (Dr deferred revenue, Cr revenue) for the slices of issued
    /// documents. Running it again posts nothing twice; a month the ledger refuses is reported in the errors. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The last day recognized, which may be omitted.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries written, the amount, the ledger entries, the months and the errors.</returns>
    [HttpPost("revenue-recognition/recognize", Name = "subscriptions.revenue-recognition.recognize")]
    [ModuleAccess(SubscriptionPlansController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecognitionResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Recognize([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RecognizeRevenueCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SubscriptionBillingPayload.RecognizeRevenueAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.revenue_recognized", "Revenue recognized", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
