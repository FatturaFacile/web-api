// <copyright file="RecordGelatoHaccpReadingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Appends HACCP thermal readings to an in-progress lot and re-evaluates its thermal curve.
/// </summary>
public sealed record RecordGelatoHaccpReadingsCommand : ICommand<GelatoLotDto>
{
    /// <summary>Gets or initializes the lot identifier.</summary>
    public Guid LotId { get; init; }

    /// <summary>Gets or initializes the batch of thermal readings to append.</summary>
    public Optional<IReadOnlyList<GelatoHaccpReadingInput>?> Readings { get; init; }
}
