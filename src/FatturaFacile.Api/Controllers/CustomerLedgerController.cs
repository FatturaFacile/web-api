// <copyright file="CustomerLedgerController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Items;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The customer ledger: the entries and their aging (module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/customer-ledger/{customerId:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomerLedgerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The default page size of the ledger.
    /// </summary>
    public const int DefaultPerPage = 50;

    /// <summary>
    /// Lists the ledger entries of a customer.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of entries.</returns>
    [HttpGet("statement", Name = "invoicing.customer-ledger.statement")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomerLedgerEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Statement(Guid customerId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCustomerLedgerEntriesQuery(customerId, GridRequestReader.Read(Request.Query, DefaultPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("receivables.messages.listed", "Receivables retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Shows the aging of the invoices of a customer ledger.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The aging buckets.</returns>
    [HttpGet("aging", Name = "invoicing.customer-ledger.aging")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<CustomerLedgerAgingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Aging(Guid customerId, CancellationToken cancellationToken)
    {
        var aging = await mediator.Send(new GetCustomerLedgerAgingQuery(customerId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(aging, message));
    }
}
