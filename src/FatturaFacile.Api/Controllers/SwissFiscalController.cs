// <copyright file="SwissFiscalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SwissFiscal;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissFiscal;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Swiss fiscal documents (Laravel "SwissFiscalController", module "swiss_fiscal"): VAT rates, QR-bills, country fiscal
/// documents and camt.054 notifications.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/swiss-fiscal")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SwissFiscalController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "swiss_fiscal";

    /// <summary>
    /// Lists the Swiss VAT rates.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the rates.</returns>
    [HttpGet("vat-rates", Name = "swiss-fiscal.vat-rates")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SwissVatRateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> VatRates(CancellationToken cancellationToken)
    {
        var rates = await mediator.Send(new ListSwissVatRatesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_fiscal.messages.vat_rates", "Swiss VAT rates retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rates, message));
    }

    /// <summary>
    /// Generates a Swiss QR-bill: the PDF payment slip, or its data when "format" is "json".
    /// </summary>
    /// <param name="body">The fields of the slip.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the PDF attachment or the data.</returns>
    [HttpPost("qr-bills", Name = "swiss-fiscal.qr-bills")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QrBillDocument>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QrBill([FromBody] JsonElement body, [FromServices] IValidator<GenerateQrBillCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QrBillPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var document = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        if (!document.Pdf.IsEmpty)
        {
            return File(document.Pdf.ToArray(), "application/pdf", document.FileName);
        }

        var message = await messages.TranslateAsync("swiss_fiscal.messages.qr_bill_generated", "QR-bill generated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(document, message));
    }

    /// <summary>
    /// Generates the fiscal document of an invoice.
    /// </summary>
    /// <param name="body">The "country" and the "invoice_id".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the XML attachment.</returns>
    [HttpPost("fiscal-documents", Name = "swiss-fiscal.fiscal-documents")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FiscalDocument([FromBody] JsonElement body, [FromServices] IValidator<GenerateFiscalDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateFiscalDocumentCommand(reader.ReadString(body, "country").Value, reader.ReadGuid(body, "invoice_id").Value);
        command = await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
        var file = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return File(Encoding.UTF8.GetBytes(file.Xml), "application/xml", file.FileName);
    }

    /// <summary>
    /// Reads the entries of a camt.054 notification sent as XML text.
    /// </summary>
    /// <param name="body">The "xml" field.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the entries.</returns>
    [HttpPost("camt054", Name = "swiss-fiscal.camt054")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<Camt054EntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Camt054([FromBody] JsonElement body, [FromServices] IValidator<ParseCamt054Command> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(new ParseCamt054Command(reader.ReadString(body, "xml").Value), validator, cancellationToken).ConfigureAwait(false);
        var entries = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_fiscal.messages.camt054_parsed", "Notification read", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(entries, message));
    }
}
