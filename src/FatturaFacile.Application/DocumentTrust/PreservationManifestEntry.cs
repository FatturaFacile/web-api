// <copyright file="PreservationManifestEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>A document in the manifest of a package.</summary>
/// <param name="Sequence">The position.</param>
/// <param name="FileName">The file name.</param>
/// <param name="MimeType">The MIME type.</param>
/// <param name="Size">The size, in bytes.</param>
/// <param name="Sha256">The SHA-256 of the file.</param>
/// <param name="DocumentType">The type of the document.</param>
/// <param name="DocumentDate">The date of the document.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="CounterpartName">The name of the counterpart.</param>
/// <param name="CounterpartVatNumber">The VAT number of the counterpart.</param>
/// <param name="SourceType">The kind of record the document comes from.</param>
/// <param name="SourceId">The record the document comes from.</param>
public sealed record PreservationManifestEntry(
    int Sequence,
    string FileName,
    string? MimeType,
    long Size,
    string Sha256,
    string? DocumentType,
    DateOnly? DocumentDate,
    string? DocumentNumber,
    string? CounterpartName,
    string? CounterpartVatNumber,
    string SourceType,
    Guid SourceId);
