// <copyright file="ContractRegisterObligationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ContractRegister;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.ContractRegister.Obligations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The obligations and milestones of the contract register, module "contracts" (Laravel "ContractObligationController"): the list
/// of the company, the list of one contract, the creation, the change, the deletion of an item entered by mistake, and the
/// completion or waiver of an open item. The contract kind is "customer" (a service contract) or "supplier" (a framework agreement).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-register")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractRegisterObligationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    private const string KindConstraint = "{kind:" + ContractKinds.RoutePattern + "}";

    /// <summary>
    /// Lists the obligations and milestones of every contract of the company, soonest due first. The legacy filters narrow the
    /// list; a wrong value answers 422.
    /// </summary>
    /// <param name="filter">The filters: "contract_kind", "contract_id", "type", "status", "owner_user_id", "due_within_days" (0 to 3650) and "overdue".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of items, or the distinct values of a column.</returns>
    [HttpGet("obligations", Name = "contract-register.obligations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractObligationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] ContractObligationQuery filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return IndexAsync(filter.ToFilter(), cancellationToken);
    }

    /// <summary>Lists the obligations and milestones of one contract, soonest due first.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items.</returns>
    [HttpGet(KindConstraint + "/{id:guid}/obligations", Name = "contract-register.obligations.contract")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractObligationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ForContract(string kind, Guid id, CancellationToken cancellationToken)
    {
        var items = await mediator.Send(new ListContractObligationsOfContractQuery(kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.obligations_retrieved", "Obligations", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(items, message));
    }

    /// <summary>
    /// Adds an obligation or milestone to a contract in force or being prepared; a milestone can carry an amount with its currency.
    /// A terminated or closed contract answers 409. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The kind of item, the title, the due day and the optional details.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the item.</returns>
    [HttpPost(KindConstraint + "/{id:guid}/obligations", Name = "contract-register.obligations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractObligationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(string kind, Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateContractObligationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractRegisterPayload.CreateObligationAsync(kind, id, body, validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.obligation_created", "Obligation added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(item, message));
    }

    /// <summary>
    /// Changes an open obligation or milestone; a closed one answers 409. A new due day or a new reminder window arms the reminder
    /// again. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="obligationId">The item.</param>
    /// <param name="body">The kind of item, the title, the due day and the optional details.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved item.</returns>
    [HttpPut("obligations/{obligationId:guid}", Name = "contract-register.obligations.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractObligationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid obligationId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateContractObligationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractRegisterPayload.UpdateObligationAsync(obligationId, body, validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.obligation_updated", "Obligation updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Deletes an open item that was entered by mistake (a soft delete); a closed item stays on record and answers 409. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="obligationId">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer with a message.</returns>
    [HttpDelete("obligations/{obligationId:guid}", Name = "contract-register.obligations.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid obligationId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteContractObligationCommand(obligationId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.obligation_deleted", "Obligation deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Marks an open item as done, with an optional note; it stays on record. A closed item answers 409. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="obligationId">The item.</param>
    /// <param name="body">The optional "note" (at most 1000 characters); the body can be left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The completed item.</returns>
    [HttpPost("obligations/{obligationId:guid}/complete", Name = "contract-register.obligations.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractObligationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(Guid obligationId, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] ContractObligationCloseBody? body, CancellationToken cancellationToken)
    {
        var item = await mediator.Send(new CloseContractObligationCommand(obligationId, ContractObligationStatuses.Completed, body?.Note), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.obligation_completed", "Obligation completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Closes an open item that no longer applies (agreed with the counterparty), with an optional note; it stays on record. A
    /// closed item answers 409. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="obligationId">The item.</param>
    /// <param name="body">The optional "note" (at most 1000 characters); the body can be left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The waived item.</returns>
    [HttpPost("obligations/{obligationId:guid}/waive", Name = "contract-register.obligations.waive")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractObligationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Waive(Guid obligationId, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] ContractObligationCloseBody? body, CancellationToken cancellationToken)
    {
        var item = await mediator.Send(new CloseContractObligationCommand(obligationId, ContractObligationStatuses.Waived, body?.Note), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.obligation_waived", "Obligation waived", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    private async Task<IActionResult> IndexAsync(ContractObligationFilter filter, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListContractObligationsQuery(GridRequestReader.Read(Request.Query), filter), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("contract_register.messages.obligations_retrieved", "Obligations", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
