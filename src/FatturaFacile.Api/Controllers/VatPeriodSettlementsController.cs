// <copyright file="VatPeriodSettlementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Application.Ledger.VatPeriods;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The VAT period settlements under "/vat/settlements" (Laravel "VatPeriodSettlementController", module "ledger"): the preview of a
/// period, the lock of its figures and the PDF and XML exports. They are distinct from the "tax-settlements" of the ledger, which
/// calculate, post and pay the settlement; a locked period links to the tax settlement of the same period when there is one. Every
/// call needs the owner, admin or accountant role of the tenant (403 otherwise); reads need the read level of the module, changes
/// the write level. Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.VatRoute + "/settlements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class VatPeriodSettlementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the locked periods, latest first (without their calculation).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The periods.</returns>
    [HttpGet(Name = "vat.settlements.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VatPeriodSettlementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var periods = await mediator.Send(new ListVatPeriodSettlementsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(periods));
    }

    /// <summary>
    /// Calculates a period and locks its figures.
    /// </summary>
    /// <param name="body">The "period_type", "year" and "period".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The locked period with its calculation.</returns>
    [HttpPost(Name = "vat.settlements.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatPeriodSettlementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<LockVatPeriodSettlementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await VatPeriodSettlementPayload.Parse(body).ToLockAsync(validator, cancellationToken).ConfigureAwait(false);
        var period = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.vat_period_settlement_locked", "VAT period locked successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(period, message));
    }

    /// <summary>
    /// Calculates a period without storing anything.
    /// </summary>
    /// <param name="body">The "period_type", "year" and "period".</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calculation of the period.</returns>
    [HttpPost("preview", Name = "vat.settlements.preview")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewVatPeriodSettlementQuery> validator, CancellationToken cancellationToken)
    {
        var query = await VatPeriodSettlementPayload.Parse(body).ToPreviewAsync(validator, cancellationToken).ConfigureAwait(false);
        var calculation = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(calculation));
    }

    /// <summary>
    /// Shows a locked period with its calculation.
    /// </summary>
    /// <param name="id">The period settlement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The period.</returns>
    [HttpGet("{id:guid}", Name = "vat.settlements.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<VatPeriodSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var period = await mediator.Send(new GetVatPeriodSettlementQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(period));
    }

    /// <summary>
    /// Downloads a locked period as a PDF file.
    /// </summary>
    /// <param name="id">The period settlement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("{id:guid}/export-pdf", Name = "vat.settlements.export-pdf")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportPdf(Guid id, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new ExportVatPeriodSettlementPdfQuery(id), cancellationToken).ConfigureAwait(false));

    /// <summary>
    /// Downloads a locked period as an XML file.
    /// </summary>
    /// <param name="id">The period settlement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file.</returns>
    [HttpGet("{id:guid}/export-xml", Name = "vat.settlements.export-xml")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportXml(Guid id, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new ExportVatPeriodSettlementXmlQuery(id), cancellationToken).ConfigureAwait(false));

    private FileContentResult Download(LedgerExportFile file)
    {
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
