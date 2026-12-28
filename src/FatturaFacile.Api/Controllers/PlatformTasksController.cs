// <copyright file="PlatformTasksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PlatformScalability;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.PlatformScalability;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The task center: exports, imports, progress, cancellation and downloads of the tasks of the signed in user.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(PlatformScaleRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PlatformTasksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the tasks of the user, newest first.</summary>
    /// <param name="status">The status filter.</param>
    /// <param name="type">The type filter.</param>
    /// <param name="perPage">The page size, at most 100.</param>
    /// <param name="cursor">The cursor.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("tasks", Name = "platform.tasks.index")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BackgroundTaskDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] string? status, [FromQuery] string? type, [FromQuery(Name = "per_page")] int? perPage, [FromQuery] string? cursor, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBackgroundTasksQuery(status, type, perPage, cursor), cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["next_cursor"] = result.NextCursor,
            ["has_more"] = result.HasMore,
            ["active_count"] = result.ActiveCount,
            ["concurrent_heavy_jobs"] = result.ConcurrentHeavyJobs,
        };
        var message = await messages.TranslateAsync("scalability.messages.tasks_loaded", "Tasks retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Items, message, meta));
    }

    /// <summary>Shows one task, to poll its progress.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task state.</returns>
    [HttpGet("tasks/{id:guid}", Name = "platform.tasks.show")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType<ApiResponse<BackgroundTaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBackgroundTaskQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("scalability.messages.task_loaded", "Task retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Cancels a pending or running task.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task state.</returns>
    [HttpPost("tasks/{id:guid}/cancel", Name = "platform.tasks.cancel")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType<ApiResponse<BackgroundTaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelBackgroundTaskCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("scalability.messages.task_cancel_requested", "The task will be stopped.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the result of a completed task.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("tasks/{id:guid}/download", Name = "platform.tasks.download")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public Task<IActionResult> Download(Guid id, CancellationToken cancellationToken) => FileAsync(id, errors: false, cancellationToken);

    /// <summary>Downloads the rejected rows of an import.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV report.</returns>
    [HttpGet("tasks/{id:guid}/errors", Name = "platform.tasks.errors")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public Task<IActionResult> Errors(Guid id, CancellationToken cancellationToken) => FileAsync(id, errors: true, cancellationToken);

    /// <summary>Starts a background export.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accepted task.</returns>
    [HttpPost("exports", Name = "platform.exports.start")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [ProducesResponseType<ApiResponse<BackgroundTaskDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Export([FromBody] PlatformExportRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ExportCoreAsync(request, cancellationToken);
    }

    /// <summary>Uploads a CSV and starts a background import.</summary>
    /// <param name="target">"contacts" or "products".</param>
    /// <param name="file">The CSV file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accepted task.</returns>
    [HttpPost("imports", Name = "platform.imports.start")]
    [ModuleAccess(PlatformScaleRoutes.Module)]
    [SuppressMessage("Security Hotspot", "S5693:Allowing requests with excessive content length is security-sensitive", Justification = "A CSV import is bounded to 10 MB.")]
    [RequestSizeLimit(StartImportCommandValidator.MaxBytes + (1024 * 1024))]
    [ProducesResponseType<ApiResponse<BackgroundTaskDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Import([FromForm] string? target, IFormFile? file, CancellationToken cancellationToken)
    {
        var buffer = new MemoryStream();
        await using var disposal = buffer.ConfigureAwait(false);
        if (file is not null)
        {
            await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        var result = await mediator.Send(new StartImportCommand(target, file?.FileName, buffer.ToArray()), cancellationToken).ConfigureAwait(false);
        return await AcceptedTaskAsync(result, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AcceptedTaskAsync(BackgroundTaskDto task, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("scalability.messages.task_accepted", "The task was accepted and runs in the background.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(task, message));
    }

    private async Task<IActionResult> ExportCoreAsync(PlatformExportRequest request, CancellationToken cancellationToken)
    {
        var filter = new DataFilter(request.Search, request.Filter, request.From, request.To);
        var result = await mediator.Send(new StartExportCommand(request.Resource, request.Format, filter), cancellationToken).ConfigureAwait(false);
        return await AcceptedTaskAsync(result, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> FileAsync(Guid id, bool errors, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadTaskFileCommand(id, errors), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
