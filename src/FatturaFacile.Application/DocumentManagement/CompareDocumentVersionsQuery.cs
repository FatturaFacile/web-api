// <copyright file="CompareDocumentVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Compares two versions of a document by number.</summary>
/// <param name="Id">The document.</param>
/// <param name="From">The number of the first version.</param>
/// <param name="To">The number of the second version.</param>
public sealed record CompareDocumentVersionsQuery(Guid Id, int? From, int? To) : IRequest<DmsVersionComparisonDto>;
