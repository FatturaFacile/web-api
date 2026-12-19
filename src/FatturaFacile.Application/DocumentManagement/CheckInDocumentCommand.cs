// <copyright file="CheckInDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Releases the lock of a document, optionally storing the edited file as its next version.</summary>
/// <param name="Id">The document.</param>
/// <param name="File">The edited file; empty only releases the lock.</param>
/// <param name="Comment">The comment of the new version.</param>
public sealed record CheckInDocumentCommand(Guid Id, DmsUpload? File, string? Comment) : ICommand<DmsDocumentDto>, ITransactionalRequest;
