// <copyright file="AuditHistoryImmutabilityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Errors;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AuditLedger.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The history of a record is append only: every attempt to edit or delete it is answered with 405 and an "Allow: GET" header, after
/// authentication and tenant resolution.
/// </summary>
/// <param name="problems">The writer of problem responses.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AuditLedgerModule.HistoryRoute + "/{resourceType}/{resourceId}")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class AuditHistoryImmutabilityController(ProblemResponseWriter problems) : ControllerBase
{
    /// <summary>
    /// Refuses a write on the history of a record.
    /// </summary>
    /// <returns>Nothing: the problem response is written here.</returns>
    [HttpPut("", Name = "audit.history.reject-mutation")]
    [HttpPatch("")]
    [HttpPost("")]
    [HttpDelete("")]
    [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    public async Task<IActionResult> Reject()
    {
        await AuditLedgerRefusal.WriteAsync(HttpContext, problems).ConfigureAwait(false);
        return new EmptyResult();
    }
}
