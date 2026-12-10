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
using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The recurring contracts of the tenant, module "invoicing" (Laravel "RecurringContractController"): read for GET, write
/// otherwise. The lifecycle actions (activate, suspend, cancel, renew), the indexation and the immediate billing belong to the
/// second part of the slice.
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
}
