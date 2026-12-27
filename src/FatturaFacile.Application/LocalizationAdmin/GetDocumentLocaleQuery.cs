// <copyright file="GetDocumentLocaleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Reads the print language of a document.</summary>
/// <param name="Type">The document type.</param>
/// <param name="Id">The document.</param>
public sealed record GetDocumentLocaleQuery(string Type, Guid Id) : IRequest<DocumentLocaleDto>;
