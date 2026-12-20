// <copyright file="PreservationSealFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>A file the seal keeps, with what the archive needs to know about it.</summary>
/// <param name="SourceType">The kind of record the file comes from, one of <see cref="Domain.DocumentTrust.PreservationSourceTypes"/>.</param>
/// <param name="SourceId">The record the file comes from.</param>
/// <param name="FileName">The file name.</param>
/// <param name="MimeType">The type of the content.</param>
/// <param name="Content">The content.</param>
/// <param name="DocumentDate">The date of the document.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="CounterpartName">The counterpart of the document, when it has one.</param>
public sealed record PreservationSealFile(
    string SourceType,
    Guid SourceId,
    string FileName,
    string MimeType,
    ReadOnlyMemory<byte> Content,
    DateOnly? DocumentDate,
    string? DocumentNumber,
    string? CounterpartName);
