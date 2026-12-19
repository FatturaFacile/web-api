// <copyright file="DmsFileRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Which files the document manager accepts and what they are.</summary>
public static class DmsFileRules
{
    /// <summary>The largest accepted file, in kilobytes.</summary>
    public const int MaxKilobytes = 25600;

    /// <summary>The largest accepted capture, in kilobytes.</summary>
    public const int MaxCaptureKilobytes = 20480;

    private static readonly byte[] Ole = [0xD0, 0xCF, 0x11, 0xE0];
    private static readonly byte[] Zip = [0x50, 0x4B];

    private static readonly HashSet<string> Previewable = new(["application/pdf", "image/jpeg", "image/png", "image/gif", "image/webp", "text/plain"], StringComparer.Ordinal);

    /// <summary>Gets the extensions of the files the library accepts.</summary>
    public static IReadOnlyList<string> Library { get; } =
        ["pdf", "jpg", "jpeg", "png", "gif", "tif", "tiff", "doc", "docx", "xls", "xlsx", "csv", "txt", "xml", "zip", "eml", "msg"];

    /// <summary>Gets the extensions of the files a capture accepts.</summary>
    public static IReadOnlyList<string> Capture { get; } = ["jpg", "jpeg", "png", "webp", "tif", "tiff"];

    /// <summary>Gets the extension of a file name, lower case and without the dot.</summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>The extension.</returns>
    public static string ExtensionOf(string fileName) => Path.GetExtension(NameOf(fileName)).TrimStart('.').ToLowerInvariant();

    /// <summary>Gets the base name of a client file name, at most 255 characters.</summary>
    /// <param name="fileName">The client file name.</param>
    /// <returns>The name.</returns>
    public static string NameOf(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        var name = fileName.Replace('\\', '/').Split('/')[^1];
        return name.Length > 255 ? name[^255..] : name;
    }

    /// <summary>Gets the content type of a file whose extension is allowed and whose first bytes match it.</summary>
    /// <param name="file">The file.</param>
    /// <param name="allowed">The accepted extensions.</param>
    /// <returns>The content type, or <see langword="null"/> when the file is not accepted.</returns>
    public static string? ContentTypeOf(DmsUpload file, IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(file);
        ArgumentNullException.ThrowIfNull(allowed);
        var extension = ExtensionOf(file.FileName);
        if (!allowed.Contains(extension, StringComparer.Ordinal))
        {
            return null;
        }

        var content = file.Content.Span;
        return extension switch
        {
            "pdf" when content.StartsWith("%PDF"u8) => "application/pdf",
            "jpg" or "jpeg" when content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) => "image/jpeg",
            "png" when content.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]) => "image/png",
            "gif" when content.StartsWith("GIF8"u8) => "image/gif",
            "webp" when content.Length > 12 && content.StartsWith("RIFF"u8) && content[8..12].SequenceEqual("WEBP"u8) => "image/webp",
            "tif" or "tiff" when content.StartsWith((ReadOnlySpan<byte>)[0x49, 0x49, 0x2A, 0x00]) || content.StartsWith((ReadOnlySpan<byte>)[0x4D, 0x4D, 0x00, 0x2A]) => "image/tiff",
            "doc" when content.StartsWith(Ole) => "application/msword",
            "xls" when content.StartsWith(Ole) => "application/vnd.ms-excel",
            "msg" when content.StartsWith(Ole) => "application/vnd.ms-outlook",
            "docx" when content.StartsWith(Zip) => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "xlsx" when content.StartsWith(Zip) => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "zip" when content.StartsWith(Zip) => "application/zip",
            "csv" when IsText(content) => "text/csv",
            "txt" when IsText(content) => "text/plain",
            "xml" when IsText(content) => "application/xml",
            "eml" when IsText(content) => "message/rfc822",
            _ => null,
        };
    }

    /// <summary>Tells whether a browser can show a content type inline without running anything.</summary>
    /// <param name="contentType">The content type.</param>
    /// <returns>True for PDF files, pictures and plain text.</returns>
    public static bool IsPreviewable(string contentType) => Previewable.Contains(contentType);

    private static bool IsText(ReadOnlySpan<byte> content) => content.Length > 0 && !content.Contains((byte)0);
}
