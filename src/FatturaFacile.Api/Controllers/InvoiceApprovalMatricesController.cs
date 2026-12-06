// <copyright file="InvoiceApprovalMatricesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The approval matrices of supplier invoices (Laravel "InvoiceApprovalController" matrices, module "ledger": the rules decide
/// who can release a payment, so they belong to the finance roles).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoice-approvals/matrices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoiceApprovalMatricesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "ledger";

    /// <summary>
    /// Lists the active approval matrices of supplier invoices with their levels (not paged).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrices.</returns>
    [HttpGet("", Name = "invoice-approvals.matrices.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InvoiceApprovalMatrixDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var matrices = await mediator.Send(new ListInvoiceApprovalMatricesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_approval_matrices_retrieved", "Invoice approval matrices retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(matrices, message));
    }

    /// <summary>
    /// Creates an approval matrix of supplier invoices. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The matrix fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created matrix.</returns>
    [HttpPost("", Name = "invoice-approvals.matrices.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceApprovalMatrixDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateInvoiceApprovalMatrixCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ApprovalMatrixPayload.Parse(body, procurement: false).EnsureInvoiceAsync(validator, cancellationToken).ConfigureAwait(false);
        var matrix = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_approval_matrix_created", "Invoice approval matrix created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(matrix, message));
    }

    /// <summary>
    /// Deactivates an approval matrix of supplier invoices (the row is kept, inactive).
    /// </summary>
    /// <param name="id">The matrix.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "invoice-approvals.matrices.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteInvoiceApprovalMatrixCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_approval_matrix_deactivated", "Matrix deactivated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
