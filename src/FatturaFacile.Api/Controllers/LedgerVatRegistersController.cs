// <copyright file="LedgerVatRegistersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.TaxSettlements;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The VAT registers of the general ledger (Laravel "VatRegisterController", module "ledger"). It needs the read level of the module
/// and accounting access.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/vat-registers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerVatRegistersController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Reads the sales or purchases register between "from" and "to" (both required), as JSON ("data" and "totals") or, with
    /// "format=csv", as a CSV file.
    /// </summary>
    /// <param name="type">The register type: "sales" or "purchases".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The register or the file.</returns>
    [HttpGet("{type}", Name = "general-ledger.vat-registers.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show(string type, CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new GetVatRegisterQuery(type, reader.ReadDate("from"), reader.ReadDate("to"), reader.ReadString("format"));
        reader.ThrowIfInvalid();
        var outcome = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (outcome.File is { } file)
        {
            Response.Headers.CacheControl = "no-store, max-age=0";
            return File(file.Content.ToArray(), file.ContentType, file.FileName);
        }

        return Ok(new Dictionary<string, object?>(StringComparer.Ordinal) { ["data"] = outcome.Register.Lines, ["totals"] = outcome.Register.Totals });
    }
}
