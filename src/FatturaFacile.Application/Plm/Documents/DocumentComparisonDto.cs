// <copyright file="DocumentComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>The documents of two revisions, matched by code.</summary>
public sealed record DocumentComparisonDto
{
    /// <summary>Gets the older revision.</summary>
    public Guid From { get; init; }

    /// <summary>Gets the newer revision.</summary>
    public Guid To { get; init; }

    /// <summary>Gets the documents only in the newer revision.</summary>
    public IReadOnlyList<ComparedDocumentDto> Added { get; init; } = [];

    /// <summary>Gets the documents only in the older revision.</summary>
    public IReadOnlyList<ComparedDocumentDto> Removed { get; init; } = [];

    /// <summary>Gets the documents with a different file.</summary>
    public IReadOnlyList<ChangedDocumentDto> Changed { get; init; } = [];

    /// <summary>Gets the documents with the same file.</summary>
    public IReadOnlyList<ComparedDocumentDto> Unchanged { get; init; } = [];
}
