// <copyright file="EvidenceFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>The accepted evidence formats. The content type follows the extension, never the client.</summary>
public static class EvidenceFormats
{
    /// <summary>The largest accepted file.</summary>
    public const int MaxBytes = 10240 * 1024;

    private static readonly Dictionary<string, string> Types = new(StringComparer.Ordinal)
    {
        ["jpg"] = "image/jpeg",
        ["jpeg"] = "image/jpeg",
        ["png"] = "image/png",
        ["webp"] = "image/webp",
        ["pdf"] = "application/pdf",
        ["doc"] = "application/msword",
        ["docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        ["xls"] = "application/vnd.ms-excel",
        ["xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        ["ppt"] = "application/vnd.ms-powerpoint",
        ["pptx"] = "application/vnd.openxmlformats-officedocument.presentationml.presentation",
        ["txt"] = "text/plain",
        ["csv"] = "text/csv",
    };

    /// <summary>Reads the lower case extension of a file name.</summary>
    /// <param name="fileName">The name.</param>
    /// <returns>The extension without the dot.</returns>
    public static string Extension(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        var dot = fileName.AsSpan().LastIndexOf('.');
        return dot < 0 ? string.Empty : fileName[(dot + 1)..].ToLowerInvariant();
    }

    /// <summary>Finds the content type of an accepted file.</summary>
    /// <param name="fileName">The name.</param>
    /// <returns>The content type, or null when the extension is not accepted.</returns>
    public static string? MimeTypeOf(string fileName) => Types.GetValueOrDefault(Extension(fileName));

    /// <summary>Checks that an image or PDF starts with its signature, since those can be shown inline.</summary>
    /// <param name="mimeType">The content type.</param>
    /// <param name="content">The content.</param>
    /// <returns>Whether the content fits the type.</returns>
    public static bool Matches(string mimeType, ReadOnlySpan<byte> content) => mimeType switch
    {
        "image/jpeg" => content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]),
        "image/png" => content.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]),
        "image/webp" => content.Length >= 12 && content.StartsWith("RIFF"u8) && content[8..].StartsWith("WEBP"u8),
        "application/pdf" => content.StartsWith("%PDF-"u8),
        _ => true,
    };

    /// <summary>Removes any directory from a file name and bounds its length.</summary>
    /// <param name="fileName">The name sent by the client.</param>
    /// <returns>The name kept as metadata.</returns>
    public static string SafeName(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        var name = fileName[(fileName.LastIndexOfAny(['/', '\\']) + 1)..];
        name = string.Concat(name.Where(c => !char.IsControl(c)));
        return name.Length <= 250 ? name : name[^250..];
    }
}
