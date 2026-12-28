// <copyright file="DataExportBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>Builds the CSV of a dataset.</summary>
/// <param name="datasets">The datasets.</param>
public sealed class DataExportBuilder(ReportingDatasets datasets)
{
    /// <summary>The most rows of one file.</summary>
    public const int MaxRows = 200_000;

    private const int PageSize = 1000;

    /// <summary>Builds the file.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">There are too many rows.</exception>
    public async Task<DataExportFile> CsvAsync(string dataset, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var columns = ReportingDatasets.Columns(dataset);
        if (await datasets.CountAsync(dataset, from, to, cancellationToken).ConfigureAwait(false) > MaxRows)
        {
            throw DataExportErrors.TooLarge();
        }

        var rows = new List<object?[]>();
        IReadOnlyList<object?[]> page;
        do
        {
            page = await datasets.RowsAsync(dataset, from, to, rows.Count, PageSize, cancellationToken).ConfigureAwait(false);
            rows.AddRange(page);
        }
        while (page.Count == PageSize);

        return new DataExportFile(dataset + ".csv", DataExportCsv.ContentType, DataExportCsv.Write(columns, rows), rows.Count);
    }
}
