// <copyright file="DocumentLogo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Settings;

/// <summary>
/// Validates and normalises the logo of a document template. The real content decides the type (PNG or JPEG signature),
/// so an SVG or a script renamed to ".png" cannot get through.
/// </summary>
public static class DocumentLogo
{
    /// <summary>
    /// The maximum size of the decoded image, in bytes (512 KB).
    /// </summary>
    public const int MaxBytes = 524288;

    /// <summary>
    /// The maximum length of the base64 text accepted by the API.
    /// </summary>
    public const int MaxBase64Length = 800000;

    private static readonly (byte[] Signature, string Mime)[] Signatures =
    [
        ([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], "image/png"),
        ([0xFF, 0xD8, 0xFF], "image/jpeg"),
    ];

    /// <summary>
    /// Builds the "data:" URI of a base64 image.
    /// </summary>
    /// <param name="base64">The base64 text of the image.</param>
    /// <param name="dataUri">The data URI when the image is valid.</param>
    /// <returns><see langword="true"/> for a non-empty PNG or JPEG of at most <see cref="MaxBytes"/>.</returns>
    public static bool TryCreateDataUri(string? base64, out string? dataUri)
    {
        dataUri = null;
        if (string.IsNullOrEmpty(base64))
        {
            return false;
        }

        var buffer = new byte[(base64.Length * 3 / 4) + 3];
        if (!Convert.TryFromBase64String(base64, buffer, out var written) || written == 0 || written > MaxBytes)
        {
            return false;
        }

        var content = buffer.AsSpan(0, written);
        var mime = DetectMime(content);
        if (mime is null)
        {
            return false;
        }

        dataUri = $"data:{mime};base64,{Convert.ToBase64String(content)}";
        return true;
    }

    private static string? DetectMime(ReadOnlySpan<byte> content)
    {
        foreach (var (signature, mime) in Signatures)
        {
            if (content.StartsWith(signature))
            {
                return mime;
            }
        }

        return null;
    }
}
