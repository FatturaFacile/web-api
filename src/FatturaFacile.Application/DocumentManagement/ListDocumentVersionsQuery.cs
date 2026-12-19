// <copyright file="ListDocumentVersionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the versions of a document, newest first.</summary>
/// <param name="Id">The document.</param>
public sealed record ListDocumentVersionsQuery(Guid Id) : IRequest<IReadOnlyList<DmsDocumentVersionDto>>;
