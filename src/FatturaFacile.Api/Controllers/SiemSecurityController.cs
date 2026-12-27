// <copyright file="SiemSecurityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Siem;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Siem;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The security console: access log, journal, dashboard and inspection packages.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SiemRoutes.Security)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SiemSecurityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The indicators of the last 24 hours and the origins of the sign-ins.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dashboard", Name = "siem.dashboard")]
    [ModuleAccess(SiemRoutes.Module)]
    [ProducesResponseType<ApiResponse<SiemDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSiemDashboardQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("dashboard", "Security dashboard loaded.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Searches the access audit log.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("access-logs", Name = "siem.access-logs.index")]
    [ModuleAccess(SiemRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccessLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AccessLogs(CancellationToken cancellationToken)
    {
        var page = await mediator.Send(SiemQueries.AccessLogs(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, await TextAsync("listed", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Verifies the hash chains of the access log and of the personal data journal.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("access-logs/verify-chain", Name = "siem.access-logs.verify-chain")]
    [ModuleAccess(SiemRoutes.Module)]
    [ProducesResponseType<ApiResponse<ChainVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> VerifyChain(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifySiemChainsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await TextAsync("chain_verified", "The hash chains were verified.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Searches the personal data access journal.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("personal-data-journal", Name = "siem.personal-data-journal.index")]
    [ModuleAccess(SiemRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<JournalEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Journal(CancellationToken cancellationToken)
    {
        var page = await mediator.Send(SiemQueries.Journal(Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, await TextAsync("listed", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Generates a signed inspection package. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The package.</returns>
    [HttpPost("compliance-exports", Name = "siem.compliance-exports.store")]
    [ModuleAccess(SiemRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CompliancePackageDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Export([FromBody] ComplianceExportBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ExportCoreAsync(body, cancellationToken);
    }

    private async Task<IActionResult> ExportCoreAsync(ComplianceExportBody body, CancellationToken cancellationToken)
    {
        var command = new ExportComplianceCommand(body.Jurisdiction, body.From, body.To, body.AdministratorAccessOnly);
        var package = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await TextAsync("export_generated", "The inspection package has been generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(package, message));
    }

    private Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("siem_access_logs.messages." + key, fallback, cancellationToken);
}
