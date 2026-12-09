// <copyright file="AgentCommissionsExportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Exports;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The compliance exports: Certificazione Unica (CU) data and the Enasarco quarterly payment trace, as CSV files. They are a
/// settlement ability: owners, administrators and accountants.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/agent-commissions/exports")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AgentCommissionsExportsController(ISender mediator) : ControllerBase
{
    /// <summary>Exports the commissions paid in a year for the Certificazione Unica.</summary>
    /// <param name="year">The year, 2000 to 2100.</param>
    /// <param name="locale">The language of the headers: "it", "en", "de" or "fr".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file "cu-agents-{year}.csv".</returns>
    [HttpGet("cu", Name = "agent-commissions.exports.cu")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.Settle)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cu([FromQuery] string? year, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportCuQuery(year, locale), cancellationToken).ConfigureAwait(false);
        return Download(file);
    }

    /// <summary>Exports the Enasarco payment trace of a year or of one quarter.</summary>
    /// <param name="year">The year, 2000 to 2100.</param>
    /// <param name="quarter">The quarter, 1 to 4; the whole year when omitted.</param>
    /// <param name="locale">The language of the headers: "it", "en", "de" or "fr".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file "enasarco-{year}[-q{quarter}].csv".</returns>
    [HttpGet("enasarco", Name = "agent-commissions.exports.enasarco")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.Settle)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Enasarco([FromQuery] string? year, [FromQuery] string? quarter, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportEnasarcoQuery(year, quarter, locale), cancellationToken).ConfigureAwait(false);
        return Download(file);
    }

    private FileContentResult Download(AgentExportFile file)
    {
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
