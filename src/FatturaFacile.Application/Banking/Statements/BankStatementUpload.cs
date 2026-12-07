// <copyright file="BankStatementUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// The limits of a statement upload and the reading of its "auto_reconcile" flag.
/// </summary>
public static class BankStatementUpload
{
    /// <summary>
    /// The largest file accepted, in bytes.
    /// </summary>
    public const int MaxBytes = 10 * 1024 * 1024;

    /// <summary>
    /// The maximum length of a file name.
    /// </summary>
    public const int FileNameMaxLength = 255;

    private static readonly string[] TrueTexts = ["1", "true", "on"];
    private static readonly string[] FalseTexts = ["0", "false", "off"];

    /// <summary>
    /// Reads a boolean flag the way Laravel does ("true", "false", "1", "0", "on" and "off").
    /// </summary>
    /// <param name="raw">The text that was sent.</param>
    /// <param name="value">The flag.</param>
    /// <returns><see langword="true"/> when the text is a boolean.</returns>
    public static bool TryReadFlag(string? raw, out bool value)
    {
        var text = raw?.Trim().ToLowerInvariant();
        value = text is not null && TrueTexts.Contains(text, StringComparer.Ordinal);
        return value || (text is not null && FalseTexts.Contains(text, StringComparer.Ordinal));
    }

    /// <summary>
    /// Tells whether the lines of the upload are reconciled right after the import: unless the flag says otherwise, they are.
    /// </summary>
    /// <param name="upload">The upload.</param>
    /// <returns><see langword="true"/> to reconcile.</returns>
    public static bool ShouldReconcile(IBankStatementUpload upload)
    {
        ArgumentNullException.ThrowIfNull(upload);
        return upload.AutoReconcile is null || !TryReadFlag(upload.AutoReconcile, out var flag) || flag;
    }
}
