// <copyright file="GelatoExplosionRecipeNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Recipe node used during recursive recipe explosion.
/// </summary>
/// <param name="IsDefrosted">Whether the recipe itself is marked defrosted.</param>
/// <param name="Lines">The recipe lines.</param>
public sealed record GelatoExplosionRecipeNode(bool IsDefrosted, IReadOnlyList<GelatoExplosionRecipeLineNode> Lines);
