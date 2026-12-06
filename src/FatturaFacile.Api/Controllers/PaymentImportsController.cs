// <copyright file="PaymentImportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.PaymentImports;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// E-banking payment imports (Laravel "PaymentImportController", module "invoicing"): a camt.053 or camt.054 statement is
/// uploaded, its credits are matched to the open invoices and booked as payments, and the credits that stay unmatched can be
/// booked by hand.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/payment-imports")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PaymentImportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the imports, newest first (grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "sales.payment-imports.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentImportDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPaymentImportsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.messages.payment_imports_list", "Payment imports retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Uploads a camt.053 or camt.054 file ("file", an ".xml" or ".txt" file of at most 10 MB) and books its credits on the
    /// open invoices. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="file">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The import with its credits.</returns>
    [HttpPost("", Name = "sales.payment-imports.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<PaymentImportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(IFormFile? file, CancellationToken cancellationToken)
    {
        var content = file is null ? null : await ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(new ImportPaymentsCommand(file?.FileName, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.payments_imported", "Payments imported successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("sales.payment-imports.show", new { id = created.Id, version = "1" }, ApiResponse.Success(created, message));
    }

    /// <summary>
    /// Gets an import with its credits.
    /// </summary>
    /// <param name="id">The import identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The import.</returns>
    [HttpGet("{id:guid}", Name = "sales.payment-imports.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<PaymentImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var paymentImport = await mediator.Send(new GetPaymentImportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.payment_import_retrieved", "Payment import retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(paymentImport, message));
    }

    /// <summary>
    /// Books an unmatched credit of an import on a chosen invoice.
    /// </summary>
    /// <param name="id">The import identifier.</param>
    /// <param name="lineId">The credit identifier.</param>
    /// <param name="body">The invoice.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matched credit.</returns>
    [HttpPost("{id:guid}/lines/{lineId:guid}/match", Name = "sales.payment-imports.lines.match")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentImportLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Match(Guid id, Guid lineId, [FromBody] JsonElement body, [FromServices] IValidator<MatchPaymentImportLineCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PaymentImportMatchPayload.Parse(body);
        var line = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id, lineId), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.line_matched", "Line matched successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(line, message));
    }

    private static async Task<string> ReadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var length = (int)Math.Min(file.Length, ImportPaymentsCommandValidator.MaxBytes + 1L);
        var buffer = new byte[length];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return Encoding.UTF8.GetString(buffer).TrimStart((char)0xFEFF);
    }
}
