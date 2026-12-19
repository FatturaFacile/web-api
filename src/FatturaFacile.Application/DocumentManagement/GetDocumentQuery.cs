// <copyright file="GetDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Gets a document with its versions.</summary>
/// <param name="Id">The document.</param>
public sealed record GetDocumentQuery(Guid Id) : IRequest<DmsDocumentDto>;
