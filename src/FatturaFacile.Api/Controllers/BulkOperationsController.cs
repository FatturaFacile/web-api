// <copyright file="BulkOperationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BulkOperations;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The history, downloads, error reports, rollback and duplicate review of bulk operations.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(BulkOperationRoutes.Root + "/operations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BulkOperationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the operations, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet(Name = "listBulkOperations")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BulkOperationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListBulkOperationsQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("type"),
            query.ReadText("status"),
            query.ReadText("entity_type"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("bulk_operations.messages.operations_listed", "Operations loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Gets one operation with its progress.</summary>
    /// <param name="id">The operation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state of the operation.</returns>
    [HttpGet("{id:guid}", Name = "getBulkOperation")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType<ApiResponse<BulkOperationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBulkOperationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.operation_loaded", "Operation loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the report of the rejected rows.</summary>
    /// <param name="id">The operation.</param>
    /// <param name="format">"csv" or "xlsx".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/error-report", Name = "downloadBulkErrorReport")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ErrorReport(Guid id, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetBulkErrorReportQuery(id, format), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Downloads the file of an export.</summary>
    /// <param name="id">The operation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/download", Name = "downloadBulkExport")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadBulkOutputQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Undoes an operation.</summary>
    /// <param name="id">The operation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state of the operation.</returns>
    [HttpPost("{id:guid}/rollback", Name = "rollbackBulkOperation")]
    [ModuleAccess(BulkOperationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BulkOperationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Rollback(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RollbackBulkOperationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.rolled_back", "Operation rolled back.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the duplicates of an operation.</summary>
    /// <param name="id">The operation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parked rows.</returns>
    [HttpGet("{id:guid}/duplicates", Name = "listBulkOperationDuplicates")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BulkDuplicateReviewDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Duplicates(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBulkDuplicateReviewsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.reviews_listed", "Duplicates awaiting review loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Resolves a parked duplicate.</summary>
    /// <param name="id">The operation.</param>
    /// <param name="reviewId">The parked row.</param>
    /// <param name="body">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved row.</returns>
    [HttpPost("{id:guid}/duplicates/{reviewId:guid}/resolve", Name = "resolveBulkDuplicate")]
    [ModuleAccess(BulkOperationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BulkDuplicateReviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Resolve(Guid id, Guid reviewId, [FromBody] ResolveDuplicateRequest body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ResolveCoreAsync(id, reviewId, body, cancellationToken);
    }

    private async Task<IActionResult> ResolveCoreAsync(Guid id, Guid reviewId, ResolveDuplicateRequest body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ResolveBulkDuplicateCommand(id, reviewId, body.Action), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.duplicate_resolved", "Duplicate resolved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
