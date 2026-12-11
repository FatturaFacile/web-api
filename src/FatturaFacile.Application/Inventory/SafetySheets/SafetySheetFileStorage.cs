// <copyright file="SafetySheetFileStorage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// Names and moves the files of the safety data sheets (the legacy "SafetyDataSheetService" file handling).
/// </summary>
/// <param name="store">The file store.</param>
public sealed partial class SafetySheetFileStorage(ISafetySheetFileStore store)
{
    private const string FallbackName = "safety-data-sheet.pdf";
    private const int MaxNameLength = 200;

    [GeneratedRegex("[^A-Za-z0-9._-]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UnsafeCharacters { get; }

    /// <summary>
    /// Reduces a client file name to a safe one: the base name, with every character outside letters, digits, dot, underscore and
    /// hyphen replaced by an underscore, at most 200 characters.
    /// </summary>
    /// <param name="fileName">The client file name.</param>
    /// <returns>The safe file name ("safety-data-sheet.pdf" when nothing is left).</returns>
    public static string Sanitize(string? fileName)
    {
        var normalized = (fileName ?? string.Empty).Replace('\\', '/');
        var baseName = normalized[(normalized.LastIndexOf(Path.AltDirectorySeparatorChar.ToString(), StringComparison.Ordinal) + 1)..];
        var cleaned = UnsafeCharacters.Replace(baseName, "_");
        return cleaned.Length == 0 ? FallbackName : cleaned[..Math.Min(cleaned.Length, MaxNameLength)];
    }

    /// <summary>
    /// Builds the storage directory of the revisions of a sheet: "safety-data-sheets/{tenant}/{sheet}".
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="sheetId">The sheet.</param>
    /// <returns>The relative directory.</returns>
    public static string DirectoryOf(Guid? tenantId, Guid sheetId) =>
        string.Join(Path.AltDirectorySeparatorChar, "safety-data-sheets", tenantId?.ToString("D") ?? string.Empty, sheetId.ToString("D"));

    /// <summary>
    /// Writes a file under a directory with a unique prefix.
    /// </summary>
    /// <param name="directory">The relative directory.</param>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Where and how the file was stored.</returns>
    public Task<StoredSafetySheetFile> SaveAsync(string directory, SafetySheetFile file, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentNullException.ThrowIfNull(file);
        return SaveCoreAsync(directory, file, cancellationToken);
    }

    /// <summary>
    /// Reads a stored file.
    /// </summary>
    /// <param name="path">The relative storage path.</param>
    /// <param name="fileName">The file name to answer with.</param>
    /// <param name="mimeType">The MIME type to answer with.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    /// <exception cref="EntityNotFoundException">The file is no longer in the store (404).</exception>
    public Task<SafetySheetFile> LoadAsync(string path, string fileName, string mimeType, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return LoadCoreAsync(path, fileName, mimeType, cancellationToken);
    }

    private async Task<StoredSafetySheetFile> SaveCoreAsync(string directory, SafetySheetFile file, CancellationToken cancellationToken)
    {
        var name = Sanitize(file.FileName);
        var path = directory.TrimEnd(Path.AltDirectorySeparatorChar) + Path.AltDirectorySeparatorChar + Guid.CreateVersion7().ToString("D") + "_" + name;
        await store.SaveAsync(path, file.Content, cancellationToken).ConfigureAwait(false);
        var mime = string.IsNullOrWhiteSpace(file.ContentType) ? SafetySheetUploadRules.PdfMimeType : file.ContentType;
        return new StoredSafetySheetFile(name, mime, file.Content.Length, path);
    }

    private async Task<SafetySheetFile> LoadCoreAsync(string path, string fileName, string mimeType, CancellationToken cancellationToken)
    {
        var content = await store.ReadAsync(path, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException("Safety data sheet file not found.");
        return new SafetySheetFile(fileName, mimeType, content);
    }
}
