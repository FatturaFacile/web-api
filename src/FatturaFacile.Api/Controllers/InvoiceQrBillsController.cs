// <copyright file="InvoiceQrBillsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.QrBills;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Swiss QR-bill of a sales invoice (Laravel "InvoiceQrBillController", module "invoicing"). The two older routes are
/// deprecated aliases.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/invoices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoiceQrBillsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>
    /// Gets the Swiss QR-bill of an invoice: payload, QR code images and the data of the payment slip.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the bill; 422 when the invoice cannot produce one.</returns>
    [HttpGet("{id:guid}/qr-bill", Name = "sales.invoices.qr-bill")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InvoiceQrBillSlipDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) => SlipAsync(id, cancellationToken);

    /// <summary>
    /// Deprecated alias of "GET {id}/qr-bill".
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the bill.</returns>
    [HttpPost("{id:guid}/generate-qr-bill", Name = "sales.invoices.generate-qr-bill")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceQrBillSlipDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Generate(Guid id, CancellationToken cancellationToken)
    {
        MarkDeprecated(id);
        return SlipAsync(id, cancellationToken);
    }

    /// <summary>
    /// Deprecated: downloads the QR code of the bill as an SVG file.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the SVG attachment.</returns>
    [HttpGet("{id:guid}/download-qr-bill", Name = "sales.invoices.download-qr-bill")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        MarkDeprecated(id);
        var bill = await mediator.Send(new GetInvoiceQrBillQuery(id), cancellationToken).ConfigureAwait(false);
        return File(Encoding.UTF8.GetBytes(bill.Svg), "image/svg+xml", bill.FileName);
    }

    private void MarkDeprecated(Guid id)
    {
        Response.Headers["X-Deprecated"] = "true";
        Response.Headers.Link = $"</api/v1/sales/invoices/{id}/qr-bill>; rel=\"successor-version\"";
    }

    private async Task<IActionResult> SlipAsync(Guid id, CancellationToken cancellationToken)
    {
        var bill = await mediator.Send(new GetInvoiceQrBillQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qr_bill.messages.retrieved", "Swiss QR-bill generated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(bill, message));
    }
}
