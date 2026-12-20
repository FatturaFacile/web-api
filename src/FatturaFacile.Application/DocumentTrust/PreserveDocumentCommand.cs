// <copyright file="PreserveDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Hands a document to the preservation and keeps the hash of its current file as proof.</summary>
/// <param name="DocumentType">The kind of document; empty means a document of the document manager.</param>
/// <param name="DocumentId">The document.</param>
public sealed record PreserveDocumentCommand(string? DocumentType, Guid? DocumentId) : ICommand<PreservationRecordDto>, ITransactionalRequest;
