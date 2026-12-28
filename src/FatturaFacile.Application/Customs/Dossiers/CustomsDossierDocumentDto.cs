// <copyright file="CustomsDossierDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>A file of a dossier; where it is stored is not disclosed.</summary>
public sealed record CustomsDossierDocumentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the dossier.</summary>
    public Guid DossierId { get; init; }

    /// <summary>Gets the kind.</summary>
    public string DocumentKind { get; init; } = string.Empty;

    /// <summary>Gets the file name.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets the SHA-256 of the file.</summary>
    public string Sha256 { get; init; } = string.Empty;

    /// <summary>Gets when the file was attached.</summary>
    public DateTime CreatedAt { get; init; }
}
