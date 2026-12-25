// <copyright file="BranchLetterheadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The letterhead of a branch.</summary>
public sealed record BranchLetterheadDto
{
    /// <summary>Gets the header, as HTML.</summary>
    public string HeaderHtml { get; init; } = string.Empty;

    /// <summary>Gets the footer, as HTML.</summary>
    public string FooterHtml { get; init; } = string.Empty;

    /// <summary>Gets the language of the documents.</summary>
    public string Language { get; init; } = string.Empty;

    /// <summary>Gets the QR-IBAN (Switzerland only).</summary>
    public string? QrIban { get; init; }

    /// <summary>Gets the bank account of the payments.</summary>
    public Guid? BankAccountId { get; init; }

    /// <summary>Gets the registry numbers of the jurisdiction.</summary>
    public IReadOnlyDictionary<string, string?> Registry { get; init; } = new Dictionary<string, string?>(StringComparer.Ordinal);
}
