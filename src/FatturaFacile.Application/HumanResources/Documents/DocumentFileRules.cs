// <copyright file="DocumentFileRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>
/// Which files the personnel file accepts. The content type is decided by the server from the extension, and the first bytes
/// must agree with it.
/// </summary>
public static class DocumentFileRules
{
    /// <summary>The largest accepted size, in kilobytes.</summary>
    public const int MaxKilobytes = 20480;

    private static readonly byte[] Ole = [0xD0, 0xCF, 0x11, 0xE0];

    private static readonly byte[] Zip = [0x50, 0x4B];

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
        var normalized = fileName.Replace('\\', '/');
        var name = normalized.Split('/')[^1];
        return name.Length > 255 ? name[^255..] : name;
    }

    /// <summary>Gets the content type of an accepted file.</summary>
    /// <param name="file">The file.</param>
    /// <returns>The content type, or <see langword="null"/> when the file is not accepted.</returns>
    public static string? ContentTypeOf(EmployeeDocumentUpload file)
    {
        ArgumentNullException.ThrowIfNull(file);
        var content = file.Content.Span;
        return ExtensionOf(file.FileName) switch
        {
            "pdf" when content.StartsWith("%PDF"u8) => "application/pdf",
            "jpg" or "jpeg" when content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) => "image/jpeg",
            "png" when content.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]) => "image/png",
            "doc" when content.StartsWith(Ole) => "application/msword",
            "docx" when content.StartsWith(Zip) => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "odt" when content.StartsWith(Zip) => "application/vnd.oasis.opendocument.text",
            "txt" when content.Length > 0 && !content.Contains((byte)0) => "text/plain",
            _ => null,
        };
    }
}
