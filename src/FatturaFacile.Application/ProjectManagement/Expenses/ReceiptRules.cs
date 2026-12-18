// <copyright file="ReceiptRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>The files accepted as receipts: images and PDF, checked by their content.</summary>
public static class ReceiptRules
{
    /// <summary>The largest receipt in kilobytes.</summary>
    public const int MaxKilobytes = 10240;

    /// <summary>Reads the extension of a file name, in lower case, without the dot.</summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>The extension.</returns>
    public static string ExtensionOf(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        return Path.GetExtension(NameOf(fileName)).TrimStart('.').ToLowerInvariant();
    }

    /// <summary>Strips the folders of a file name and cuts it to 255 characters.</summary>
    /// <param name="fileName">The file name as sent.</param>
    /// <returns>The name.</returns>
    public static string NameOf(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        var name = fileName.Replace('\\', '/').Split('/')[^1];
        return name.Length > 255 ? name[^255..] : name;
    }

    /// <summary>Finds the media type of a receipt when its extension and content agree.</summary>
    /// <param name="file">The upload.</param>
    /// <returns>The media type, or <see langword="null"/> for a file that is not accepted.</returns>
    public static string? ContentTypeOf(ReceiptUpload file)
    {
        ArgumentNullException.ThrowIfNull(file);
        var content = file.Content.Span;
        return ExtensionOf(file.FileName) switch
        {
            "pdf" when content.StartsWith("%PDF"u8) => "application/pdf",
            "jpg" or "jpeg" when content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) => "image/jpeg",
            "png" when content.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]) => "image/png",
            "webp" when content.Length > 12 && content.StartsWith("RIFF"u8) && content[8..12].SequenceEqual("WEBP"u8) => "image/webp",
            _ => null,
        };
    }

    /// <summary>Finds the media type for a stored receipt from its name.</summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>The media type.</returns>
    public static string ContentTypeOfName(string fileName) => ExtensionOf(fileName) switch
    {
        "pdf" => "application/pdf",
        "jpg" or "jpeg" => "image/jpeg",
        "png" => "image/png",
        "webp" => "image/webp",
        _ => "application/octet-stream",
    };
}
