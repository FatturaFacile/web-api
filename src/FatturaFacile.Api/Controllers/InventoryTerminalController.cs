// <copyright file="InventoryTerminalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Terminal;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The handheld barcode terminal of the active tenant (Laravel "WarehouseTerminalController", module "inventory"): goods receipts, picks,
/// transfers and stocktake counts scanned on a device. Each scan carries the device and its own id: a scan sent twice is applied once and
/// the second answer is the first one with "replayed" true.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/terminal")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryTerminalController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Scans a goods receipt: the goods enter the scanned bin and the lot is created when new. A GS1-128 code brings the lot and the
    /// expiry date with it. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The scan.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement, the item, the lot and the bin, and whether the answer is a replay.</returns>
    [HttpPost("receipt", Name = "inventory.terminal.receipt")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receipt([FromBody] JsonElement body, [FromServices] IValidator<ScanTerminalReceiptCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(TerminalPayload.Receipt(body, reader), validator, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Scans a pick: the scanned bin, item and lot must be the ones of the pick line, and the line is confirmed with the quantity.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The scan.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pick line, its status and the quantity picked, and whether the answer is a replay.</returns>
    [HttpPost("pick", Name = "inventory.terminal.pick")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pick([FromBody] JsonElement body, [FromServices] IValidator<ScanTerminalPickCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(TerminalPayload.Pick(body, reader), validator, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Scans a transfer: stock moves between two scanned bins, inside a warehouse or towards a transit area. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The scan.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement, and whether the answer is a replay.</returns>
    [HttpPost("transfer", Name = "inventory.terminal.transfer")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transfer([FromBody] JsonElement body, [FromServices] IValidator<ScanTerminalTransferCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(TerminalPayload.Transfer(body, reader), validator, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Scans a stocktake count: records the counted quantity on an open count session, adding a line for goods found where none were
    /// expected. A blind session answers without the difference. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The scan.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The count line and the difference, and whether the answer is a replay.</returns>
    [HttpPost("count", Name = "inventory.terminal.count")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Count([FromBody] JsonElement body, [FromServices] IValidator<ScanTerminalCountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(TerminalPayload.Count(body, reader), validator, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync(IReadOnlyDictionary<string, object?> result, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("inventory.terminal.scanned", "Scan applied successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
