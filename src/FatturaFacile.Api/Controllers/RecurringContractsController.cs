// <copyright file="RecurringContractsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Application.RecurringContracts.Indexation;
using FatturaFacile.Application.RecurringContracts.Lifecycle;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The recurring contracts of the tenant, module "invoicing" (Laravel "RecurringContractController"): read for GET, write
/// otherwise. Besides the CRUD and the metrics it has the lifecycle actions (activate, suspend, cancel, renew), the indexation
/// and the immediate billing.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/recurring-contracts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RecurringContractsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = "invoicing";

    private const string Resource = "recurring_contract";
    private const int DefaultPerPage = 15;

    /// <summary>
    /// Lists the contracts as a grid page. The legacy filters "status", "contract_type", "customer_id", "due_before",
    /// "renewing_within_days" and "search" narrow the list.
    /// </summary>
    /// <param name="status">The state to keep.</param>
    /// <param name="contractType">The kind of contract to keep.</param>
    /// <param name="customerId">The customer to keep.</param>
    /// <param name="dueBefore">The day the next billing must not pass.</param>
    /// <param name="renewingWithinDays">The number of days within which the contract must end.</param>
    /// <param name="search">The text to look for in the number, the title and the customer name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of contracts, or the distinct values of a column.</returns>
    [HttpGet("", Name = "recurring-contracts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecurringContractDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "contract_type")] string? contractType,
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery(Name = "due_before")] string? dueBefore,
        [FromQuery(Name = "renewing_within_days")] string? renewingWithinDays,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var filter = new RecurringContractFilter
        {
            Status = status,
            ContractType = contractType,
            CustomerId = customerId,
            DueBefore = dueBefore,
            RenewingWithinDays = renewingWithinDays,
            Search = search,
        };
        var result = await mediator.Send(new ListRecurringContractsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), filter), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a contract with its lines and its optional indexation clause. Send an "Idempotency-Key" header to make retries
    /// safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the contract.</returns>
    [HttpPost("", Name = "recurring-contracts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecurringContractDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRecurringContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RecurringContractsPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(contract, message));
    }

    /// <summary>Gets the counts per state and the recurring revenue (MRR, ARR) of the contracts.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The metrics.</returns>
    [HttpGet("metrics", Name = "recurring-contracts.metrics")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RecurringContractMetricsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Metrics(CancellationToken cancellationToken)
    {
        var metrics = await mediator.Send(new GetRecurringContractMetricsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(metrics, message));
    }

    /// <summary>Shows a contract with its lines, its clause and its indexation history.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract view.</returns>
    [HttpGet("{id:guid}", Name = "recurring-contracts.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RecurringContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var contract = await mediator.Send(new GetRecurringContractQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Changes a contract; only the fields that are sent change, and sent lines replace the stored ones. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved contract.</returns>
    [HttpPut("{id:guid}", Name = "recurring-contracts.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecurringContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRecurringContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RecurringContractsPayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>Deletes a contract (a soft delete).</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer with a message.</returns>
    [HttpDelete("{id:guid}", Name = "recurring-contracts.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRecurringContractCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Activates a contract: it is billed from now on. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract after the change.</returns>
    [HttpPost("{id:guid}/activate", Name = "recurring-contracts.activate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecurringContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        var contract = await mediator.Send(new ActivateRecurringContractCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>Suspends a contract: it is not billed until it is activated again. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract after the change.</returns>
    [HttpPost("{id:guid}/suspend", Name = "recurring-contracts.suspend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecurringContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Suspend(Guid id, CancellationToken cancellationToken)
    {
        var contract = await mediator.Send(new SuspendRecurringContractCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Cancels a contract, keeping the optional "cancellation_reason" and the time. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract after the change.</returns>
    [HttpPost("{id:guid}/cancel", Name = "recurring-contracts.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecurringContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<CancelRecurringContractCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await RecurringContractsPayload.CancelAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Renews a contract by hand: the end moves by "renewal_months" (the renewal period of the contract, or 12, when absent) and
    /// the contract is active again. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract after the change.</returns>
    [HttpPost("{id:guid}/renew", Name = "recurring-contracts.renew")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecurringContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Renew(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RenewRecurringContractCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await RecurringContractsPayload.RenewAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Applies a published price index rate ("price_index_rate_id") to the contract: the unit prices follow the change, the clause
    /// moves its base and the change is logged. The answer is 200 with the log. Send an "Idempotency-Key" header to make retries
    /// safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The indexation log.</returns>
    [HttpPost("{id:guid}/apply-indexation", Name = "recurring-contracts.apply-indexation")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IndexationLogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ApplyIndexation(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ApplyContractIndexationCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await RecurringContractsPayload.IndexationAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var log = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("recurring_contracts.messages.indexation_applied", "Indexation applied successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(log, message));
    }

    /// <summary>
    /// Invoices the next cycle of the contract at once, in a manual billing run of its own. The invoice is generated by the sales
    /// invoice engine. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice that was generated.</returns>
    [HttpPost("{id:guid}/bill-now", Name = "recurring-contracts.bill-now")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BillNowResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BillNow(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new BillContractNowCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("recurring_contracts.messages.invoice_generated", "Invoice generated successfully for recurring contract.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }
}
