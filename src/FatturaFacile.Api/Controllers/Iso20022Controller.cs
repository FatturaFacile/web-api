// <copyright file="Iso20022Controller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Banking;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The ISO 20022 endpoints of the banking module (Laravel "Iso20022Controller" and "Iso20022HubController", module "treasury"):
/// the camt statement import, the pain.001 credit transfer export of supplier invoices and the upload hub that takes camt and
/// pain.002 files.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/banking/iso20022")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class Iso20022Controller(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Imports a camt.053 or camt.054 file ("file", an ".xml" file of at most 10 MB; "auto_reconcile" defaults to true) and
    /// answers a summary of the import. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="file">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary of the import.</returns>
    [HttpPost("import", Name = "banking.iso20022.import")]
    [ModuleAccess(BankStatementsController.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<Iso20022ImportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Import(IFormFile? file, CancellationToken cancellationToken)
    {
        var content = file is null ? null : await StatementUpload.ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var summary = await mediator.Send(new ImportIso20022StatementCommand(file?.FileName, content, StatementUpload.ReadAutoReconcile(Request)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.iso20022_imported", "ISO 20022 statement imported successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(summary, message));
    }

    /// <summary>
    /// Exports supplier invoices to a pain.001 credit transfer file ("invoice_ids", "version", "scheme", "execution_date",
    /// "bank_account_id"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The invoices, the version, the scheme, the execution date and the bank account.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The generated file.</returns>
    [HttpPost("pain001/export", Name = "banking.iso20022.pain001.export")]
    [ModuleAccess(BankStatementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<Pain001ExportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportPain001([FromBody] JsonElement body, [FromServices] IValidator<ExportPain001Command> validator, CancellationToken cancellationToken)
    {
        var command = await Pain001ExportPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var file = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.pain001_exported", "Payment file generated successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(file, message));
    }

    /// <summary>
    /// Uploads an ISO 20022 file ("file", an ".xml" file of at most 10 MB; "auto_reconcile" defaults to true; "payment_batch_id"
    /// is optional): a camt statement is stored (201), a pain.002 status report is summarised (200) and a pain.001 file is refused
    /// (422). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="file">The ISO 20022 file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored statement or the summary of the status report.</returns>
    [HttpPost("upload", Name = "banking.iso20022.upload")]
    [ModuleAccess(BankStatementsController.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<Iso20022UploadDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<Iso20022UploadDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Upload(IFormFile? file, CancellationToken cancellationToken)
    {
        var content = file is null ? null : await StatementUpload.ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var command = new UploadIso20022FileCommand(file?.FileName, content, StatementUpload.ReadAutoReconcile(Request), StatementUpload.ReadField(Request, "payment_batch_id"));
        var outcome = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("banking.messages.iso20022_uploaded", "ISO 20022 file processed successfully", cancellationToken).ConfigureAwait(false);
        var status = outcome.Statement is null ? StatusCodes.Status200OK : StatusCodes.Status201Created;
        return StatusCode(status, ApiResponse.Success(outcome, message));
    }
}
