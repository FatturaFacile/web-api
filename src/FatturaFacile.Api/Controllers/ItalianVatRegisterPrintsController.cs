// <copyright file="ItalianVatRegisterPrintsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Prints;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The definitive prints of the Italian VAT registers (Laravel "VatRegisterController", module "italian_vat").
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/register-prints")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatRegisterPrintsController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Lists the prints, optionally of a "section_id" and a "year".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The prints.</returns>
    [HttpGet("", Name = "italian-vat.prints.index")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatRegisterPrintDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new ListItalianVatPrintsQuery(reader.ReadGuid("section_id"), reader.ReadInt("year"));
        reader.ThrowIfInvalid();
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Checks that the printed lines still match the hash recorded at printing time.
    /// </summary>
    /// <param name="id">The print.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verification.</returns>
    [HttpGet("{id:guid}/verify", Name = "italian-vat.prints.verify")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatPrintVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Verify(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new VerifyItalianVatPrintQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Downloads the PDF of a print; 503 when no renderer is configured.
    /// </summary>
    /// <param name="id">The print.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/pdf", Name = "italian-vat.prints.pdf")]
    [ModuleAccess(ItalianVatModule.Code)]
    [Produces("application/pdf", "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadItalianVatPrintPdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), "application/pdf", file.FileName);
    }
}
