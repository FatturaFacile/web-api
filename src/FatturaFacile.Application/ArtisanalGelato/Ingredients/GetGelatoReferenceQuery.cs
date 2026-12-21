// <copyright file="GetGelatoReferenceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Ingredients;

/// <summary>
/// Returns the static balancing reference data (categories, allergens, tempering curves, freezing curve temperatures).
/// </summary>
public sealed record GetGelatoReferenceQuery : IRequest<GelatoReferenceDto>;
