// <copyright file="LedgerSiiController.cs" company="Fattura Facile">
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
/// The Spanish SII export of the general ledger (Laravel "LocalizationPackController@sii", module "ledger"). It needs the read level
/// of the module and accounting access.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/sii")]
[RequireTenantContext]
public sealed class LedgerSiiController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Exports the book of the issued or received invoices between "from" and "to" (both required) as an XML file.
    /// </summary>
    /// <param name="type">The book: "issued" or "received".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file.</returns>
    [HttpGet("{type}/export", Name = "general-ledger.sii.export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(string type, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(CountryReturnRequest.ReadSii(type, Request.Query), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
