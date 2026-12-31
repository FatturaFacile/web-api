// <copyright file="ToolQrController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Tools;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Tools.PaymentSlip;
using FatturaFacile.Application.Tools.QrGenerator;
using FatturaFacile.Application.Tools.VcardQr;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The QR utilities of the "Tools" section. They are stateless, and their requests are kept out of the idempotency store
/// because they hold network passwords and personal details.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ToolsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ToolQrController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string PdfType = "application/pdf";

    /// <summary>Builds the content of a QR code.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, or what is missing or wrong.</returns>
    [HttpPost("qr-generator/calculate", Name = "tools.qr-generator.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<ApiResponse<QrContentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> QrContent([FromBody] QrContentInput input, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new CalculateQrContentQuery(input), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Builds the vCard of a business card.</summary>
    /// <param name="input">The card.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The vCard, or what is missing or wrong.</returns>
    [HttpPost("vcard-qr/calculate", Name = "tools.vcard-qr.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<ApiResponse<VcardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Vcard([FromBody] VcardInput input, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new CalculateVcardQuery(input), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Prints business cards.</summary>
    /// <param name="input">The card and how to print it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("vcard-qr/pdf", Name = "tools.vcard-qr.pdf")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, PdfType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> VcardPdf([FromBody] VcardPdfInput input, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportVcardPdfQuery(input), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Checks a Swiss QR payment slip.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reference and the QR content, or what is missing or wrong.</returns>
    [HttpPost("qr-payment-slip/calculate", Name = "tools.qr-payment-slip.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<ApiResponse<PaymentSlipDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> PaymentSlip([FromBody] PaymentSlipInput input, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new CalculatePaymentSlipQuery(input), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Prints a Swiss QR payment slip.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("qr-payment-slip/pdf", Name = "tools.qr-payment-slip.pdf")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, PdfType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> PaymentSlipPdf([FromBody] PaymentSlipInput input, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportPaymentSlipQuery(input), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> CalculatedAsync<T>(T result, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("tools.messages.calculated", "Calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
