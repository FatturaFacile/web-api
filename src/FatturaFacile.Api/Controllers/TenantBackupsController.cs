// <copyright file="TenantBackupsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TenantBackups;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The manual backups of the data of the current tenant, module "system" (Laravel "TenantBackupController"). Every query is scoped to the
/// tenant, so the backups of other tenants are not found.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/system/backups")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TenantBackupsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The access module of the system administration.</summary>
    public const string Module = "system";

    private const int DefaultPerPage = 1000;

    /// <summary>Lists the backups of the tenant, newest first; page with "page" and "per_page" (1000 by default).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of backups, or the distinct values of a column.</returns>
    [HttpGet(Name = "system.backups.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TenantBackupDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTenantBackupsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("backup.messages.listed", "Backups retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a backup of the data of the tenant. There is no queue worker yet, so the archive is built inside the request and the
    /// answer (202) already carries the final state, "completed" or "failed". Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 with the backup.</returns>
    [HttpPost(Name = "system.backups.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [EnableRateLimiting(RateLimitingSettings.SensitiveSystemPolicy)]
    [ProducesResponseType<ApiResponse<TenantBackupDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Store(CancellationToken cancellationToken)
    {
        var backup = await mediator.Send(new CreateTenantBackupCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("backup.messages.queued", "Backup queued successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(backup, message));
    }

    /// <summary>
    /// Restores the tenant from a ZIP the user uploads, such as a backup downloaded earlier: the current data is replaced. Multipart
    /// form with the "file" (ZIP, 25 MB at most). A safety snapshot of the current state is taken first. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="file">The ZIP.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was restored.</returns>
    [HttpPost("restore-upload", Name = "system.backups.restore-upload")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [EnableRateLimiting(RateLimitingSettings.SensitiveSystemPolicy)]
#pragma warning disable S5693 // The upload is a ZIP of 25 MB at most, validated by the command.
    [RequestSizeLimit(30 * 1024 * 1024)]
#pragma warning restore S5693
    [ProducesResponseType<ApiResponse<TenantRestoreSummary>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> RestoreUpload(IFormFile? file, CancellationToken cancellationToken)
    {
        ReadOnlyMemory<byte>? content = null;
        if (file is { Length: > 0 and <= RestoreUploadedBackupCommandValidator.MaxFileBytes }
            && string.Equals(Path.GetExtension(file.FileName), ".zip", StringComparison.OrdinalIgnoreCase))
        {
            await using var stream = new MemoryStream((int)file.Length);
            await file.CopyToAsync(stream, cancellationToken).ConfigureAwait(false);
            content = stream.ToArray();
        }

        var summary = await mediator.Send(new RestoreUploadedBackupCommand(content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("backup.messages.restored", "Backup restored successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }

    /// <summary>Reads the backup and disaster recovery status of the tenant against the recovery point objective.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status.</returns>
    [HttpGet("status", Name = "system.backups.status")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BackupStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Status(CancellationToken cancellationToken)
    {
        var status = await mediator.Send(new GetBackupStatusQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("backup.messages.retrieved", "Backup retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, message));
    }

    /// <summary>Shows a backup of the tenant.</summary>
    /// <param name="id">The backup.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The backup with its state and its download link.</returns>
    [HttpGet("{id:guid}", Name = "system.backups.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TenantBackupDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var backup = await mediator.Send(new GetTenantBackupQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("backup.messages.retrieved", "Backup retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(backup, message));
    }

    /// <summary>Deletes a backup and its archive; a backup that is being generated is a 409.</summary>
    /// <param name="id">The backup.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer with a message.</returns>
    [HttpDelete("{id:guid}", Name = "system.backups.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteTenantBackupCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("backup.messages.deleted", "Backup deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Downloads the plain, restorable ZIP of a completed backup (the archive is encrypted at rest). A backup that is not completed is a
    /// 409, one whose archive is gone a 404.
    /// </summary>
    /// <param name="id">The backup.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ZIP.</returns>
    [HttpGet("{id:guid}/download", Name = "system.backups.download")]
    [ModuleAccess(Module)]
    [EnableRateLimiting(RateLimitingSettings.SensitiveSystemPolicy)]
    [Produces("application/zip", "application/json")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadTenantBackupQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), "application/zip", file.FileName);
    }

    /// <summary>
    /// Restores the tenant from one of its completed backups: the current data is replaced, after a safety snapshot of the current
    /// state. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The backup.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was restored.</returns>
    [HttpPost("{id:guid}/restore", Name = "system.backups.restore")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [EnableRateLimiting(RateLimitingSettings.SensitiveSystemPolicy)]
    [ProducesResponseType<ApiResponse<TenantRestoreSummary>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Restore(Guid id, CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(new RestoreTenantBackupCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("backup.messages.restored", "Backup restored successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }
}
