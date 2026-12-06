// <copyright file="ProcurementDocumentFlowController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.DocumentFlow;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The document flow of the procurement module (Laravel "DocumentFlowController"): the chain of documents around one document.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/document-flow")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementDocumentFlowController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reads the flow of a document: requisition, request for quotation, framework agreement, order, receipts, invoices with
    /// their matching run, returns and credit notes, plus the quantities. The type is one of requisition, rfq, purchase_order,
    /// goods_receipt, supplier_invoice or purchase_return.
    /// </summary>
    /// <param name="type">The type of the document.</param>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nodes, the edges and the quantities.</returns>
    [HttpGet("{type}/{id:guid}", Name = "procurement.document-flow.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<DocumentFlowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show(string type, Guid id, CancellationToken cancellationToken)
    {
        var flow = await mediator.Send(new GetDocumentFlowQuery(type, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.document_flow_retrieved", "Document flow retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(flow, message));
    }
}
