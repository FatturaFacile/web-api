// <copyright file="SbcDdtCommissionPortalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SalesBoundedContext;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BoundedContext.Commissions;
using FatturaFacile.Application.Sales.BoundedContext.DdtInvoices;
using FatturaFacile.Application.Sales.BoundedContext.PortalTransactions;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// DDT and invoices, agent commissions and portal transactions (Laravel "DdtCommissionPortalController"), module "sales_bounded_context". Every list uses the grid protocol and every record belongs to the active tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales-bounded-context")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SbcDdtCommissionPortalController(ISender mediator, ResourceMessages messages) : SbcControllerBase(mediator, messages)
{
    /// <summary>
    /// Lists the DDT, invoice or credit note records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("ddt-invoices", Name = "sales-bounded-context.ddt-invoices.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcDdtInvoiceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> DdtInvoicesIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcDdtInvoiceDto>("sbc_ddt_invoice", cancellationToken);

    /// <summary>
    /// Issues a DDT, a deferred summary invoice, a credit note or a debit note ("POST /api/v1/sales-bounded-context/ddt-invoices"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("ddt-invoices", Name = "sales-bounded-context.ddt-invoices.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcDdtInvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DdtInvoicesStore([FromBody] JsonElement body, [FromServices] IValidator<IssueDdtInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IssueDdtInvoicePayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_ddt_invoice", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the agent commission statement records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("commissions", Name = "sales-bounded-context.commissions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcCommissionStatementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> CommissionsIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcCommissionStatementDto>("sbc_commission", cancellationToken);

    /// <summary>
    /// Calculates an agent commission statement with Enasarco and FIRR ("POST /api/v1/sales-bounded-context/commissions"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("commissions", Name = "sales-bounded-context.commissions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcCommissionStatementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CommissionsStore([FromBody] JsonElement body, [FromServices] IValidator<CalculateCommissionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CalculateCommissionPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_commission", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the portal transaction records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("portal-transactions", Name = "sales-bounded-context.portal-transactions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcPortalTransactionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> PortalTransactionsIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcPortalTransactionDto>("sbc_portal_transaction", cancellationToken);

    /// <summary>
    /// Executes a self-service portal action ("POST /api/v1/sales-bounded-context/portal-transactions"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("portal-transactions", Name = "sales-bounded-context.portal-transactions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcPortalTransactionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PortalTransactionsStore([FromBody] JsonElement body, [FromServices] IValidator<ExecutePortalActionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ExecutePortalActionPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_portal_transaction", cancellationToken).ConfigureAwait(false);
    }
}
