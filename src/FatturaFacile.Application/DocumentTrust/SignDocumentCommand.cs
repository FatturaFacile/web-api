// <copyright file="SignDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Signs the current file of a document with the driver of the company.</summary>
/// <param name="DocumentType">The kind of document (dms_document); empty means a document of the document manager.</param>
/// <param name="DocumentId">The document.</param>
public sealed record SignDocumentCommand(string? DocumentType, Guid? DocumentId) : ICommand<DocumentSignatureDto>, ITransactionalRequest;
