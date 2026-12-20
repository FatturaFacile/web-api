// <copyright file="RerunOcrExtractionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Reads the document of a job again, for instance after the engines were changed.</summary>
/// <param name="Id">The job.</param>
public sealed record RerunOcrExtractionCommand(Guid Id) : ICommand<OcrJobDto>, ITransactionalRequest;
