// <copyright file="ToolBillingController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Tools;
using FatturaFacile.Application.Tools.Billing;
using FatturaFacile.Application.Tools.Documents;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The QR invoice and the quote of the "Tools" section: drafts outside accounting. Requests to calculate and print hold
/// personal details and are kept out of the idempotency store.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ToolsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ToolBillingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string PdfType = "application/pdf";

    /// <summary>Gets the company as the sender of a new document.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sender.</returns>
    [HttpGet("sender", Name = "tools.sender.show")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<ToolSenderDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Sender(CancellationToken cancellationToken)
    {
        var sender = await mediator.Send(new GetToolSenderQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.sender_loaded", "Sender loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sender, message));
    }

    /// <summary>Lists the saved invoices with the next number and the money awaited.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    [HttpGet("qr-invoice/overview", Name = "tools.qr-invoice.overview")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<BillingOverviewDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> InvoiceOverview(CancellationToken cancellationToken) => OverviewAsync(ToolIds.QrInvoice, cancellationToken);

    /// <summary>Lists the saved quotes with the next number and the money awaited.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    [HttpGet("quote/overview", Name = "tools.quote.overview")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<BillingOverviewDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> QuoteOverview(CancellationToken cancellationToken) => OverviewAsync(ToolIds.Quote, cancellationToken);

    /// <summary>Calculates and checks an invoice.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amounts, the reference and what is missing or wrong.</returns>
    [HttpPost("qr-invoice/calculate", Name = "tools.qr-invoice.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<ApiResponse<BillingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> CalculateInvoice([FromBody] BillingInput input, CancellationToken cancellationToken) =>
        CalculateAsync(ToolIds.QrInvoice, input, cancellationToken);

    /// <summary>Calculates and checks a quote.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amounts and what is missing or wrong.</returns>
    [HttpPost("quote/calculate", Name = "tools.quote.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<ApiResponse<BillingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> CalculateQuote([FromBody] BillingInput input, CancellationToken cancellationToken) =>
        CalculateAsync(ToolIds.Quote, input, cancellationToken);

    /// <summary>Prints an invoice.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("qr-invoice/pdf", Name = "tools.qr-invoice.pdf")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, PdfType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> InvoicePdf([FromBody] BillingInput input, CancellationToken cancellationToken) =>
        PrintAsync(ToolIds.QrInvoice, input, cancellationToken);

    /// <summary>Prints a quote.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("quote/pdf", Name = "tools.quote.pdf")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, PdfType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> QuotePdf([FromBody] BillingInput input, CancellationToken cancellationToken) =>
        PrintAsync(ToolIds.Quote, input, cancellationToken);

    /// <summary>Makes an invoice of a saved quote and marks the quote as accepted.</summary>
    /// <param name="id">The draft of the quote.</param>
    /// <param name="input">The date of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft of the invoice; the same one when asked again.</returns>
    [HttpPost("quote/documents/{id:guid}/invoice", Name = "tools.quote.invoice")]
    [ModuleAccess(ToolsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ToolDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> CreateInvoice(Guid id, [FromBody] CreateInvoiceFromQuoteInput input, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new CreateInvoiceFromQuoteCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.document_created", "Draft created.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }

    private async Task<IActionResult> OverviewAsync(string tool, CancellationToken cancellationToken)
    {
        var overview = await mediator.Send(new GetBillingOverviewQuery(tool), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.documents_listed", "Drafts loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(overview, message));
    }

    private async Task<IActionResult> CalculateAsync(string tool, BillingInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CalculateBillingQuery(tool, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.calculated", "Calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> PrintAsync(string tool, BillingInput input, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportBillingQuery(tool, input), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
