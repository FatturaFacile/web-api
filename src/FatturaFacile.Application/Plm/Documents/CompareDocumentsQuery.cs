// <copyright file="CompareDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Compares the documents of two revisions.</summary>
/// <param name="FromRevisionId">The older revision.</param>
/// <param name="ToRevisionId">The newer revision.</param>
public sealed record CompareDocumentsQuery(string? FromRevisionId, string? ToRevisionId) : IQuery<DocumentComparisonDto>;
