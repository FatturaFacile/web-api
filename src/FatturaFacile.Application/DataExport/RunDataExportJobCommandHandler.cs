// <copyright file="RunDataExportJobCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Builds an export, provided its requester may still export.</summary>
/// <param name="jobs">The exports.</param>
/// <param name="gate">The module access.</param>
/// <param name="builder">The CSV builder.</param>
/// <param name="archive">The archive builder.</param>
/// <param name="files">The file store.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
/// <param name="logger">The logger.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one run, injected.")]
public sealed partial class RunDataExportJobCommandHandler(
    IRepository<DataExportJob> jobs,
    IModuleAccessGate gate,
    DataExportBuilder builder,
    AccountantArchiveBuilder archive,
    IDataExportFileStore files,
    ITenantProvider tenants,
    DataExportAudit audit,
    IUnitOfWork unitOfWork,
    TimeProvider time,
    ILogger<RunDataExportJobCommandHandler> logger)
    : IRequestHandler<RunDataExportJobCommand, bool>
{
    /// <summary>How long a file is kept, in days.</summary>
    public const int RetentionDays = 7;

    private const string Module = "exports";

    private const int MaxError = 1000;

    /// <inheritdoc/>
    public Task<bool> Handle(RunDataExportJobCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    [LoggerMessage(EventId = 6330, Level = LogLevel.Error, Message = "Data export {JobId} failed")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid jobId);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Every failure is recorded on the export and logged.")]
    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var job = await jobs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (job is null || !string.Equals(job.Status, DataExportStatuses.Queued, StringComparison.Ordinal))
        {
            return false;
        }

        // The concurrency token lets only one worker claim the export.
        job.Status = DataExportStatuses.Running;
        job.StartedAt = time.GetUtcNow().UtcDateTime;
        jobs.Update(job);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        DataExportFile? file = null;
        string? path = null;
        string? error = null;
        try
        {
            if (!await gate.AllowsAsync(job.UserId, tenants.TenantId, Module, ModuleAccessLevel.Write, cancellationToken).ConfigureAwait(false))
            {
                error = "The user who requested the export is no longer allowed to export data.";
            }
            else
            {
                file = string.Equals(job.Dataset, DataExportDatasets.AccountantArchive, StringComparison.Ordinal)
                    ? await archive.BuildAsync(job.PeriodFrom!.Value, job.PeriodTo!.Value, cancellationToken).ConfigureAwait(false)
                    : await builder.CsvAsync(job.Dataset, job.PeriodFrom, job.PeriodTo, cancellationToken).ConfigureAwait(false);
                path = $"{tenants.TenantId:N}/{job.Id:N}{Path.GetExtension(file.FileName)}";
                await files.SaveAsync(path, file.Content, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailed(logger, exception, job.Id);
            error = exception is DomainException ? exception.Message : "The export failed.";
        }

        var now = time.GetUtcNow().UtcDateTime;
        job.CompletedAt = now;
        job.Error = error is { Length: > MaxError } ? error[..MaxError] : error;
        job.Status = error is null ? DataExportStatuses.Completed : DataExportStatuses.Failed;
        if (error is null && file is not null)
        {
            job.FileName = file.FileName;
            job.ContentType = file.ContentType;
            job.StoragePath = path;
            job.SizeBytes = file.Content.Length;
            job.RowCount = file.RowCount;
            job.ExpiresAt = now.AddDays(RetentionDays);
        }

        jobs.Update(job);
        await audit.AppendAsync(error is null ? DataExportAudit.Completed : DataExportAudit.Failed, job.Id.ToString("D"), details: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
