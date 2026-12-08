// <copyright file="UploadedBytesReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.PassiveInvoices;

namespace FatturaFacile.Api.Sdi;

/// <summary>
/// Reads an uploaded binary file: a signed envelope must not be decoded as text.
/// </summary>
public static class UploadedBytesReader
{
    /// <summary>
    /// Reads the file, up to one byte more than the accepted size so the validator can refuse an oversized one.
    /// </summary>
    /// <param name="file">The uploaded file, or <see langword="null"/> when the request has none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes, or <see langword="null"/> when there is no file.</returns>
    public static async Task<ReadOnlyMemory<byte>?> ReadAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        var buffer = new byte[(int)Math.Min(file.Length, PassiveInvoiceFileLimits.MaxBytes + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return buffer;
    }
}
