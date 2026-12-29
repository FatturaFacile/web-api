// <copyright file="GetLetterCatalogQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Gets the defaults and templates of a letter.</summary>
/// <param name="Language">The language of the letter.</param>
public sealed record GetLetterCatalogQuery(string? Language) : IRequest<LetterCatalogDto>;
