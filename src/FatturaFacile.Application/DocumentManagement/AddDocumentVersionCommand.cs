// <copyright file="AddDocumentVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Stores a file as the next version of a document.</summary>
/// <param name="Id">The document.</param>
/// <param name="File">The file.</param>
/// <param name="Comment">What changed.</param>
public sealed record AddDocumentVersionCommand(Guid Id, DmsUpload? File, string? Comment) : ICommand<DmsDocumentVersionDto>, ITransactionalRequest;
