// <copyright file="ProcurementSuppliersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The supplier master data of the active tenant (Laravel "SupplierController", module "procurement"): the list with the grid
/// protocol, registration, update and soft deletion.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/suppliers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementSuppliersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the suppliers (search, approved vendor list and category filters, "sort" key and grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "procurement.suppliers.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(ProcurementHttp.ReadSuppliers(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.suppliers_retrieved", "Suppliers retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Registers a supplier. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The supplier fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created supplier.</returns>
    [HttpPost("", Name = "procurement.suppliers.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSupplierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierPayload.Parse(body).EnsureCreateAsync(validator, cancellationToken).ConfigureAwait(false);
        var supplier = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_created", "Supplier created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.suppliers.show", new { id = supplier.Id, version = "1" }, ApiResponse.Success(supplier, message));
    }

    /// <summary>
    /// Gets a supplier with its category.
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested supplier.</returns>
    [HttpGet("{id:guid}", Name = "procurement.suppliers.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<SupplierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var supplier = await mediator.Send(new GetSupplierQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_retrieved", "Supplier retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(supplier, message));
    }

    /// <summary>
    /// Changes the fields that were sent of a supplier that is not locked. Suspending or blocking it cancels its open purchase orders.
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed supplier.</returns>
    [HttpPut("{id:guid}", Name = "procurement.suppliers.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSupplierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierPayload.Parse(body).EnsureUpdateAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var supplier = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_updated", "Supplier updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(supplier, message));
    }

    /// <summary>
    /// Deletes a supplier that is not locked (the record is kept as deleted).
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "procurement.suppliers.destroy")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSupplierCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_deleted", "Supplier deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
