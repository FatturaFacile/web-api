// <copyright file="LedgerSubledgersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Subledgers;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The customer and supplier subledgers (Laravel "SubledgerController", module "ledger"): the open items the journal posted, by due
/// date. Both calls need the read level of the module.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/subledgers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerSubledgersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 50;

    /// <summary>
    /// Lists the open items of the customer subledger by due date ("customer_id", "status", grid protocol, "per_page" default 50).
    /// </summary>
    /// <param name="customerId">The customer filter.</param>
    /// <param name="status">The status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("customers", Name = "general-ledger.subledgers.customers")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomerSubledgerItemDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Customers(
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery(Name = "status")] string? status,
        CancellationToken cancellationToken)
    {
        var query = new ListCustomerSubledgerQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), QueryGuids.Read(customerId), status);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("general_ledger.messages.customer_subledger_retrieved", "Customer subledger retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Lists the open items of the supplier subledger by due date ("supplier_id", "status", grid protocol, "per_page" default 50).
    /// </summary>
    /// <param name="supplierId">The supplier filter.</param>
    /// <param name="status">The status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("suppliers", Name = "general-ledger.subledgers.suppliers")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SupplierSubledgerItemDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Suppliers(
        [FromQuery(Name = "supplier_id")] string? supplierId,
        [FromQuery(Name = "status")] string? status,
        CancellationToken cancellationToken)
    {
        var query = new ListSupplierSubledgerQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), QueryGuids.Read(supplierId), status);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("general_ledger.messages.supplier_subledger_retrieved", "Supplier subledger retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
