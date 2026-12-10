// <copyright file="AuditLedgerExportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.AuditLedger.Exports;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The signed export packages of the audit ledger (a zip of CSV and JSON files and a manifest with the hashes of the exported
/// chain). Owners, administrators and the members who hold the "audit.export" permission (module "audit_trail").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AuditLedgerModule.SettingsRoute + "/exports")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AuditLedgerExportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The header with the SHA-256 of a downloaded package.
    /// </summary>
    public const string Sha256Header = "X-Audit-Package-SHA256";

    /// <summary>
    /// The header with the signature of a downloaded package.
    /// </summary>
    public const string SignatureHeader = "X-Audit-Package-Signature";

    /// <summary>
    /// Requests a signed export package for a window of at most 366 days ("from" and "to" are mandatory). The "Idempotency-Key"
    /// header makes a retried request return the first export; "meta.idempotent_replay" tells it.
    /// </summary>
    /// <param name="idempotencyKey">The "Idempotency-Key" header.</param>
    /// <param name="body">The window and the filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The export, with 202.</returns>
    [HttpPost("", Name = "settings.audit-logs.exports.store")]
    [ModuleAccess(AuditLedgerModule.ExportCode)]
    [ProducesResponseType<ApiResponse<AuditExportDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromBody] AuditExportRequestBody? body, CancellationToken cancellationToken)
    {
        var filters = new AuditFilterInput(body?.From, body?.To, body?.Actor, body?.Action, body?.ResourceType, body?.CompanyId, body?.Channel, body?.Category, body?.Ip);
        var result = await mediator.Send(new CreateAuditExportCommand(filters, string.IsNullOrWhiteSpace(idempotencyKey) ? body?.IdempotencyKey : idempotencyKey), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("audit_ledger.messages.export_queued", "Audit export queued.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["idempotent_replay"] = !result.Created };
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result.Export, message, meta));
    }

    /// <summary>
    /// Reads the status of an export package: queued, running, completed (with the hashes, the signature and the download link) or
    /// failed.
    /// </summary>
    /// <param name="id">The id of the export.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The export.</returns>
    [HttpGet("{id}", Name = "settings.audit-logs.exports.show")]
    [ModuleAccess(AuditLedgerModule.ExportCode)]
    [ProducesResponseType<ApiResponse<AuditExportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(string id, CancellationToken cancellationToken)
    {
        var export = await mediator.Send(new GetAuditExportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("audit_ledger.messages.export_loaded", "Audit export retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(export, message));
    }

    /// <summary>
    /// Downloads the zip package of a completed export. The SHA-256 and the signature of the package are returned in the
    /// "X-Audit-Package-SHA256" and "X-Audit-Package-Signature" headers, and the download is recorded in the ledger.
    /// </summary>
    /// <param name="id">The id of the export.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The package.</returns>
    [HttpGet("{id}/download", Name = "settings.audit-logs.exports.download")]
    [ModuleAccess(AuditLedgerModule.ExportCode)]
    [Produces("application/zip", "application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(string id, CancellationToken cancellationToken)
    {
        var package = await mediator.Send(new DownloadAuditExportCommand(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store, max-age=0";
        Response.Headers[Sha256Header] = package.Sha256;
        Response.Headers[SignatureHeader] = package.Signature;
        return File(package.Content.ToArray(), "application/zip", package.FileName);
    }
}
