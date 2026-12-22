// <copyright file="PublishGelatoShowcaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Publishes the active showcase wells and generates a versioned multi-language allergen book.
/// </summary>
public sealed record PublishGelatoShowcaseCommand : IRequest<GelatoShowcaseBookDto>
{
    /// <summary>Gets or initializes the showcase location key.</summary>
    public string LocationKey { get; init; } = "main";

    /// <summary>Gets or initializes the regulatory jurisdiction ("IT" or "CH"). Defaults to "IT".</summary>
    public Optional<string?> Jurisdiction { get; init; }

    /// <summary>Gets or initializes the showcase slot assignments.</summary>
    public Optional<IReadOnlyList<GelatoShowcaseSlotInput>?> Slots { get; init; }
}
