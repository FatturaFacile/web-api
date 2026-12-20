// <copyright file="GebuevDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>A document in the GeBueV manifest of a batch.</summary>
/// <param name="Sequence">The place of the document in the batch.</param>
/// <param name="FileName">The name of the file.</param>
/// <param name="MimeType">The type of the file.</param>
/// <param name="SizeBytes">The size of the file.</param>
/// <param name="Sha256">The SHA-256 of the file.</param>
/// <param name="DocumentDate">The date of the document.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="CounterpartName">The name of the counterpart.</param>
public sealed record GebuevDocumentDto(int Sequence, string FileName, string? MimeType, long SizeBytes, string Sha256, DateOnly? DocumentDate, string? DocumentNumber, string? CounterpartName);
