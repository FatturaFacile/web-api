// <copyright file="PagoPaReconciliationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PagoPa;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The reconciliation of the payments of PagoPA (Laravel "ReconciliationBoardController" and "ReceiptAndFlowController@manual").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal/pagopa/reconciliation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PagoPaReconciliationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = EbillHubBillersController.Module;

    /// <summary>Lists what is still open: unpaid positions, receipts and flows that are not reconciled, and bank credits no flow is matched with.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("board", Name = "pagopa.reconciliation.board")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PagoPaBoardDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Board(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPagoPaReconciliationBoardQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.board_loaded", "Reconciliation board retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Reconciles the flow named in fdr_flow_id with a bank credit (bank_statement_line_id, or the credit of the same amount when not
    /// given). Without a flow the answer is 404. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("manual", Name = "pagopa.reconciliation.manual")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaFdrFlowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Manual([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var command = PagoPaPayload.Reconcile(flowId: null, body, namedInBody: true);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.fdr_flow_reconciled", "Flow of the settlement reconciled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
