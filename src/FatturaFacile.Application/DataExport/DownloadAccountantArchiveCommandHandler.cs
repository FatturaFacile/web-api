// <copyright file="DownloadAccountantArchiveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Builds the accountant archive.</summary>
/// <param name="builder">The builder.</param>
/// <param name="audit">The audit.</param>
public sealed class DownloadAccountantArchiveCommandHandler(AccountantArchiveBuilder builder, DataExportAudit audit)
    : IRequestHandler<DownloadAccountantArchiveCommand, DataExportFile>
{
    /// <inheritdoc/>
    public Task<DataExportFile> Handle(DownloadAccountantArchiveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataExportFile> HandleCoreAsync(DownloadAccountantArchiveCommand request, CancellationToken cancellationToken)
    {
        var file = await builder
            .BuildAsync(DataExportDates.Parse(request.From)!.Value, DataExportDates.Parse(request.To)!.Value, cancellationToken)
            .ConfigureAwait(false);
        await audit.AppendAsync(
            DataExportAudit.ArchiveDownloaded,
            "accountant_archive",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["documents"] = file.RowCount, ["from"] = request.From, ["to"] = request.To },
            cancellationToken).ConfigureAwait(false);
        return file;
    }
}
