// <copyright file="PurchaseExportController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Purchases;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Purchases.PaymentFiles;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The supplier payment file export (Laravel "PurchasesController::exportPain001", modules "procurement" and "treasury").
/// The treasury module is not ported: the request is validated and answered with 503 until it is.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/purchases/export-pain001")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PurchaseExportController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module of the treasury, which holds the bank accounts and the payment batches.
    /// </summary>
    public const string TreasuryModule = "treasury";

    /// <summary>
    /// Exports supplier invoices to an ISO 20022 pain.001 file. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The invoices, the format, the execution date and the bank account.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The generated file.</returns>
    [HttpPost("", Name = "purchases.export-pain001")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(TreasuryModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierPaymentFileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Export([FromBody] JsonElement body, [FromServices] IValidator<ExportSupplierPaymentFileCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PaymentExportPayload.Parse(body);
        var file = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.payment_file_exported", "Payment file generated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(file, message));
    }
}
