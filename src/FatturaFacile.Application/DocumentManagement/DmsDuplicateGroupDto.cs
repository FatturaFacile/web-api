// <copyright file="DmsDuplicateGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Documents whose current files have the same content.</summary>
/// <param name="Sha256">The shared SHA-256.</param>
/// <param name="SizeBytes">The size of the file.</param>
/// <param name="Count">The number of documents.</param>
/// <param name="Documents">The documents, oldest first.</param>
public sealed record DmsDuplicateGroupDto(string Sha256, long SizeBytes, int Count, IReadOnlyList<DmsDuplicateDocumentDto> Documents);
