// <copyright file="MasterDataController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.MasterData;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.MasterData;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Master data management: registry lookup, duplicate detection and partner merge.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localised messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(MasterDataRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MasterDataController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Searches the official business registries.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The companies.</returns>
    [HttpGet("registry-lookup", Name = "mdm.registry-lookup")]
    [ModuleAccess(MasterDataRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RegistryResultDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RegistryLookup(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new LookupRegistryQuery(reader.ReadText("q"), reader.ReadText("scope"), reader.ReadText("country"), reader.ReadText("canton"), reader.ReadInt("limit"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["query_type"] = result.QueryType,
            ["normalized_term"] = result.NormalizedTerm,
            ["from_cache"] = result.FromCache,
            ["warnings"] = result.Warnings,
        };
        return Ok(ApiResponse.Success(result.Results, await MessageAsync("registry_searched", "Registry search completed", cancellationToken).ConfigureAwait(false), meta));
    }

    /// <summary>Finds the partners a record about to be saved would duplicate.</summary>
    /// <param name="command">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matches.</returns>
    [HttpPost("detect-duplicates", Name = "mdm.detect-duplicates")]
    [ModuleAccess(MasterDataRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DuplicateMatchDto>>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> DetectDuplicates([FromBody] DetectDuplicatesCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = result.Count };
        return Ok(ApiResponse.Success(result, await MessageAsync("duplicates_checked", "Duplicates checked", cancellationToken).ConfigureAwait(false), meta));
    }

    /// <summary>Lists the deduplication queue.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The candidates.</returns>
    [HttpGet("duplicates", Name = "mdm.duplicates.index")]
    [ModuleAccess(MasterDataRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DuplicateCandidateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Duplicates(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new ListDuplicateCandidatesQuery(
            GridRequestReader.Read(Request.Query),
            reader.ReadText("resolution_action"),
            reader.ReadText("source"),
            reader.ReadInt("min_score"),
            reader.ReadGuid("partner_id"));
        var page = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, await MessageAsync("duplicates_listed", "Duplicates retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Records the decision on a candidate.</summary>
    /// <param name="id">The candidate.</param>
    /// <param name="body">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decided candidate.</returns>
    [HttpPost("duplicates/{id:guid}/resolve", Name = "mdm.duplicates.resolve")]
    [ModuleAccess(MasterDataRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DuplicateCandidateDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Resolve(Guid id, [FromBody] ResolveCandidateBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ResolveCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Shows the partners of a merge side by side.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The partners.</returns>
    [HttpGet("merge-preview", Name = "mdm.merge-preview")]
    [ModuleAccess(MasterDataRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MergePreviewPartnerDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> MergePreview(CancellationToken cancellationToken)
    {
        // "partner_ids", "partner_ids[]" and "partner_ids[n]" are all accepted; a value that is no UUID fails the count rule.
        var ids = Request.Query
            .Where(p => string.Equals(p.Key, "partner_ids", StringComparison.Ordinal) || p.Key.StartsWith("partner_ids[", StringComparison.Ordinal))
            .SelectMany(p => p.Value)
            .Select(v => Guid.TryParse(v, out var id) ? id : Guid.Empty)
            .ToList();
        var result = await mediator.Send(new PreviewMergeQuery(ids), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("preview_loaded", "Merge preview loaded", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Merges partners. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="command">The partners.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One record per absorbed partner.</returns>
    [HttpPost("merge", Name = "mdm.merge")]
    [ModuleAccess(MasterDataRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MergeAuditDto>>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Merge([FromBody] MergePartnersCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("merged", "Partners merged", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Lists the merge history.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    [HttpGet("merge-audits", Name = "mdm.merge-audits")]
    [ModuleAccess(MasterDataRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MergeAuditDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> MergeAudits(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new ListMergeAuditsQuery(GridRequestReader.Read(Request.Query), reader.ReadGuid("survivor_partner_id"), reader.ReadGuid("absorbed_partner_id"));
        var page = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, await MessageAsync("audits_listed", "Merge history retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Queues the registry enrichment and the duplicate scan of every partner.</summary>
    /// <param name="command">The options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was queued.</returns>
    [HttpPost("batch-enrich", Name = "mdm.batch-enrich")]
    [ModuleAccess(MasterDataRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BatchResultDto>>(StatusCodes.Status202Accepted)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> BatchEnrich([FromBody] QueueMdmBatchCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Accepted(ApiResponse.Success(result, await MessageAsync("batch_queued", "Batch queued", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(MasterDataRoutes.Messages + key, fallback, cancellationToken);

    private async Task<IActionResult> ResolveCoreAsync(Guid id, ResolveCandidateBody body, CancellationToken cancellationToken)
    {
        var command = new ResolveDuplicateCandidateCommand(id, body.Action, body.SurvivorPartnerId, body.FieldResolutions);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("candidate_resolved", "Duplicate resolved", cancellationToken).ConfigureAwait(false)));
    }
}
