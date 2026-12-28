// <copyright file="DownloadDatasetCsvCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Builds the CSV of a dataset.</summary>
/// <param name="builder">The builder.</param>
/// <param name="audit">The audit.</param>
public sealed class DownloadDatasetCsvCommandHandler(DataExportBuilder builder, DataExportAudit audit)
    : IRequestHandler<DownloadDatasetCsvCommand, DataExportFile>
{
    /// <inheritdoc/>
    public Task<DataExportFile> Handle(DownloadDatasetCsvCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataExportFile> HandleCoreAsync(DownloadDatasetCsvCommand request, CancellationToken cancellationToken)
    {
        var file = await builder
            .CsvAsync(request.Dataset, DataExportDates.Parse(request.From), DataExportDates.Parse(request.To), cancellationToken)
            .ConfigureAwait(false);
        await audit.AppendAsync(
            DataExportAudit.DatasetDownloaded,
            request.Dataset,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["rows"] = file.RowCount, ["from"] = request.From, ["to"] = request.To },
            cancellationToken).ConfigureAwait(false);
        return file;
    }
}
