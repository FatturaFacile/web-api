// <copyright file="ListExtractionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the extractions of a document, newest first.</summary>
/// <param name="Id">The document.</param>
public sealed record ListExtractionsQuery(Guid Id) : IRequest<IReadOnlyList<DmsExtractionDto>>;
