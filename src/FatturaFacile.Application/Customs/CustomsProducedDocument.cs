// <copyright file="CustomsProducedDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>A document produced with a goods line.</summary>
/// <param name="DocumentType">The type of the document.</param>
/// <param name="Reference">Its reference.</param>
/// <param name="IssueDate">Its date of issue, "yyyy-MM-dd".</param>
public sealed record CustomsProducedDocument(string? DocumentType, string? Reference, string? IssueDate);
