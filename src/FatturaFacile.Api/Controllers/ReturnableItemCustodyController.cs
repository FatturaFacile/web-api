// <copyright file="ReturnableItemCustodyController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ReturnableItems;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Movements, balances, statements and deposits, module "rti". Send an "Idempotency-Key" header with movements.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rti")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnableItemCustodyController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = ReturnableItemsController.Module;
    private const string PartyRoute = "statements/{counterpartyType:regex(^(customer|supplier|carrier)$)}/{counterpartyId:guid}";

    /// <summary>The movements.</summary>
    /// <param name="movementType">Movement type filter.</param>
    /// <param name="typeId">Container type filter.</param>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Counterparty contact identifier.</param>
    /// <param name="unitId">Serialized unit filter.</param>
    /// <param name="openOnly">Only the rows still open.</param>
    /// <param name="from">Earliest date included.</param>
    /// <param name="to">Latest date included.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One parameter per query string filter.")]
    [HttpGet("movements", Name = "rti.movements.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Movements(
        [FromQuery(Name = "movement_type")] string? movementType,
        [FromQuery(Name = "rti_container_type_id")] Guid? typeId,
        [FromQuery(Name = "counterparty_type")] string? counterpartyType,
        [FromQuery(Name = "counterparty_id")] Guid? counterpartyId,
        [FromQuery(Name = "rti_serialized_unit_id")] Guid? unitId,
        [FromQuery(Name = "open_only")] bool? openOnly,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiMovementsQuery(movementType, typeId, counterpartyType, counterpartyId, unitId, openOnly, from, to, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>One movement.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("movements/{id:guid}", Name = "rti.movements.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Movement(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiMovementQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Dispatches containers.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("movements/dispatch", Name = "rti.movements.dispatch")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Dispatch([FromBody] RtiMovementInput input, CancellationToken cancellationToken) =>
        await CreatedAsync(await mediator.Send(new DispatchRtiCommand(input), cancellationToken).ConfigureAwait(false), "dispatched", cancellationToken).ConfigureAwait(false);

    /// <summary>Takes containers back.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("movements/return", Name = "rti.movements.return")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Receive([FromBody] RtiMovementInput input, CancellationToken cancellationToken) =>
        await CreatedAsync(await mediator.Send(new ReturnRtiCommand(input), cancellationToken).ConfigureAwait(false), "returned", cancellationToken).ConfigureAwait(false);

    /// <summary>Moves containers between warehouses.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("movements/transfer", Name = "rti.movements.transfer")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Transfer([FromBody] RtiMovementInput input, CancellationToken cancellationToken) =>
        await CreatedAsync(await mediator.Send(new TransferRtiCommand(input), cancellationToken).ConfigureAwait(false), "transferred", cancellationToken).ConfigureAwait(false);

    /// <summary>Reconciles a pool balance.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("movements/adjust", Name = "rti.movements.adjust")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Adjust([FromBody] RtiAdjustInput input, CancellationToken cancellationToken) =>
        await CreatedAsync(await mediator.Send(new AdjustRtiPoolCommand(input), cancellationToken).ConfigureAwait(false), "adjusted", cancellationToken).ConfigureAwait(false);

    /// <summary>Declares containers lost.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("movements/lost", Name = "rti.movements.lost")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Lost([FromBody] RtiMovementInput input, CancellationToken cancellationToken) =>
        await CreatedAsync(await mediator.Send(new DeclareRtiLostCommand(input), cancellationToken).ConfigureAwait(false), "buyout_prepared", cancellationToken).ConfigureAwait(false);

    /// <summary>The custody balances.</summary>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Counterparty contact identifier.</param>
    /// <param name="typeId">Container type filter.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("balances", Name = "rti.balances.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Balances(
        [FromQuery(Name = "counterparty_type")] string? counterpartyType,
        [FromQuery(Name = "counterparty_id")] Guid? counterpartyId,
        [FromQuery(Name = "rti_container_type_id")] Guid? typeId,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiBalancesQuery(counterpartyType, counterpartyId, typeId, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>The statement of a counterparty; "format=pdf" downloads it.</summary>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Counterparty contact identifier.</param>
    /// <param name="format">"pdf" downloads the statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet(PartyRoute, Name = "rti.statements.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Statement(string counterpartyType, Guid counterpartyId, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        var asPdf = string.Equals(format, "pdf", StringComparison.OrdinalIgnoreCase);
        var result = await mediator.Send(new GetRtiStatementQuery(counterpartyType, counterpartyId, asPdf), cancellationToken).ConfigureAwait(false);
        return result.Pdf is { } pdf
            ? File(pdf.ToArray(), "application/pdf", "rti-statement.pdf")
            : Ok(ApiResponse.Success(result.Statement));
    }

    /// <summary>Sends the statement with its portal link.</summary>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Counterparty contact identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPost(PartyRoute + "/send", Name = "rti.statements.send")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Send(string counterpartyType, Guid counterpartyId, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SendRtiStatementCommand(counterpartyType, counterpartyId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("RTI.MSG." + (data.Sent ? "statement_sent" : "loaded"), "Operation successful", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    /// <summary>The deposit ledger.</summary>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Counterparty contact identifier.</param>
    /// <param name="entryType">Deposit entry kind: charge, refund or forfeit.</param>
    /// <param name="typeId">Container type filter.</param>
    /// <param name="from">Earliest date included.</param>
    /// <param name="to">Latest date included.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One parameter per query string filter.")]
    [HttpGet("deposits", Name = "rti.deposits.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Deposits(
        [FromQuery(Name = "counterparty_type")] string? counterpartyType,
        [FromQuery(Name = "counterparty_id")] Guid? counterpartyId,
        [FromQuery(Name = "entry_type")] string? entryType,
        [FromQuery(Name = "rti_container_type_id")] Guid? typeId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiDepositsQuery(counterpartyType, counterpartyId, entryType, typeId, from, to, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>The open deposits.</summary>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Counterparty contact identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpGet("deposits/balances", Name = "rti.deposits.balances")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> DepositBalances(
        [FromQuery(Name = "counterparty_type")] string? counterpartyType,
        [FromQuery(Name = "counterparty_id")] Guid? counterpartyId,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiDepositBalancesQuery(counterpartyType, counterpartyId), cancellationToken).ConfigureAwait(false)));

    private async Task<IActionResult> CreatedAsync<T>(T data, string key, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, ApiResponse.Success(data, await messages.TranslateAsync("RTI.MSG." + key, "Operation successful", cancellationToken).ConfigureAwait(false)));
}
