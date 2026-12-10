// <copyright file="AiGovernanceAuditLogsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.AiGovernance;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The transparency register of the AI executions (EU AI Act, nLPD): search, detail, verification of the hash chain and export.
/// Owners and administrators, or a member granted "ai_governance.*" (module "ai_governance").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai-governance/audit-logs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiGovernanceAuditLogsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the register, the newest first. Filter by "status", "hitl_status", "feature_code", "data_sensitivity_class",
    /// "provider_used", "user_id", "requires_hitl", "from", "to" and "q" (a part of the correlation id); the grid protocol pages it.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of records.</returns>
    [HttpGet("", Name = "ai-governance.audit-logs.index")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AuditLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAuditLogsQuery(GridRequestReader.Read(Request.Query), AiGovernanceQueries.Filter(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("ai_governance.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Exports the register for EU AI Act and nLPD inspections with the same filters as the list: a CSV file by default, or with
    /// "format=json" the JSON rows (at most 10000) with the verification of the chain.
    /// </summary>
    /// <param name="format">"csv" (default) or "json".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file "ai-audit-register-{yyyyMMdd-HHmmss}.csv" or the JSON rows.</returns>
    [HttpGet("export", Name = "ai-governance.audit-logs.export")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export([FromQuery] string? format, CancellationToken cancellationToken)
    {
        var export = await mediator.Send(new ExportAuditLogsQuery(AiGovernanceQueries.Filter(Request.Query), format), cancellationToken).ConfigureAwait(false);
        if (export.File is { } file)
        {
            Response.Headers.CacheControl = "no-store, max-age=0";
            return File(file.Content.ToArray(), AuditLogExport.CsvContentType, file.FileName);
        }

        var message = await messages.TranslateAsync("ai_governance.messages.exported", "The register was exported.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(export.Json, message));
    }

    /// <summary>Recomputes the hash chain of the register of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the chain is intact, the records examined and the sequence where it first breaks.</returns>
    [HttpGet("verify", Name = "ai-governance.audit-logs.verify")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType<ApiResponse<AuditChainDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Verify(CancellationToken cancellationToken)
    {
        var chain = await mediator.Send(new VerifyAuditChainQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.chain_verified", "The hash chain of the register was verified.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(chain, message));
    }

    /// <summary>Reads a record of the register with its redacted prompt and response.</summary>
    /// <param name="id">The record of the register.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record with its redacted prompt and response.</returns>
    [HttpGet("{id:guid}", Name = "ai-governance.audit-logs.show")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType<ApiResponse<AuditLogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var log = await mediator.Send(new GetAuditLogQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(log, message));
    }
}
