// <copyright file="DocumentTrustSealController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DocumentTrust;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Seals the journal book and the payslips in the preservation archive; it needs the modules document_trust and ledger or payroll.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/document-trust/preservation-seal")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DocumentTrustSealController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "document_trust";
    private const string LedgerModule = "ledger";
    private const string PayrollModule = "payroll";

    /// <summary>Seals the journal book of a fiscal year: its CSV is hashed and kept in a package of the class journal_book. Without package_id a package is opened and closed at once; with it the file joins that open package, which stays open. A folder_id also files the CSV in that folder of the document manager. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body: fiscal_year_id (required), from, to, folder_id and package_id.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("journal-book", Name = "document-trust.preservation-seal.journal-book")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ModuleAccess(LedgerModule)]
    [ProducesResponseType<ApiResponse<PreservationSealDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> JournalBook([FromBody] JsonElement body, [FromServices] IValidator<SealJournalBookCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DocumentTrustSealPayload.JournalBookAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.journal_book_sealed", "Journal book sealed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Seals the payslips of a month: every payslip PDF is hashed and kept in a package of the class payslip. Without package_id a package is opened and closed at once; with it the files join that open package, which stays open. A folder_id also files the PDFs in that folder of the document manager. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body: year (2000 to 2100) and month (1 to 12), both required, folder_id and package_id.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("payslips", Name = "document-trust.preservation-seal.payslips")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ModuleAccess(PayrollModule)]
    [ProducesResponseType<ApiResponse<PreservationSealDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Payslips([FromBody] JsonElement body, [FromServices] IValidator<SealPayslipsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DocumentTrustSealPayload.PayslipsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.payslips_sealed", "Payslips sealed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
