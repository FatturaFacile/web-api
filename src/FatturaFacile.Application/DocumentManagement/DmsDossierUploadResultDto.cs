// <copyright file="DmsDossierUploadResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>What became of one file sent to a dossier.</summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="Status">"created" when the file became a document, "duplicate" when the same content was already stored.</param>
/// <param name="Document">The new document; empty for a duplicate.</param>
public sealed record DmsDossierUploadResultDto(string FileName, string Status, DmsDocumentDto? Document)
{
    /// <summary>The status of a file that became a document.</summary>
    public const string Created = "created";

    /// <summary>The status of a file that was already stored.</summary>
    public const string Duplicate = "duplicate";
}
