// <copyright file="BulkDataQualityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BulkOperations;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Quality rules, audit, duplicate groups and merge.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(BulkOperationRoutes.Root + "/data-quality")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BulkDataQualityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPageSize = 20;

    /// <summary>Lists the quality rules of an entity.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("rules", Name = "getBulkQualityRules")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType<ApiResponse<BulkQualityRulesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rules([FromQuery] string? entity, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBulkQualityRulesQuery(entity), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.rules_loaded", "Quality rules loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the quality rules of an entity.</summary>
    /// <param name="input">The rules.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The effective rules.</returns>
    [HttpPut("rules", Name = "saveBulkQualityRules")]
    [ModuleAccess(BulkOperationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BulkQualityRulesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SaveRules([FromBody] SaveBulkQualityRulesInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveBulkQualityRulesCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.rules_saved", "Quality rules saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Scans the stored records of an entity.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The score, problems and duplicate counts.</returns>
    [HttpGet("audit", Name = "auditBulkData")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType<ApiResponse<BulkAuditDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Audit([FromQuery] string? entity, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AuditBulkDataQuery(entity), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.audit_completed", "Audit completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the duplicate groups of a key.</summary>
    /// <param name="entity">The entity key.</param>
    /// <param name="key">The duplicate key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of groups.</returns>
    [HttpGet("duplicates", Name = "listBulkDuplicateGroups")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BulkDuplicateGroupDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Duplicates([FromQuery] string? entity, [FromQuery] string? key, CancellationToken cancellationToken)
    {
        var query = new ListBulkDuplicateGroupsQuery(entity, key, Number("page", 1), Number("per_page", DefaultPageSize));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.duplicates_listed", "Duplicate groups loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>Merges duplicates into a survivor, or with "dry_run" only reports what would change.</summary>
    /// <param name="input">The survivor, the duplicates and the field choices.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The operation, or the preview.</returns>
    [HttpPost("merge", Name = "mergeBulkRecords")]
    [ModuleAccess(BulkOperationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BulkOperationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Merge([FromBody] BulkMergeInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new MergeBulkRecordsCommand(input), cancellationToken).ConfigureAwait(false);
        if (result.Preview is { } preview)
        {
            var ready = await messages.TranslateAsync("bulk_operations.messages.merge_preview_ready", "Merge preview ready.", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(preview, ready));
        }

        var message = await messages.TranslateAsync("bulk_operations.messages.merged", "Records merged.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Operation, message));
    }

    private int Number(string name, int fallback)
    {
        var text = Request.Query[name].ToString();
        var parsed = int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value) ? value : 0;
        return text.Length == 0 ? fallback : parsed;
    }
}
