// <copyright file="TreasuryCashRegistersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.CashRegisters;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The cash registers of the company, module "treasury" (Laravel "CashRegisterController"): the list, the opening of a register, one
/// register, its movements, the receipts and payments posted on it, and the closing of its days.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/cash-registers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryCashRegistersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the cash registers, by code.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of cash registers, or the distinct values of a column.</returns>
    [HttpGet("", Name = "treasury.cash-registers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CashRegisterDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCashRegistersQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.cash_registers_retrieved", "Cash registers", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Opens a cash register: it opens active, with its cash at the opening balance. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The cash register.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the cash register.</returns>
    [HttpPost("", Name = "treasury.cash-registers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CashRegisterDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCashRegisterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CreateCashRegisterAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var register = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.cash_register_created", "Cash register created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(register, message));
    }

    /// <summary>Shows a cash register.</summary>
    /// <param name="id">The cash register.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cash register as it is now.</returns>
    [HttpGet("{id:guid}", Name = "treasury.cash-registers.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CashRegisterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var register = await mediator.Send(new GetCashRegisterQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.cash_register_retrieved", "Cash register", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(register, message));
    }

    /// <summary>Lists the movements of a cash register, the latest day first.</summary>
    /// <param name="id">The cash register.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of movements, or the distinct values of a column.</returns>
    [HttpGet("{id:guid}/movements", Name = "treasury.cash-registers.movements.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CashMovementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Movements(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCashMovementsQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.cash_movements_retrieved", "Cash movements", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Records a receipt or a payment: one journal entry between the ledger account of the register and the counter account, and the cash
    /// of the register moves. The client key makes a retry return the movement already recorded (200 instead of 201).
    /// </summary>
    /// <param name="id">The cash register.</param>
    /// <param name="body">The movement.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the movement, or 200 when the client key was recorded before.</returns>
    [HttpPost("{id:guid}/movements", Name = "treasury.cash-registers.movements.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CashMovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<CashMovementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreMovement(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PostCashMovementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CashMovementAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.cash_movement_posted", "Cash movement posted", cancellationToken).ConfigureAwait(false);
        return result.Created
            ? StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result.Movement, message))
            : Ok(ApiResponse.Success(result.Movement, message));
    }

    /// <summary>
    /// Closes a day of a cash register: the cash counted becomes the cash of the register, and the difference with the cash the books
    /// expect is posted on the account the banking preferences name. Days are closed in order, once.
    /// </summary>
    /// <param name="id">The cash register.</param>
    /// <param name="body">The closing.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the closing.</returns>
    [HttpPost("{id:guid}/close", Name = "treasury.cash-registers.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CashClosingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CloseCashRegisterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CloseCashRegisterAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var closing = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.cash_register_closed", "Cash register closed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(closing, message));
    }

    /// <summary>Lists the closings of a cash register, the latest day first.</summary>
    /// <param name="id">The cash register.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of closings, or the distinct values of a column.</returns>
    [HttpGet("{id:guid}/closings", Name = "treasury.cash-registers.closings")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CashClosingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Closings(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCashClosingsQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.cash_closings_retrieved", "Cash closings", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
