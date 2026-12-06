// <copyright file="ReceivablesAnalyticsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Receivables;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Analytics;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The receivables analytics of the invoicing module (Laravel "ReceivablesController"): the dashboard, the aging, the DSO, the
/// bad debt provision with its rates and postings. Changing the rates and posting the provision need a credit manager.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/receivables")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReceivablesAnalyticsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the dashboard: the indicators, the aging and the customers blocked by the credit policy.
    /// </summary>
    /// <param name="currency">The currency; the default currency of the tenant when absent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("dashboard", Name = "receivables.dashboard")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<ReceivablesDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard([FromQuery] string? currency, CancellationToken cancellationToken)
    {
        var dashboard = await mediator.Send(new GetReceivablesDashboardQuery(currency), cancellationToken).ConfigureAwait(false);
        return await RetrievedAsync(dashboard, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the aging of the receivables by days past due.
    /// </summary>
    /// <param name="customerId">Restricts the aging to a customer.</param>
    /// <param name="currency">The currency; the default currency of the tenant when absent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The aging.</returns>
    [HttpGet("aging", Name = "receivables.aging")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<ReceivablesAgingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Aging(
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery] string? currency,
        CancellationToken cancellationToken)
    {
        var aging = await mediator.Send(new GetReceivablesAgingQuery(QueryGuids.Read(customerId), currency), cancellationToken).ConfigureAwait(false);
        return await RetrievedAsync(aging, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the days sales outstanding.
    /// </summary>
    /// <param name="customerId">Restricts the calculation to a customer.</param>
    /// <param name="currency">The currency; the default currency of the tenant when absent.</param>
    /// <param name="periodDays">The length of the period in days (1 to 3660); 90 when absent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DSO.</returns>
    [HttpGet("dso", Name = "receivables.dso")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<DsoDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dso(
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery] string? currency,
        [FromQuery(Name = "period_days")] string? periodDays,
        CancellationToken cancellationToken)
    {
        var dso = await mediator.Send(new GetReceivablesDsoQuery(QueryGuids.Read(customerId), currency, periodDays), cancellationToken).ConfigureAwait(false);
        return await RetrievedAsync(dso, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Calculates the bad debt provision on the open receivables.
    /// </summary>
    /// <param name="customerId">Restricts the calculation to a customer.</param>
    /// <param name="currency">The currency; the default currency of the tenant when absent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The provision.</returns>
    [HttpGet("provision", Name = "receivables.provision")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<ProvisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Provision(
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery] string? currency,
        CancellationToken cancellationToken)
    {
        var provision = await mediator.Send(new GetBadDebtProvisionQuery(QueryGuids.Read(customerId), currency), cancellationToken).ConfigureAwait(false);
        return await RetrievedAsync(provision, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Stores the provision rates of the aging buckets (403 unless the user manages the credit). Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The rates, a "rates" object of percentages by bucket key.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored rates, as "xx.xx" text by bucket key.</returns>
    [HttpPut("provision/rates", Name = "receivables.provision.rates")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, string>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveRates([FromBody] JsonElement body, [FromServices] IValidator<SaveProvisionRatesCommand> validator, CancellationToken cancellationToken)
    {
        var command = AnalyticsProvisionRatesPayload.Parse(body).EnsureTypes(validator);
        var rates = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.provision_saved", "Provision rates saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rates, message));
    }

    /// <summary>
    /// Books the adjustment of the provision: 201 with the posting when something was booked, 200 when the adjustment is zero
    /// (403 unless the user manages the credit). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The optional "as_of" date and "currency".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures and the posting.</returns>
    [HttpPost("provision/post", Name = "receivables.provision.post")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProvisionPostResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<ProvisionPostResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<PostBadDebtProvisionCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = AnalyticsProvisionPostPayload.Parse(JsonBody.OrEmpty(body)).EnsureTypes(validator);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.provision_posted", "Provision adjustment processed", cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Posted ? StatusCodes.Status201Created : StatusCodes.Status200OK, ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Lists the latest provision postings, newest first (at most 100).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The postings.</returns>
    [HttpGet("provision/postings", Name = "receivables.provision.postings")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProvisionPostingDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Postings(CancellationToken cancellationToken)
    {
        var postings = await mediator.Send(new ListProvisionPostingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.listed", "Receivables retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(postings, message));
    }

    private async Task<OkObjectResult> RetrievedAsync<T>(T data, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
