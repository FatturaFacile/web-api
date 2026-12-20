// <copyright file="SaveOcrDraftCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Saves the review of a job without confirming it.</summary>
/// <param name="Id">The job.</param>
/// <param name="Document">What the reviewer entered so far.</param>
public sealed record SaveOcrDraftCommand(Guid Id, OcrReviewedDocument Document) : ICommand<OcrJobDto>, ITransactionalRequest;
