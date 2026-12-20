// <copyright file="ConfirmOcrExtractionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Confirms the reviewed document of a job.</summary>
/// <param name="Id">The job.</param>
/// <param name="Document">What the reviewer confirmed.</param>
public sealed record ConfirmOcrExtractionCommand(Guid Id, OcrReviewedDocument Document) : ICommand<OcrJobDto>, ITransactionalRequest;
