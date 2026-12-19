// <copyright file="ExpenseReceiptRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Expenses;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The rules of the receipt files: the accepted types and the size.</summary>
public static class ExpenseReceiptRules
{
    /// <summary>The largest accepted file, in kilobytes.</summary>
    public const int MaxKilobytes = 10240;

    /// <summary>The longest accepted text of the OCR.</summary>
    public const int MaxOcrTextLength = 20000;

    /// <summary>Gets the accepted extensions.</summary>
    public static IReadOnlyList<string> Extensions { get; } = ["jpg", "jpeg", "png", "webp", "heic", "pdf", "txt"];

    /// <summary>Finds the content type of a file by its extension and its first bytes.</summary>
    /// <param name="file">The uploaded file.</param>
    /// <returns>The content type, or null when the file is not an accepted receipt.</returns>
    public static string? ContentTypeOf(ReceiptUpload file)
    {
        ArgumentNullException.ThrowIfNull(file);
        var content = file.Content.Span;
        return ReceiptRules.ExtensionOf(file.FileName) switch
        {
            "pdf" when content.StartsWith("%PDF"u8) => "application/pdf",
            "jpg" or "jpeg" when content.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) => "image/jpeg",
            "png" when content.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]) => "image/png",
            "webp" when content.Length > 12 && content.StartsWith("RIFF"u8) && content[8..12].SequenceEqual("WEBP"u8) => "image/webp",
            "heic" when content.Length > 12 && content[4..8].SequenceEqual("ftyp"u8) => "image/heic",
            "txt" when !content.Contains((byte)0) => "text/plain",
            _ => null,
        };
    }
}
