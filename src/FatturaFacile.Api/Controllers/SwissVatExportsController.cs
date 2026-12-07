// <copyright file="SwissVatExportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.SwissVat;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.SwissVat.Returns;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The stored XML exports of the Swiss VAT returns (Laravel "SwissVatReturnController@downloadExport", module "swiss_vat"): the
/// download needs the read level of the module.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SwissVatModule.Route + "/exports")]
[RequireTenantContext]
public sealed class SwissVatExportsController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Downloads a stored export as an XML file.
    /// </summary>
    /// <param name="id">The export identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file.</returns>
    [HttpGet("{id:guid}/download", Name = "swiss-vat.exports.download")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadSwissVatExportQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
