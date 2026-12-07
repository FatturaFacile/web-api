// <copyright file="LedgerWithholdingSettlementsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The withholding settlements of the general ledger (Laravel "WithholdingSettlementController", module "ledger"): listing, the
/// monthly calculation, the F24 data, the payment and the export for the annual certifications. Every call needs the owner, admin
/// or accountant role of the tenant (403 otherwise); reads need the read level of the module, changes the write level. Send an
/// "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/withholding-settlements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerWithholdingSettlementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 50;

    /// <summary>
    /// Lists the settlements, latest month first ("year", "status", grid protocol, "per_page" default 50).
    /// </summary>
    /// <param name="status">The status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "general-ledger.withholding-settlements.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WithholdingSettlementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var year = reader.ReadInt("year");
        reader.ThrowIfInvalid();
        var query = new ListWithholdingSettlementsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage), year, string.IsNullOrWhiteSpace(status) ? null : status.Trim());
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("general_ledger.messages.withholding_settlements_retrieved", "Withholding settlements retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Calculates (or calculates again) the settlement of a month from the supplier payments of the month.
    /// </summary>
    /// <param name="body">The "year" and "month".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement with its lines.</returns>
    [HttpPost("calculate", Name = "general-ledger.withholding-settlements.calculate")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WithholdingSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Calculate([FromBody] JsonElement body, [FromServices] IValidator<CalculateWithholdingSettlementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CalculateWithholdingSettlementPayload.Parse(body).ToCommandAsync(validator, cancellationToken).ConfigureAwait(false);
        var settlement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.withholding_settlement_calculated", "Withholding settlement calculated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settlement, message));
    }

    /// <summary>
    /// Downloads the withholdings of a "year" (required), added up by supplier, type and reason, as a CSV file.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("certification-export", Name = "general-ledger.withholding-settlements.certification-export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CertificationExport(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var year = reader.ReadInt("year");
        reader.ThrowIfInvalid();
        return Download(await mediator.Send(new ExportWithholdingCertificationQuery(year), cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Shows a settlement with its lines.
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement.</returns>
    [HttpGet("{id:guid}", Name = "general-ledger.withholding-settlements.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<WithholdingSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var settlement = await mediator.Send(new GetWithholdingSettlementQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settlement));
    }

    /// <summary>
    /// Gets the F24 payment data of a settlement.
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The F24 data.</returns>
    [HttpGet("{id:guid}/f24", Name = "general-ledger.withholding-settlements.f24")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<WithholdingSettlementF24Dto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> F24(Guid id, CancellationToken cancellationToken)
    {
        var f24 = await mediator.Send(new ExportWithholdingSettlementF24Query(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(f24));
    }

    /// <summary>
    /// Marks a calculated settlement as paid on the "payment_date" (required); with a "bank_account_id" the payment entry is posted.
    /// </summary>
    /// <param name="id">The settlement identifier.</param>
    /// <param name="body">The payment.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settlement with its lines.</returns>
    [HttpPost("{id:guid}/pay", Name = "general-ledger.withholding-settlements.pay")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WithholdingSettlementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pay(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<PayWithholdingSettlementCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await PayWithholdingSettlementPayload.Parse(JsonBody.OrEmpty(body)).ToCommandAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var settlement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.withholding_settlement_paid", "Withholding settlement marked as paid", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settlement, message));
    }

    private FileContentResult Download(LedgerExportFile file)
    {
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
