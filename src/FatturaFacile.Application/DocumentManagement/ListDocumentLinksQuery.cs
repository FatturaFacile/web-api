// <copyright file="ListDocumentLinksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Lists the records a document is linked to.</summary>
/// <param name="Id">The document.</param>
public sealed record ListDocumentLinksQuery(Guid Id) : IRequest<IReadOnlyList<DmsLinkDetailDto>>;
