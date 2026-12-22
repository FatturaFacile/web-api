// <copyright file="CloneGelatoRecipeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Recipes;

/// <summary>
/// Clones an existing balanced gelato recipe and its lines under a new code.
/// </summary>
public sealed record CloneGelatoRecipeCommand : IRequest<GelatoRecipeDto>
{
    /// <summary>Gets or initializes the source recipe identifier.</summary>
    public Guid SourceRecipeId { get; init; }

    /// <summary>Gets or initializes the optional new recipe code (defaults to "{source.Code}-COPY").</summary>
    public Optional<string?> Code { get; init; }
}
