// <copyright file="LedgerFecController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Tenancy;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The French Fichier des Ecritures Comptables export (Laravel "LocalizationPackController@fec", module "ledger"). It needs the read
/// level of the module and accounting access.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/fec")]
[RequireTenantContext]
public sealed class LedgerFecController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Exports the posted and reversed entries of a fiscal year as a tab-separated FEC text file ("fiscal_year_id").
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The FEC file.</returns>
    [HttpGet("export", Name = "general-ledger.fec.export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var file = await mediator.Send(FinancialStatementRequest.ReadFec(Request.Query), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
