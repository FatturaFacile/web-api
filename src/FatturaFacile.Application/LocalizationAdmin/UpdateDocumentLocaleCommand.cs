// <copyright file="UpdateDocumentLocaleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Changes the print language of a draft document.</summary>
/// <param name="Type">The document type.</param>
/// <param name="Id">The document.</param>
/// <param name="Locale">The language.</param>
public sealed record UpdateDocumentLocaleCommand(string Type, Guid Id, string? Locale) : IRequest<DocumentLocaleDto>;
