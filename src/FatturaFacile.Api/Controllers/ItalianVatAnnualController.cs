// <copyright file="ItalianVatAnnualController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Annual;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The annual VAT reconciliation. Send an "Idempotency-Key" header to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/annual-vat/{year:int:range(1,9999)}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatAnnualController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Reads the reconciliation of a year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    [HttpGet("", Name = "italian-vat.annual.show")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatAnnualDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(int year, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetItalianVatAnnualQuery(year), cancellationToken).ConfigureAwait(false)));

    /// <summary>Exports the summary of the declaration as XML (default), PDF or JSON ("format").</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file or the summary.</returns>
    [HttpGet("export", Name = "italian-vat.annual.export")]
    [ModuleAccess(ItalianVatModule.Code)]
    [Produces("application/xml", "application/pdf", "application/json", "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Export(int year, CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var export = await mediator.Send(new ExportItalianVatAnnualQuery(year, reader.ReadString("format")), cancellationToken).ConfigureAwait(false);
        return export.File is { } file
            ? File(file.Content.ToArray(), file.ContentType, file.FileName)
            : new JsonResult(ApiResponse.Success(export.Summary));
    }

    /// <summary>Calculates the reconciliation.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    [HttpPost("calculate", Name = "italian-vat.annual.calculate")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatAnnualDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Calculate(int year, CancellationToken cancellationToken) =>
        SendAsync(new CalculateItalianVatAnnualCommand(year), "italian_vat.messages.annual_calculated", "Annual VAT calculated", cancellationToken);

    /// <summary>Finalizes a reconciled year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    [HttpPost("finalize", Name = "italian-vat.annual.finalize")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatAnnualDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> FinalizeYear(int year, CancellationToken cancellationToken) =>
        SendAsync(new FinalizeItalianVatAnnualCommand(year), "italian_vat.messages.annual_finalized", "Annual VAT finalized", cancellationToken);

    private async Task<IActionResult> SendAsync(IRequest<ItalianVatAnnualDto> command, string key, string fallback, CancellationToken cancellationToken)
    {
        var reconciliation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(reconciliation, message));
    }
}
