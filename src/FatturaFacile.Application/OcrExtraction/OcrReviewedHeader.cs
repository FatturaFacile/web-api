// <copyright file="OcrReviewedHeader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The header of a reviewed document.</summary>
/// <param name="Number">The number of the document.</param>
/// <param name="IssueDate">The date of issue.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Currency">The currency, three letters.</param>
/// <param name="QrReference">The reference of the payment slip.</param>
public sealed record OcrReviewedHeader(string? Number, DateOnly? IssueDate, DateOnly? DueDate, string? Currency, string? QrReference);
