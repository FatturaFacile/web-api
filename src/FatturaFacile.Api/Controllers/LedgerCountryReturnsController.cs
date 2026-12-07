// <copyright file="LedgerCountryReturnsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Application.Ledger.Export;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The national VAT returns and the DATEV export of the general ledger (Laravel "CountryVatReturnController", module "ledger"): the
/// German UStVA and DATEV, the Spanish models 303 and 390 and the French CA3. They need the read level of the module and accounting
/// access.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerCountryReturnsController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Exports the posted journals between "from" and "to" (both required) as a DATEV booking batch; "consultant_number",
    /// "client_number" and "account_length" are optional.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DATEV file.</returns>
    [HttpGet("de/datev/export", Name = "general-ledger.de.datev.export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Datev(CancellationToken cancellationToken)
    {
        var file = await mediator.Send(CountryReturnRequest.ReadDatev(Request.Query), cancellationToken).ConfigureAwait(false);
        return Download(file);
    }

    /// <summary>
    /// Reads the German advance VAT return (UStVA) between "from" and "to"; "credit" is set against the prepayment.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return.</returns>
    [HttpGet("de/ustva", Name = "general-ledger.de.ustva")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Ustva(CancellationToken cancellationToken) => ShowAsync(CountryVatForms.Ustva, cancellationToken);

    /// <summary>
    /// Exports the German advance VAT return as a CSV file.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("de/ustva/export", Name = "general-ledger.de.ustva.export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> UstvaExport(CancellationToken cancellationToken) => ExportAsync(CountryVatForms.Ustva, cancellationToken);

    /// <summary>
    /// Reads the Spanish periodic VAT return (model 303) between "from" and "to"; "credit" is the tax to offset.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return.</returns>
    [HttpGet("es/modelo-303", Name = "general-ledger.es.modelo-303")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Modelo303(CancellationToken cancellationToken) => ShowAsync(CountryVatForms.Modelo303, cancellationToken);

    /// <summary>
    /// Exports the Spanish periodic VAT return as a CSV file.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("es/modelo-303/export", Name = "general-ledger.es.modelo-303.export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Modelo303Export(CancellationToken cancellationToken) => ExportAsync(CountryVatForms.Modelo303, cancellationToken);

    /// <summary>
    /// Reads the Spanish annual VAT summary (model 390) of a "year" (2000 to 2100, required).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    [HttpGet("es/modelo-390", Name = "general-ledger.es.modelo-390")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Modelo390(CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(CountryReturnRequest.ReadModelo390(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(new Dictionary<string, object?>(StringComparer.Ordinal) { ["data"] = summary });
    }

    /// <summary>
    /// Reads the French monthly VAT return (CA3) between "from" and "to"; "credit" is the credit carried over.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return.</returns>
    [HttpGet("fr/ca3", Name = "general-ledger.fr.ca3")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Ca3(CancellationToken cancellationToken) => ShowAsync(CountryVatForms.Ca3, cancellationToken);

    /// <summary>
    /// Exports the French monthly VAT return as a CSV file.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("fr/ca3/export", Name = "general-ledger.fr.ca3.export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Ca3Export(CancellationToken cancellationToken) => ExportAsync(CountryVatForms.Ca3, cancellationToken);

    private async Task<IActionResult> ShowAsync(string form, CancellationToken cancellationToken)
    {
        var vatReturn = await mediator.Send(CountryReturnRequest.ReadReturn(form, Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(new Dictionary<string, object?>(StringComparer.Ordinal) { ["data"] = vatReturn });
    }

    private async Task<IActionResult> ExportAsync(string form, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(CountryReturnRequest.ReadExport(form, Request.Query), cancellationToken).ConfigureAwait(false);
        return Download(file);
    }

    private FileContentResult Download(LedgerExportFile file)
    {
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
