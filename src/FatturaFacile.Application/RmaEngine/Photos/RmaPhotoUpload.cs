// <copyright file="RmaPhotoUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Photos;

/// <summary>
/// One uploaded evidence photo.
/// </summary>
/// <param name="Name">The name of the file the client sent.</param>
/// <param name="ContentType">The content type the client sent.</param>
/// <param name="Content">The content.</param>
public sealed record RmaPhotoUpload(string Name, string ContentType, ReadOnlyMemory<byte> Content)
{
    /// <summary>The largest photo, in kilobytes.</summary>
    public const int MaxKilobytes = 8192;

    /// <summary>The most photos of one upload.</summary>
    public const int MaxFiles = 10;

    private static readonly Dictionary<string, string> Extensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = "jpg",
        ["image/png"] = "png",
        ["image/gif"] = "gif",
        ["image/webp"] = "webp",
    };

    /// <summary>
    /// Gets the extension of a content type.
    /// </summary>
    /// <param name="contentType">The content type.</param>
    /// <returns>The extension, or <see langword="null"/> when the content type is not an accepted image.</returns>
    public static string? ExtensionOf(string? contentType) =>
        contentType is not null && Extensions.TryGetValue(contentType, out var extension) ? extension : null;

    /// <summary>
    /// Gets the content type of an extension.
    /// </summary>
    /// <param name="extension">The extension, without the dot.</param>
    /// <returns>The content type; "application/octet-stream" for an unknown extension.</returns>
    public static string ContentTypeOf(string extension) =>
        Extensions.FirstOrDefault(e => string.Equals(e.Value, extension, StringComparison.OrdinalIgnoreCase)).Key ?? "application/octet-stream";
}
