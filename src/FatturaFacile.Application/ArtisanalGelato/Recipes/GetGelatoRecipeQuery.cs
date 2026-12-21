// <copyright file="GetGelatoRecipeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Retrieves a single balanced gelato recipe with its lines.
/// </summary>
/// <param name="Id">The recipe identifier.</param>
public sealed record GetGelatoRecipeQuery(Guid Id) : IRequest<GelatoRecipeDto>;
