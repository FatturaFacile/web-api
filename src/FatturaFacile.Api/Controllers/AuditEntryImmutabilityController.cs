// <copyright file="AuditEntryImmutabilityController.cs" company="Fattura Facile">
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
/// The audit ledger is append only: every attempt to edit or delete one of its entries is answered with 405 and an "Allow: GET"
/// header, after authentication and tenant resolution.
/// </summary>
/// <param name="problems">The writer of problem responses.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AuditLedgerModule.SettingsRoute)]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class AuditEntryImmutabilityController(ProblemResponseWriter problems) : ControllerBase
{
    /// <summary>
    /// Refuses a write on one entry of the ledger.
    /// </summary>
    /// <param name="entry">The entry the caller tried to change.</param>
    /// <returns>Nothing: the problem response is written here.</returns>
    [HttpPut("{entry}", Name = "settings.audit-logs.reject-mutation")]
    [HttpPatch("{entry}")]
    [HttpPost("{entry}")]
    [HttpDelete("{entry}")]
    [ProducesResponseType(StatusCodes.Status405MethodNotAllowed)]
    public Task<IActionResult> Reject(string entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return RefuseAsync();
    }

    private async Task<IActionResult> RefuseAsync()
    {
        await AuditLedgerRefusal.WriteAsync(HttpContext, problems).ConfigureAwait(false);
        return new EmptyResult();
    }
}
