// <copyright file="PlatformExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Writes a whole filtered dataset to a stream in keyset chunks.</summary>
public static class PlatformExporter
{
    private const int Chunk = 1000;

    /// <summary>Writes the rows.</summary>
    /// <param name="source">The dataset.</param>
    /// <param name="filter">The filters.</param>
    /// <param name="format">The format.</param>
    /// <param name="output">The target.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>How many rows were written.</returns>
    public static Task<int> WriteAsync(PlatformDataSource source, DataFilter filter, string format, Stream output, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        return WriteCoreAsync(source, filter, format, output, cancellationToken);
    }

    private static async Task<int> WriteCoreAsync(PlatformDataSource source, DataFilter filter, string format, Stream output, CancellationToken cancellationToken)
    {
        var writer = new PlatformRowWriter(output, format, source.Columns);
        await writer.BeginAsync(cancellationToken).ConfigureAwait(false);
        var count = 0;
        Guid? last = null;
        IReadOnlyList<(Guid Id, object?[] Cells)> rows;
        do
        {
            rows = await source.AfterAsync(filter, last, descending: false, Chunk, cancellationToken).ConfigureAwait(false);
            foreach (var (id, cells) in rows)
            {
                await writer.RowAsync(cells, cancellationToken).ConfigureAwait(false);
                last = id;
            }

            count += rows.Count;
        }
        while (rows.Count == Chunk);

        await writer.EndAsync(cancellationToken).ConfigureAwait(false);
        return count;
    }
}
