// <copyright file="SpreadsheetUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DataExport;

namespace FatturaFacile.Api.DataExport;

/// <summary>The multipart form of an upload.</summary>
public static class SpreadsheetUpload
{
    /// <summary>The largest request, in bytes.</summary>
    public const long MaxRequestBytes = SpreadsheetImport.MaxBytes + (1024 * 1024);

    private const string Prefix = "mapping[";

    /// <summary>Reads the "mapping[field]=header" entries.</summary>
    /// <param name="form">The form.</param>
    /// <returns>The mapping.</returns>
    public static IReadOnlyDictionary<string, string> Mapping(IFormCollection form)
    {
        ArgumentNullException.ThrowIfNull(form);
        return form
            .Where(p => p.Key.StartsWith(Prefix, StringComparison.Ordinal) && p.Key[^1] == ']')
            .ToDictionary(p => p.Key[Prefix.Length..^1], p => p.Value.ToString(), StringComparer.Ordinal);
    }

    /// <summary>Reads the file of the form.</summary>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content, empty without a file.</returns>
    public static async Task<ReadOnlyMemory<byte>> ContentAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return ReadOnlyMemory<byte>.Empty;
        }

        var buffer = new MemoryStream();
        await using (buffer.ConfigureAwait(false))
        {
            await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
            return buffer.ToArray();
        }
    }
}
