// <copyright file="ProcurementContractsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The supplier contracts and framework agreements of the active tenant (Laravel "SupplierContractController" and
/// "FrameworkAgreementController", module "procurement"): the contracts, their agreed items, the live balance and the
/// call-off orders.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/contracts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementContractsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the contracts by end date (the "supplier_id" and "status" filters and the grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "procurement.contracts.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(ProcurementHttp.ReadContracts(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.contracts_retrieved", "Supplier contracts retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Registers a supplier contract (draft unless a status is sent). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The contract fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created contract.</returns>
    [HttpPost("", Name = "procurement.contracts.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierContractDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSupplierContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierContractPayload.Parse(body).EnsureCreateAsync(validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.contract_created", "Supplier contract created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.contracts.show", new { id = contract.Id, version = "1" }, ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Gets a supplier contract.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested contract.</returns>
    [HttpGet("{id:guid}", Name = "procurement.contracts.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<SupplierContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var contract = await mediator.Send(new GetSupplierContractQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.contract_retrieved", "Supplier contract retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Changes the fields that were sent of a contract that is not locked.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed contract.</returns>
    [HttpPut("{id:guid}", Name = "procurement.contracts.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSupplierContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierContractPayload.Parse(body).EnsureUpdateAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.contract_updated", "Supplier contract updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>
    /// Deletes a contract that is not locked (the record is kept as deleted).
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "procurement.contracts.destroy")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSupplierContractCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.contract_deleted", "Supplier contract deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Gets the live balance of a framework agreement: ceiling, minimum spend, ordered, received and invoiced amounts,
    /// the remaining ceiling, the shortfall to the minimum, the committed quantities per line and the alerts.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance.</returns>
    [HttpGet("{id:guid}/balance", Name = "procurement.contracts.balance")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<ContractBalanceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Balance(Guid id, CancellationToken cancellationToken)
    {
        var balance = await mediator.Send(new GetSupplierContractBalanceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.contract_balance_retrieved", "Supplier contract balance retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(balance, message));
    }

    /// <summary>
    /// Lists the items of a framework agreement by the start of their price validity (not paged).
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    [HttpGet("{id:guid}/lines", Name = "procurement.contracts.lines.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SupplierContractLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Lines(Guid id, CancellationToken cancellationToken)
    {
        var lines = await mediator.Send(new ListSupplierContractLinesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.contract_lines_retrieved", "Supplier contract lines retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lines, message));
    }

    /// <summary>
    /// Adds an agreed price with its validity (within the agreement period) and an optional committed quantity. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The line fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created line.</returns>
    [HttpPost("{id:guid}/lines", Name = "procurement.contracts.lines.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierContractLineDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreLine(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddSupplierContractLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierContractLinePayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var line = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.contract_line_created", "Supplier contract line created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(line, message));
    }

    /// <summary>
    /// Places a call-off order on an active agreement: each line takes the agreed price valid on the order date and cannot
    /// exceed the remaining quantity of the item or the remaining amount of the agreement. The order is a draft blanket
    /// release. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The call-off fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The call-off order.</returns>
    [HttpPost("{id:guid}/call-offs", Name = "procurement.contracts.call-offs.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CallOffOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreCallOff(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateContractCallOffCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractCallOffPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var order = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.contract_call_off_created", "Call-off order created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(order, message));
    }
}
