// <copyright file="UploadedFileReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Purchases.PassiveInvoices;

namespace FatturaFacile.Api.Purchases;

/// <summary>
/// Reads an uploaded FatturaPA file as UTF-8 text.
/// </summary>
public static class UploadedFileReader
{
    /// <summary>
    /// Reads the file, up to one byte more than the accepted size so the validator can refuse an oversized one.
    /// </summary>
    /// <param name="file">The uploaded file, or <see langword="null"/> when the request has none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text without byte order mark, or <see langword="null"/> when there is no file.</returns>
    public static async Task<string?> ReadAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        var length = (int)Math.Min(file.Length, PassiveInvoiceFileLimits.MaxBytes + 1L);
        var buffer = new byte[length];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return Encoding.UTF8.GetString(buffer).TrimStart((char)0xFEFF);
    }
}
