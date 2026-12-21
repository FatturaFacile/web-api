// <copyright file="CompleteGelatoLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Completes an in-progress gelato lot after verifying its HACCP thermal curve passed.
/// </summary>
public sealed record CompleteGelatoLotCommand : ICommand<GelatoLotDto>
{
    /// <summary>Gets or initializes the lot identifier.</summary>
    public Guid LotId { get; init; }

    /// <summary>Gets or initializes the finished gelato volume in liters.</summary>
    public Optional<decimal?> GelatoVolumeLiters { get; init; }

    /// <summary>Gets or initializes the finished yield in grams.</summary>
    public Optional<decimal?> YieldGrams { get; init; }

    /// <summary>Gets or initializes the finished yield in tubs.</summary>
    public Optional<int?> YieldTubs { get; init; }

    /// <summary>Gets or initializes the aging duration in minutes.</summary>
    public Optional<int?> AgingMinutes { get; init; }
}
