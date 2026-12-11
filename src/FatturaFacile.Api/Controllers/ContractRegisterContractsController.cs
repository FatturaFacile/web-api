// <copyright file="ContractRegisterContractsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ContractRegister;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.ContractRegister.Contracts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The contracts of the contract register, module "contracts" (Laravel "ContractRegisterController" and "ContractLifecycleController"): the
/// list and the creation, one contract with its renewal and notice terms, the renewal, the notice given and the lifecycle with its
/// history. The contract kind is "customer" (a service contract) or "supplier" (a framework agreement); only supplier contracts exist
/// in this API, a customer contract answers 404.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-register")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractRegisterContractsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    private const string KindConstraint = "{kind:" + ContractKinds.RoutePattern + "}";

    /// <summary>Lists the contracts of the register, soonest end date first.</summary>
    /// <param name="kind">The kind to keep: customer (an empty list) or supplier.</param>
    /// <param name="status">The stored status to keep.</param>
    /// <param name="expiringWithinDays">Keeps the contracts that end within this many days; a value that is not a number keeps everything.</param>
    /// <param name="search">A text found in the number or in the title.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of contracts, or the distinct values of a column.</returns>
    [HttpGet("", Name = "contract-register.contracts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RegisterContractDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "kind")] string? kind,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "expiring_within_days")] string? expiringWithinDays,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        int? days = int.TryParse(expiringWithinDays, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
        var result = await mediator.Send(new ListRegisterContractsQuery(GridRequestReader.Read(Request.Query), kind, status, days, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("contract_register.messages.contracts_retrieved", "Contracts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a contract with its renewal and notice terms; the notice deadline is the end date minus the notice period. A customer
    /// contract answers 404. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The kind, the counterparty, the number, the title, the period, the value and the terms.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the contract.</returns>
    [HttpPost("", Name = "contract-register.contracts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RegisterContractDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRegisterContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractRegisterPayload.CreateContractAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.contract_created", "Contract created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(contract, message));
    }

    /// <summary>Shows a contract of the register.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract as the register shows it.</returns>
    [HttpGet(KindConstraint + "/{id:guid}", Name = "contract-register.contracts.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RegisterContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(string kind, Guid id, CancellationToken cancellationToken)
    {
        var contract = await mediator.Send(new GetRegisterContractQuery(kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.contract_retrieved", "Contract", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Changes the renewal and notice terms of a contract; a term that is not sent stays as it is and the notice deadline follows. Send
    /// an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The terms to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract as the register shows it.</returns>
    [HttpPut(KindConstraint + "/{id:guid}/terms", Name = "contract-register.contracts.terms")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RegisterContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Terms(string kind, Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRegisterContractTermsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractRegisterPayload.UpdateTermsAsync(kind, id, body, validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.terms_updated", "Terms updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Extends a contract by its renewal term or up to the given "new_end_date"; the renewal is recorded and the notice given is cleared.
    /// A draft, review or terminated contract, a missing term and a date that is not later than the current end answer 409. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The optional "new_end_date"; the body can be left out.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract as the register shows it, renewed.</returns>
    [HttpPost(KindConstraint + "/{id:guid}/renew", Name = "contract-register.contracts.renew")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RegisterContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Renew(string kind, Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RenewRegisterContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractRegisterPayload.RenewAsync(kind, id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.contract_renewed", "Contract renewed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Records that notice was given, which stops the automatic renewal. The day defaults to now and is never in the future. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The optional "notice_given_at"; the body can be left out.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract as the register shows it.</returns>
    [HttpPost(KindConstraint + "/{id:guid}/notice", Name = "contract-register.contracts.notice")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RegisterContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Notice(string kind, Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<GiveRegisterContractNoticeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractRegisterPayload.NoticeAsync(kind, id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.notice_recorded", "Notice recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Moves a contract along its lifecycle (draft, review, active, renewal, expired, terminated); every change is kept in the history.
    /// Terminating is final, needs a "reason" and is reserved to owners, administrators, accountants and the procurement manager (403
    /// otherwise). A contract locked by an approval workflow and a move the lifecycle does not allow answer 409. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The "status" to move to and the optional "reason".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract as the register shows it.</returns>
    [HttpPost(KindConstraint + "/{id:guid}/transition", Name = "contract-register.contracts.transition")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RegisterContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transition(string kind, Guid id, [FromBody] JsonElement body, [FromServices] IValidator<TransitionRegisterContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractRegisterPayload.TransitionAsync(kind, id, body, validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.status_changed", "Contract status changed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>Lists every status change of a contract, newest first.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status changes.</returns>
    [HttpGet(KindConstraint + "/{id:guid}/history", Name = "contract-register.contracts.history")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractStatusChangeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> History(string kind, Guid id, CancellationToken cancellationToken)
    {
        var changes = await mediator.Send(new ListRegisterContractHistoryQuery(kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.history_retrieved", "Contract history", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(changes, message));
    }
}
