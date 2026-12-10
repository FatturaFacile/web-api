// <copyright file="RecurringBillingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.RecurringContracts;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.RecurringContracts.Billing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The periodic billing of the recurring contracts, module "invoicing" (Laravel "RecurringBillingRunController"): the preview of
/// the contracts that are due and the billing runs.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/recurring-billing")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RecurringBillingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Resource = "billing_run";
    private const int DefaultPerPage = 15;

    /// <summary>Previews the contracts that are due for billing up to a day, with the invoice each would produce.</summary>
    /// <param name="cutoffDate">The day up to which contracts are due ("yyyy-MM-dd"; today when absent).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cutoff day, the number of contracts due and the contracts.</returns>
    [HttpGet("preview", Name = "recurring-billing.preview")]
    [ModuleAccess(RecurringContractsController.Module)]
    [ProducesResponseType<ApiResponse<BillingPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromQuery(Name = "cutoff_date")] string? cutoffDate, CancellationToken cancellationToken)
    {
        var preview = await mediator.Send(new PreviewBillingQuery(cutoffDate), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("recurring_contracts.messages.billing_preview", "Billing preview retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>Lists the billing runs as a grid page, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of runs, or the distinct values of a column.</returns>
    [HttpGet("runs", Name = "recurring-billing.runs.index")]
    [ModuleAccess(RecurringContractsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BillingRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBillingRunsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Executes a manual billing run: every contract that is due up to "cutoff_date" (today when absent), or only the "contract_ids"
    /// listed, is invoiced by the sales invoice engine. A cycle that was already billed is skipped, and a contract that cannot be
    /// invoiced is reported as a failed item. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the run and its items.</returns>
    [HttpPost("runs", Name = "recurring-billing.runs.store")]
    [ModuleAccess(RecurringContractsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BillingRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RunBillingCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await RecurringContractsPayload.RunAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(run, message));
    }

    /// <summary>Shows a billing run with its items, their contracts, customers and invoices.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run with its items.</returns>
    [HttpGet("runs/{id:guid}", Name = "recurring-billing.runs.show")]
    [ModuleAccess(RecurringContractsController.Module)]
    [ProducesResponseType<ApiResponse<BillingRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new GetBillingRunQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }
}
