// <copyright file="CreditCollectionCasesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CreditManagement;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CreditManagement.Cases;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The collection cases worked along a dunning strategy, module "credit-management".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/credit-management/cases")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CreditCollectionCasesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CreditScorecardController.Module;

    /// <summary>Lists the collection cases, the latest first. Query filters: status, customer_id, collector_id, priority.</summary>
    /// <param name="status">Keeps one status.</param>
    /// <param name="customerId">Keeps one customer.</param>
    /// <param name="collectorId">Keeps one collector.</param>
    /// <param name="priority">Keeps one priority: low, normal or high.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of cases, or the distinct values of a column.</returns>
    [HttpGet(Name = "credit-management.cases.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CollectionCaseDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery(Name = "collector_id")] string? collectorId,
        [FromQuery(Name = "priority")] string? priority,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCasesQuery(GridRequestReader.Read(Request.Query), status, customerId, collectorId, priority), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("credit_management.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Opens a case on the overdue invoices of a customer: all of them, or the invoice_ids given. The default dunning strategy
    /// applies unless strategy_id is given. An invoice is in one open case at a time. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The case with its invoices and strategy.</returns>
    [HttpPost(Name = "credit-management.cases.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CollectionCaseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.CaseAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.case_saved", "The collection case was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets a case with its invoices, strategy steps, actions, promises and disputes.</summary>
    /// <param name="id">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The case with its invoices, actions, promises and disputes.</returns>
    [HttpGet("{id:guid}", Name = "credit-management.cases.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CollectionCaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCaseQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the priority, notes, collector or next action day of an open case. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The case with its invoices, actions, promises and disputes.</returns>
    [HttpPut("{id:guid}", Name = "credit-management.cases.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CollectionCaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.CaseChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.case_updated", "The collection case was updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a call, email, letter, visit, legal action or note done on an open case. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The action.</returns>
    [HttpPost("{id:guid}/actions", Name = "credit-management.cases.actions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CaseActionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreAction(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddCaseActionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.CaseActionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.case_action_saved", "The action was recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>
    /// Runs the next step of the strategy: it must be due (the oldest invoice of the case is as many days overdue as the step asks
    /// for) and the case must have no open dispute and no pending promise. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The case with its invoices, actions, promises and disputes.</returns>
    [HttpPost("{id:guid}/advance", Name = "credit-management.cases.advance")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CollectionCaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Advance(
        Guid id,
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<AdvanceCaseCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.CaseAdvanceAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.case_advanced", "The dunning step was run.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sets the collector of an open case; a null collector_id clears it. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The case with its invoices, actions, promises and disputes.</returns>
    [HttpPost("{id:guid}/assign", Name = "credit-management.cases.assign")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CollectionCaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Assign(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AssignCaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.CaseAssignmentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.case_assigned", "The collection case was assigned.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Closes a case as resolved (only when nothing is outstanding) or written off (reserved to owners, administrators and members
    /// granted "credit-management.approve"). A case with an open dispute cannot be closed. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The case.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The case with its invoices, actions, promises and disputes.</returns>
    [HttpPost("{id:guid}/close", Name = "credit-management.cases.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CollectionCaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CloseCaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.CaseClosingAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.case_closed", "The collection case was closed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Re-reads what is still owed on the invoices of the case; a case with nothing outstanding is resolved. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The case with its invoices, actions, promises and disputes.</returns>
    [HttpPost("{id:guid}/refresh", Name = "credit-management.cases.refresh")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CollectionCaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Refresh(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RefreshCaseCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.case_refreshed", "The amounts of the case were refreshed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
