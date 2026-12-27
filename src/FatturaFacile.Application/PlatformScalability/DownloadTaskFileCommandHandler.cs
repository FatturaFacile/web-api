// <copyright file="DownloadTaskFileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Domain.PlatformScalability;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Reads a stored file of a task of the user.</summary>
/// <param name="finder">The finder.</param>
/// <param name="files">The files.</param>
/// <param name="ledger">The ledger.</param>
public sealed class DownloadTaskFileCommandHandler(BackgroundTaskFinder finder, IDataExportFileStore files, IAuditLedger ledger)
    : IRequestHandler<DownloadTaskFileCommand, PlatformFileDto>
{
    /// <inheritdoc/>
    public Task<PlatformFileDto> Handle(DownloadTaskFileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PlatformFileDto> HandleCoreAsync(DownloadTaskFileCommand request, CancellationToken cancellationToken)
    {
        var task = await finder.OwnAsync(request.Id, cancellationToken).ConfigureAwait(false);
        string path;
        string name;
        string mime;
        if (request.Errors)
        {
            path = task.ErrorReportPath ?? throw PlatformScaleErrors.NotReady();
            name = $"errors-{task.Id:D}.csv";
            mime = PlatformRowWriter.ContentType("csv");
        }
        else
        {
            if (!string.Equals(task.Status, BackgroundTaskStatuses.Completed, StringComparison.Ordinal) || task.ArtifactPath is null)
            {
                throw PlatformScaleErrors.NotReady();
            }

            path = task.ArtifactPath;
            name = task.ArtifactName ?? "download";
            mime = task.ArtifactMime ?? "application/octet-stream";
        }

        var content = await files.ReadAsync(path, cancellationToken).ConfigureAwait(false) ?? throw PlatformScaleErrors.ArtifactGone();
        await ledger.AppendAsync(PlatformScaleAudit.Entry(PlatformScaleAudit.Downloaded, task.Id), cancellationToken).ConfigureAwait(false);
        return new PlatformFileDto(name, mime, content);
    }
}
