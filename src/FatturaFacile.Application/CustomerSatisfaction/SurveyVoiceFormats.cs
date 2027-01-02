// <copyright file="SurveyVoiceFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The accepted audio types of a voice note and the extension each is stored with.
/// </summary>
public static class SurveyVoiceFormats
{
    private static readonly (string ContentType, string Extension)[] Formats =
    [
        ("audio/webm", "webm"), ("audio/ogg", "ogg"), ("audio/mpeg", "mp3"), ("audio/mp4", "mp4"),
        ("audio/x-m4a", "m4a"), ("audio/wav", "wav"), ("audio/x-wav", "wav"), ("video/webm", "webm"),
    ];

    /// <summary>The extension of a content type, ignoring its parameters.</summary>
    /// <param name="contentType">The content type.</param>
    /// <returns>The extension, or null when the type is not accepted.</returns>
    public static string? ExtensionOf(string? contentType)
    {
        var type = (contentType ?? string.Empty).Split(';')[0].Trim();
        return Array.Find(Formats, f => string.Equals(f.ContentType, type, StringComparison.OrdinalIgnoreCase)).Extension;
    }

    /// <summary>The content type of a stored file.</summary>
    /// <param name="path">The stored path.</param>
    /// <returns>The content type.</returns>
    public static string ContentTypeOf(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        var extension = Path.GetExtension(path).TrimStart('.');
        return Array.Find(Formats, f => string.Equals(f.Extension, extension, StringComparison.OrdinalIgnoreCase)).ContentType ?? "application/octet-stream";
    }
}
