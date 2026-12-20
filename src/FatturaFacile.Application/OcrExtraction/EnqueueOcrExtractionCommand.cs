// <copyright file="EnqueueOcrExtractionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Queues a document of the document manager for extraction.</summary>
/// <param name="DmsDocumentId">The document.</param>
/// <param name="DocumentCategory">The kind of document; empty means a supplier invoice.</param>
public sealed record EnqueueOcrExtractionCommand(Guid? DmsDocumentId, string? DocumentCategory) : ICommand<OcrJobDto>, ITransactionalRequest;
