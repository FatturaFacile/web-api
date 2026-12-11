// <copyright file="ReturnsSupplierReturnsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Returns;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Returns.SupplierReturns;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The returns of goods to a supplier of the returns module (Laravel "SupplierReturnController"): draft, change, shipment, credit received, closing and cancellation.
/// Send an "Idempotency-Key" header on the changes to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ReturnsModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnsSupplierReturnsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the supplier returns as a grid page, the latest first.</summary>
    /// <param name="filters">The optional filters: status, supplier and search.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of supplier returns, or the distinct values of a column.</returns>
    [HttpGet("supplier-returns", Name = "returns.supplier-returns.index")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SupplierReturnDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] SupplierReturnFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Drafts a return of goods to a supplier.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier return with its lines.</returns>
    [HttpPost("supplier-returns", Name = "returns.supplier-returns.store")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierReturnDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSupplierReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierReturnPayload.NewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.supplier_return_saved", "The supplier return was saved.", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("returns.supplier-returns.show", new { id = created.Id, version = "1" }, ApiResponse.Success(created, message));
    }

    /// <summary>Gets a supplier return with its lines.</summary>
    /// <param name="id">The supplier return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier return with its lines.</returns>
    [HttpGet("supplier-returns/{id:guid}", Name = "returns.supplier-returns.show")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<SupplierReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var supplierReturn = await mediator.Send(new GetSupplierReturnQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(supplierReturn, message));
    }

    /// <summary>Changes a supplier return; the supplier, the warehouse, the credit and the lines change only while it is a draft.</summary>
    /// <param name="id">The supplier return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier return with its lines.</returns>
    [HttpPut("supplier-returns/{id:guid}", Name = "returns.supplier-returns.update")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSupplierReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierReturnPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var supplierReturn = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.supplier_return_saved", "The supplier return was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(supplierReturn, message));
    }

    /// <summary>Ships a draft supplier return: the goods leave the warehouse.</summary>
    /// <param name="id">The supplier return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier return with its lines.</returns>
    [HttpPost("supplier-returns/{id:guid}/ship", Name = "returns.supplier-returns.ship")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ship(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ShipSupplierReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierReturnPayload.ShipAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var supplierReturn = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.supplier_return_shipped", "The supplier return was shipped.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(supplierReturn, message));
    }

    /// <summary>Records the credit the supplier granted for a shipped return.</summary>
    /// <param name="id">The supplier return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier return with its lines.</returns>
    [HttpPost("supplier-returns/{id:guid}/credit", Name = "returns.supplier-returns.credit")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Credit(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreditSupplierReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierReturnPayload.CreditAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var supplierReturn = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.supplier_return_credited", "The credit of the supplier return was recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(supplierReturn, message));
    }

    /// <summary>Closes a shipped or credited supplier return; a closed return is final.</summary>
    /// <param name="id">The supplier return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier return with its lines.</returns>
    [HttpPost("supplier-returns/{id:guid}/close", Name = "returns.supplier-returns.close")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var supplierReturn = await mediator.Send(new CloseSupplierReturnCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.supplier_return_closed", "The supplier return was closed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(supplierReturn, message));
    }

    /// <summary>Cancels a draft supplier return; a cancelled return is final.</summary>
    /// <param name="id">The supplier return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supplier return with its lines.</returns>
    [HttpPost("supplier-returns/{id:guid}/cancel", Name = "returns.supplier-returns.cancel")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var supplierReturn = await mediator.Send(new CancelSupplierReturnCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.supplier_return_cancelled", "The supplier return was cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(supplierReturn, message));
    }

    private async Task<IActionResult> ListAsync(SupplierReturnFilterQuery filters, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSupplierReturnsQuery(GridRequestReader.Read(Request.Query), filters.Status, filters.SupplierId, filters.Search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("returns.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
