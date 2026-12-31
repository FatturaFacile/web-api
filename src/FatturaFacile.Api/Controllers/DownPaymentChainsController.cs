// <copyright file="DownPaymentChainsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DownPayments;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DownPayments.Chains;
using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The down payment chains, module "down_payments" (Laravel "DownPaymentChainController"): the plan of advances of a sales order, quote
/// or contract and the emission of each installment as an advance invoice or a pro-forma request.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/down-payment-chains")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DownPaymentChainsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the down payments.</summary>
    public const string Module = "down_payments";

    /// <summary>Lists the chains, latest first.</summary>
    /// <param name="customerId">The customer to filter by.</param>
    /// <param name="status">The status to filter by.</param>
    /// <param name="sourceType">The source type to filter by.</param>
    /// <param name="sourceId">The source to filter by.</param>
    /// <param name="country">The jurisdiction to filter by.</param>
    /// <param name="search">The text to look for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of chains, or the distinct values of a column.</returns>
    [HttpGet("", Name = "down-payment-chains.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChainDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "source_type")] string? sourceType,
        [FromQuery(Name = "source_id")] string? sourceId,
        [FromQuery(Name = "country")] string? country,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListChainsQuery(GridRequestReader.Read(Request.Query), customerId, status, sourceType, sourceId, country, search, Query("per_page")), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("down_payments.messages.listed", "Down payment chains", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a chain from a sales order, a quote or a contract, with its installments. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The source, the template or the installments, the contract data and the notes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The chain with its installments.</returns>
    [HttpPost("from-source", Name = "down-payment-chains.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChainDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<CreateChainCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DownPaymentsPayload.CreateChainAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var chain = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.created", "Down payment chain created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(chain, message));
    }

    /// <summary>Lists the choices of the chain forms: templates, trigger types, calculation modes and instruments.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lookups.</returns>
    [HttpGet("lookups", Name = "down-payment-chains.lookups")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LookupsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Lookups(CancellationToken cancellationToken)
    {
        var lookups = await mediator.Send(new GetLookupsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.loaded", "Down payment lookups", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lookups, message));
    }

    /// <summary>Previews the installments of a plan without saving it.</summary>
    /// <param name="body">The source, the template or the installments and the contract data.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The source and the computed installments.</returns>
    [HttpPost("preview-plan", Name = "down-payment-chains.preview-plan")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PlanPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewPlan([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<PreviewChainPlanQuery> validator, CancellationToken cancellationToken)
    {
        var query = await DownPaymentsPayload.PreviewPlanAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.previewed", "Plan previewed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>Shows a chain with its installments, links, deposits, deductions and the analytical VAT matrix.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The chain with its graph.</returns>
    [HttpGet("{id:guid}", Name = "down-payment-chains.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ChainDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var chain = await mediator.Send(new GetChainQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.retrieved", "Down payment chain retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(chain, message));
    }

    /// <summary>Cancels a chain that has no advance invoice emitted yet. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled chain.</returns>
    [HttpPost("{id:guid}/cancel", Name = "down-payment-chains.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChainDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var chain = await mediator.Send(new CancelChainCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.cancelled", "Down payment chain cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(chain, message));
    }

    /// <summary>
    /// Emits an installment: an advance invoice, a pro-forma request or a deposit receipt, by its instrument. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The chain.</param>
    /// <param name="installmentId">The installment.</param>
    /// <param name="body">The dates and the payment account, all optional.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The installment with the document it produced.</returns>
    [HttpPost("{id:guid}/installments/{installmentId:guid}/emit", Name = "down-payment-chains.installments.emit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EmitResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Emit(Guid id, Guid installmentId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<EmitInstallmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DownPaymentsPayload.EmitAsync(id, installmentId, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.emitted", "Installment emitted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Query(string name) => Request.Query.TryGetValue(name, out var values) ? values.ToString() : null;
}
