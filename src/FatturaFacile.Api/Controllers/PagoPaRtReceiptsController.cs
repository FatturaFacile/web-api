// <copyright file="PagoPaRtReceiptsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PagoPa;
using FatturaFacile.Api.PagoPaEbillHub;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The telematic receipts (RT) of PagoPA (Laravel "ReceiptAndFlowController", module "pagopa_ebill").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal/pagopa/rt-receipts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PagoPaRtReceiptsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = EbillHubBillersController.Module;

    /// <summary>Lists the telematic receipts, newest payment first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "pagopa.rt-receipts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PagoPaRtReceiptDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPagoPaRtReceiptsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "pagopa.message.rt_receipts_listed", "Receipts retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Takes in a receipt sent as XML or JSON, in the "payload" field or in the "file" of a multipart form: the payment is applied to
    /// the debt position, or installment, that carries its payment identifier. A receipt that was taken in before is returned as it is.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "pagopa.rt-receipts.ingest")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaRtReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ingest([FromServices] IValidator<IngestPagoPaRtReceiptCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PagoPaPayload.IngestAsync(Request, (config, format, payload) => new IngestPagoPaRtReceiptCommand(config, format, payload), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.rt_receipt_ingested", "Receipt taken in.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
