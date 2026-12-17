// <copyright file="ComparedDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>The current file of a document.</summary>
/// <param name="Code">The code.</param>
/// <param name="Title">The title.</param>
/// <param name="Category">The category.</param>
/// <param name="Status">The status.</param>
/// <param name="Version">The version.</param>
/// <param name="FileName">The file name.</param>
/// <param name="ChecksumSha256">The checksum.</param>
public sealed record ComparedDocumentDto(string Code, string Title, string Category, string Status, int Version, string FileName, string ChecksumSha256);
