// <copyright file="SaveGanacheSpecCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Saves or refreshes the chocolate ganache spec and tempering curve validation for a recipe.
/// </summary>
public sealed record SaveGanacheSpecCommand : IRequest<GelatoSaveGanacheSpecResultDto>
{
    /// <summary>Gets or initializes the recipe identifier.</summary>
    public Guid RecipeId { get; init; }

    /// <summary>Gets or initializes the chocolate type ("dark", "milk", "white"). Defaults to "dark".</summary>
    public Optional<string?> ChocolateType { get; init; }

    /// <summary>Gets or initializes the cocoa butter percentage.</summary>
    public Optional<decimal?> CocoaButterPercent { get; init; }

    /// <summary>Gets or initializes the cocoa mass percentage.</summary>
    public Optional<decimal?> CocoaMassPercent { get; init; }

    /// <summary>Gets or initializes the optional measured tempering curve temperatures.</summary>
    public Optional<GanacheTemperingInput?> Tempering { get; init; }
}
