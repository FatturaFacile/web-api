// <copyright file="LedgerTaxSettlementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The VAT settlements of the general ledger (Laravel "TaxSettlementController", module "ledger"): listing, calculation, posting,
/// payment and the exports (F24, LIPE, Swiss statement and ESTV XML). Every call needs the owner, admin or accountant role of the
/// tenant (403 otherwise); reads need the read level of the module, changes the write level. Send an "Idempotency-Key" header to make
/// retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/tax-settlements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerTaxSettlementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 50;

    /// <summary>
    /// Lists the settlements, latest period first ("status", "year", grid protocol, "per_page" default 50).
    /// </summary>
    /// <param name="status">The status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "general-ledger.tax-settlements.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VatSettlementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var parsedYear = reader.ReadInt("year");
        reader.ThrowIfInvalid();
        var query = new ListTaxSettlementsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), string.IsNullOrWhiteSpace(status) ? null : status.Trim(), parsedYear);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("general_ledger.messages.tax_settlements_retrieved", "VAT settlements retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Calculates (or calculates again) the settlement of a fiscal period, or of a year and a period number.
    /// </summary>
    /// <param name="body">The period.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement.</returns>
    [HttpPost("calculate", Name = "general-ledger.tax-settlements.calculate")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Calculate([FromBody] JsonElement body, [FromServices] IValidator<CalculateTaxSettlementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CalculateTaxSettlementPayload.Parse(body).ToCommandAsync(validator, cancellationToken).ConfigureAwait(false);
        var settlement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.tax_settlement_calculated", "VAT settlement calculated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settlement, message));
    }

    /// <summary>
    /// Shows a settlement.
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement.</returns>
    [HttpGet("{id:guid}", Name = "general-ledger.tax-settlements.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<VatSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var settlement = await mediator.Send(new GetTaxSettlementQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settlement));
    }

    /// <summary>
    /// Gets the F24 payment data of a settlement.
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The F24 data.</returns>
    [HttpGet("{id:guid}/f24", Name = "general-ledger.tax-settlements.f24")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<TaxSettlementF24Dto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> F24(Guid id, CancellationToken cancellationToken)
    {
        var f24 = await mediator.Send(new ExportTaxSettlementF24Query(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(f24));
    }

    /// <summary>
    /// Downloads the LIPE communication of a settlement as an XML file.
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file.</returns>
    [HttpGet("{id:guid}/lipe", Name = "general-ledger.tax-settlements.lipe")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lipe(Guid id, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new ExportTaxSettlementLipeQuery(id), cancellationToken).ConfigureAwait(false));

    /// <summary>
    /// Marks a posted settlement as paid on the "payment_date" (required); with a "bank_account_id" the payment entry is posted.
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="body">The payment.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement.</returns>
    [HttpPost("{id:guid}/pay", Name = "general-ledger.tax-settlements.pay")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VatSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pay(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<PayTaxSettlementCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await PayTaxSettlementPayload.Parse(JsonBody.OrEmpty(body)).ToCommandAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var settlement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.tax_settlement_paid", "VAT settlement marked as paid", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settlement, message));
    }

    /// <summary>
    /// Posts the settlement entry of a calculated settlement and returns the journal.
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement journal.</returns>
    [HttpPost("{id:guid}/post", Name = "general-ledger.tax-settlements.post")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid id, CancellationToken cancellationToken)
    {
        var journal = await mediator.Send(new PostTaxSettlementCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.tax_settlement_posted", "VAT settlement posted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(journal, message));
    }

    /// <summary>
    /// Downloads the Swiss statement of a settlement as CSV, or as PDF with "format=pdf".
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="format">The format.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/statement", Name = "general-ledger.tax-settlements.statement")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Statement(Guid id, [FromQuery(Name = "format")] string? format, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new ExportTaxSettlementStatementQuery(id, format), cancellationToken).ConfigureAwait(false));

    /// <summary>
    /// Downloads the ESTV XML of a Swiss settlement.
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file.</returns>
    [HttpGet("{id:guid}/swiss-xml", Name = "general-ledger.tax-settlements.swiss-xml")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SwissXml(Guid id, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new ExportTaxSettlementSwissXmlQuery(id), cancellationToken).ConfigureAwait(false));

    private FileContentResult Download(LedgerExportFile file)
    {
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
