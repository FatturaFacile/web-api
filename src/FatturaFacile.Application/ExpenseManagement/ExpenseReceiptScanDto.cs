// <copyright file="ExpenseReceiptScanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The result of the scan of a receipt.</summary>
public sealed record ExpenseReceiptScanDto
{
    /// <summary>Gets the stored receipt.</summary>
    public Guid ReceiptId { get; init; }

    /// <summary>Gets the SHA-256 of the file.</summary>
    public string Sha256 { get; init; } = string.Empty;

    /// <summary>Gets the original name of the file.</summary>
    public string OriginalName { get; init; } = string.Empty;

    /// <summary>Gets the content type of the file.</summary>
    public string MimeType { get; init; } = string.Empty;

    /// <summary>Gets the size of the file.</summary>
    public int SizeBytes { get; init; }

    /// <summary>Gets a value indicating whether the same file was already stored.</summary>
    public bool Duplicate { get; init; }

    /// <summary>Gets the expense lines that already use the file.</summary>
    public IReadOnlyList<Guid> DuplicateLineIds { get; init; } = [];

    /// <summary>Gets where the text came from: "client", "text" or null when there was none.</summary>
    public string? Provider { get; init; }

    /// <summary>Gets the share of the fields that were found, from 0 to 1.</summary>
    public decimal Confidence { get; init; }

    /// <summary>Gets the fields read from the text.</summary>
    public ExpenseReceiptExtraction Extracted { get; init; } = ExpenseReceiptExtraction.Empty;
}
