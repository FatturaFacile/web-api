// <copyright file="StoreCustomsDossierDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Attaches a file to a dossier.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="FileName">The name of the uploaded file, or <see langword="null"/> when no file was sent.</param>
/// <param name="Content">The bytes of the file.</param>
/// <param name="DocumentKind">The kind of the document.</param>
public sealed record StoreCustomsDossierDocumentCommand(Guid Id, string? FileName, ReadOnlyMemory<byte> Content, string? DocumentKind)
    : ICommand<CustomsDossierDocumentDto>, ITransactionalRequest
{
    /// <summary>The largest file, in bytes (20 MiB).</summary>
    public const int MaxBytes = 20 * 1024 * 1024;
}
