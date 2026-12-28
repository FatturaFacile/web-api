// <copyright file="TaxPaymentsSwissController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Intrastat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TaxPayments;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Installment plans, interest and payment orders of the Swiss taxes (Laravel "SwissTaxController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Produces("application/json")]
[Route("api/v{version:apiVersion}/tax-payments/swiss")]
[RequireTenantContext]
public sealed class TaxPaymentsSwissController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "tax_payments";

    /// <summary>Computes the interest of a late payment.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("late-payment-cost", Name = "tax-payments.swiss.late-payment-cost")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxSwissLateCostDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LateCost([FromBody] JsonElement body, [FromServices] IValidator<CalculateTaxSwissLateCostQuery> validator, CancellationToken cancellationToken)
    {
        var query = await TaxPaymentFlowPayload.LateCostAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads a pain.001 payment order.</summary>
    /// <param name="exportId">The export.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("pain001/{exportId:guid}/download", Name = "tax-payments.swiss.pain001.download")]
    [ModuleAccess(Module)]
    [Produces("application/xml")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid exportId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadTaxSwissPain001Query(exportId), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "private, no-store";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Lists the installment plans.</summary>
    /// <param name="taxYear">Only this tax year.</param>
    /// <param name="authorityLevel">Only this authority.</param>
    /// <param name="cantonCode">Only this canton.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("schedules", Name = "tax-payments.swiss.schedules.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaxSwissScheduleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "tax_year")] int? taxYear, [FromQuery(Name = "authority_level")] string? authorityLevel, [FromQuery(Name = "canton_code")] string? cantonCode, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTaxSwissSchedulesQuery(GridRequestReader.Read(Request.Query), taxYear, authorityLevel, cantonCode), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "TAXPAY.MSG.listed", "List loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Builds or updates the plan of an authority and tax year.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("schedules/sync", Name = "tax-payments.swiss.schedules.sync")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxSwissScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sync([FromBody] JsonElement body, [FromServices] IValidator<SyncTaxSwissScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentFlowPayload.SyncAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("schedule_synced", "Schedule updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a plan with its issues.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("schedules/{id:guid}", Name = "tax-payments.swiss.schedules.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxSwissScheduleDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTaxSwissScheduleQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Links the QR-bill of the authority to an installment.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="installmentId">The installment.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("schedules/{id:guid}/installments/{installmentId:guid}/qr-bill", Name = "tax-payments.swiss.schedules.qr-bill")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxSwissScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QrBill(Guid id, Guid installmentId, [FromBody] JsonElement body, [FromServices] IValidator<AttachTaxSwissQrBillCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentFlowPayload.QrBillAsync(id, installmentId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("qr_parsed", "QR-bill linked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Generates the pain.001 payment order of a plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("schedules/{id:guid}/pain001", Name = "tax-payments.swiss.schedules.pain001")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxPain001ExportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pain001([FromRoute] Guid id, [FromBody] JsonElement body, [FromServices] IValidator<GenerateTaxSwissPain001Command> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentFlowPayload.Pain001Async(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("pain001_generated", "Payment order generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Records a payment of an installment.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("schedules/{id:guid}/payments", Name = "tax-payments.swiss.schedules.payments")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxSwissScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pay(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PayTaxSwissInstallmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentFlowPayload.PaymentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("installment_paid", "Payment recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("TAXPAY.MSG." + key, fallback, cancellationToken);
}
