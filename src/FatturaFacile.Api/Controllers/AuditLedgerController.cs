// <copyright file="AuditLedgerController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AuditLedger.Archive;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.AuditLedger.Integrity;
using FatturaFacile.Application.AuditLedger.Search;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The probative audit ledger (Mod 005): search, integrity status, on-demand verification and the archive of the restores. The
/// ledger is append only: every attempt to edit or delete an entry is answered with 405. Owners, administrators and the members who
/// hold the "audit.view" / "audit.verify" permissions (module "audit_trail").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AuditLedgerModule.SettingsRoute)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AuditLedgerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Searches the audit ledger of the active tenant, newest entry first, one cursor page at a time. The window of "from" and "to" is
    /// at most 366 days.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of entries; "meta.next_cursor" starts the next one.</returns>
    [HttpGet("", Name = "settings.audit-logs.index")]
    [ModuleAccess(AuditLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AuditEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new SearchAuditEntriesQuery(AuditLedgerRequest.Filters(Request.Query), AuditLedgerRequest.Value(Request.Query, "cursor"), AuditLedgerRequest.Value(Request.Query, "limit"));
        var page = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("audit_ledger.messages.entries_loaded", "Audit entries retrieved.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["next_cursor"] = page.NextCursor, ["limit"] = page.Limit };
        return Ok(ApiResponse.Success(page.Entries, message, meta));
    }

    /// <summary>
    /// Reads the integrity status of the audit chain: the latest verification (valid, broken_at, missing_range, never_verified or
    /// running), the tail of the chain and the latest checkpoints.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The integrity status.</returns>
    [HttpGet("integrity", Name = "settings.audit-logs.integrity")]
    [ModuleAccess(AuditLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<AuditIntegrityStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Integrity(CancellationToken cancellationToken)
    {
        var status = await mediator.Send(new GetIntegrityStatusQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("audit_ledger.messages.integrity_loaded", "Integrity status retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, message));
    }

    /// <summary>
    /// Verifies the whole audit chain of the tenant now. Answers 409 while another verification is running.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verification run, with 202.</returns>
    [HttpPost("integrity/verify", Name = "settings.audit-logs.integrity.verify")]
    [ModuleAccess(AuditLedgerModule.VerifyCode)]
    [ProducesResponseType<ApiResponse<AuditIntegrityRunDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Verify(CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new VerifyAuditIntegrityCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("audit_ledger.messages.verification_done", "Integrity verification completed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Reads the audit entries carried by restored backups (a restore never replaces the active ledger). Without "restore_id" it lists
    /// the restores; with it, the archived entries and, with "verify=1", the verification of their chain.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The restores, or a page of archived entries.</returns>
    [HttpGet("archive", Name = "settings.audit-logs.archive")]
    [ModuleAccess(AuditLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Archive(CancellationToken cancellationToken)
    {
        var query = new ListAuditArchiveQuery(
            AuditLedgerRequest.Value(Request.Query, "restore_id"),
            AuditLedgerRequest.Value(Request.Query, "cursor"),
            AuditLedgerRequest.Value(Request.Query, "limit"),
            AuditLedgerRequest.Value(Request.Query, "verify"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            var restores = await messages.TranslateAsync("audit_ledger.messages.archive_restores_loaded", "Audit archive restores retrieved.", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(result.Restores, restores));
        }

        var message = await messages.TranslateAsync("audit_ledger.messages.archive_entries_loaded", "Archived audit entries retrieved.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["next_cursor"] = page.NextCursor,
            ["restore_id"] = page.RestoreId,
            ["verification"] = page.Verification,
        };
        return Ok(ApiResponse.Success(page.Entries, message, meta));
    }
}
