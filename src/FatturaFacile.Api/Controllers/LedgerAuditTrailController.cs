// <copyright file="LedgerAuditTrailController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The audit trail export of the journals (Laravel "LedgerReportController@auditTrail", module "ledger"). It needs the read level of
/// the module.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/audit-trail")]
[RequireTenantContext]
public sealed class LedgerAuditTrailController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Exports the creation, submission, approval, rejection, posting and reversal of the journals of a range of days, as a CSV file
    /// or, with "format=json", as JSON data.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file or the events.</returns>
    [HttpGet("export", Name = "general-ledger.audit-trail.export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(LedgerReportRequest.ReadAuditTrail(Request.Query), cancellationToken).ConfigureAwait(false);
        if (!result.IsFile)
        {
            return Ok(ApiResponse.Success(result.Rows));
        }

        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(result.File!.Content.ToArray(), result.File.ContentType, result.File.FileName);
    }
}
