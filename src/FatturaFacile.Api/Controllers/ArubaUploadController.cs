// <copyright file="ArubaUploadController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Sends the issued invoices of a company that works with Aruba.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/aruba/invoices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ArubaUploadController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>Sends an issued invoice to the SDI through Aruba. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="invoice">The issued invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{invoice:guid}/send", Name = "aruba.invoices.send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaTransmissionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Send(Guid invoice, CancellationToken cancellationToken)
    {
        var queue = ArubaPayload.StrictFlag(new QueryReader(Request.Query), "queue");
        var result = await mediator.Send(new SendArubaInvoiceCommand(invoice, queue), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.invoice_sent", "Invoice sent through Aruba.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
