// <copyright file="RejectOcrExtractionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Rejects the document of a job.</summary>
/// <param name="Id">The job.</param>
/// <param name="Reason">Why the document is rejected.</param>
public sealed record RejectOcrExtractionCommand(Guid Id, string? Reason) : ICommand<OcrJobDto>, ITransactionalRequest;
