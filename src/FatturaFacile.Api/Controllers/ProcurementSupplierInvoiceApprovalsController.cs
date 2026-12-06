// <copyright file="ProcurementSupplierInvoiceApprovalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.SupplierInvoiceApprovals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The approval of supplier invoices from the procurement module (Laravel "SupplierInvoiceApprovalController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/supplier-invoices/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementSupplierInvoiceApprovalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the approval of a supplier invoice: the status and the steps of its plan.
    /// </summary>
    /// <param name="id">The supplier invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approval.</returns>
    [HttpGet("approval", Name = "procurement.supplier-invoices.approval")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<SupplierInvoiceApprovalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approval(Guid id, CancellationToken cancellationToken)
    {
        var approval = await mediator.Send(new GetSupplierInvoiceApprovalQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_invoice_approval_retrieved", "Supplier invoice approval retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(approval, message));
    }

    /// <summary>
    /// Submits a supplier invoice for approval. The body is optional. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The supplier invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional JSON body.</param>
    /// <returns>The approval.</returns>
    [HttpPost("submit-approval", Name = "procurement.supplier-invoices.submit-approval")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierInvoiceApprovalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitApproval(Guid id, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var command = await SupplierInvoiceApprovalPayload.Parse(body).EnsureAsync(id, cancellationToken).ConfigureAwait(false);
        var approval = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_invoice_approval_submitted", "Supplier invoice submitted for approval successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(approval, message));
    }
}
