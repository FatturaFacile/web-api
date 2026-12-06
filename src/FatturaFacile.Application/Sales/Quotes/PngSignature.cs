// <copyright file="PngSignature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Validation of a drawn signature: a base64 PNG image (optionally prefixed by "data:image/png;base64,") with a size cap
/// (Laravel "PngSignature" rule).
/// </summary>
public static class PngSignature
{
    /// <summary>
    /// The largest accepted image, in kilobytes.
    /// </summary>
    public const int MaxKilobytes = 512;

    private const string DataUriPrefix = "data:image/png;base64,";
    private const int BytesPerKilobyte = 1024;
    private const int Base64CharsPerThreeBytes = 4;
    private const int ThreeBytes = 3;
    private const int MaxBytes = MaxKilobytes * BytesPerKilobyte;
    private const int MaxChars = ((MaxBytes + ThreeBytes - 1) / ThreeBytes * Base64CharsPerThreeBytes) + Base64CharsPerThreeBytes;

    private static ReadOnlySpan<byte> Magic => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    /// <summary>
    /// Determines whether a value is a PNG image in base64 within the size cap.
    /// </summary>
    /// <param name="value">The signature, with or without the data URI prefix.</param>
    /// <returns><see langword="true"/> when the value decodes to a PNG of at most <see cref="MaxKilobytes"/> KB.</returns>
    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var payload = value.Trim();
        if (payload.StartsWith(DataUriPrefix, StringComparison.Ordinal))
        {
            payload = payload[DataUriPrefix.Length..];
        }

        if (payload.Length > MaxChars)
        {
            return false;
        }

        var buffer = new byte[(payload.Length / Base64CharsPerThreeBytes * ThreeBytes) + ThreeBytes];
        return Convert.TryFromBase64String(payload, buffer, out var written)
            && written <= MaxBytes
            && buffer.AsSpan(0, written).StartsWith(Magic);
    }
}
