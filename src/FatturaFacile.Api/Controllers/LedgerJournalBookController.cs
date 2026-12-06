// <copyright file="LedgerJournalBookController.cs" company="Fattura Facile">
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
/// The libro giornale export (Laravel "JournalBookController", module "ledger"). It needs the read level of the module.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/journal-book")]
[RequireTenantContext]
public sealed class LedgerJournalBookController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Exports the posted and reversed journals of a fiscal year as CSV, in order of posting date and progressive number.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year (required).</param>
    /// <param name="from">The first posting date (Y-m-d).</param>
    /// <param name="to">The last posting date (Y-m-d), not before "from".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("export", Name = "general-ledger.journal-book.export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(
        [FromQuery(Name = "fiscal_year_id")] string? fiscalYearId,
        [FromQuery(Name = "from")] string? from,
        [FromQuery(Name = "to")] string? to,
        CancellationToken cancellationToken)
    {
        var file = await mediator.Send(JournalBookRequest.Read(fiscalYearId, from, to), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
