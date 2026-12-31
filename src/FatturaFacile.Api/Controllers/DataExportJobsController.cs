// <copyright file="DataExportJobsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DataExport;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The export history: request, follow, link and retry (module "exports").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(DataExportRoutes.Root + "/jobs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DataExportJobsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the exports, newest first.</summary>
    /// <param name="status">The status filter.</param>
    /// <param name="dataset">The dataset filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet(Name = "exports.jobs.index")]
    [ModuleAccess(DataExportRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExportJobDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> List([FromQuery] string? status, [FromQuery] string? dataset, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListExportJobsQuery(GridRequestReader.Read(Request.Query), status, dataset), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("data_export.messages.jobs_listed", "Exports loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Requests an export.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The queued export.</returns>
    [HttpPost(Name = "exports.jobs.store")]
    [ModuleAccess(DataExportRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExportJobDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] ExportJobRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateExportJobCommand(request?.Dataset, request?.From, request?.To), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_export.messages.queued", "Export queued.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }

    /// <summary>Shows one export.</summary>
    /// <param name="id">The export.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored export.</returns>
    [HttpGet("{id:guid}", Name = "exports.jobs.show")]
    [ModuleAccess(DataExportRoutes.Module)]
    [ProducesResponseType<ApiResponse<ExportJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetExportJobQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_export.messages.job_loaded", "Export loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Issues a signed download link, valid for one hour.</summary>
    /// <param name="id">The export.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The link.</returns>
    [HttpGet("{id:guid}/link", Name = "exports.jobs.link")]
    [ModuleAccess(DataExportRoutes.Module)]
    [ProducesResponseType<ApiResponse<ExportLinkDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Link(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateExportLinkCommand(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "private, no-store";
        var message = await messages.TranslateAsync("data_export.messages.link_created", "Download link created.", cancellationToken).ConfigureAwait(false);
        var absolute = result with { Url = $"{Request.Scheme}://{Request.Host}{Request.PathBase}{result.Url}" };
        return Ok(ApiResponse.Success(absolute, message));
    }

    /// <summary>Queues a failed export again.</summary>
    /// <param name="id">The export.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored export.</returns>
    [HttpPost("{id:guid}/retry", Name = "exports.jobs.retry")]
    [ModuleAccess(DataExportRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExportJobDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Retry(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RetryExportJobCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_export.messages.queued", "Export queued.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }
}
