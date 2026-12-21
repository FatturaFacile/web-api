// <copyright file="StartGelatoLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Lots;

/// <summary>
/// Starts a new pasteurization base lot or churning flavor lot.
/// </summary>
public sealed record StartGelatoLotCommand : ICommand<GelatoLotDto>
{
    /// <summary>Gets or initializes the optional lot code.</summary>
    public Optional<string?> LotCode { get; init; }

    /// <summary>Gets or initializes the lot kind ("base", "flavor").</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets or initializes the production method ("direct", "two_stage").</summary>
    public Optional<string?> Method { get; init; }

    /// <summary>Gets or initializes the optional balanced recipe identifier.</summary>
    public Optional<Guid?> RecipeId { get; init; }

    /// <summary>Gets or initializes the optional parent base lot identifier.</summary>
    public Optional<Guid?> ParentLotId { get; init; }

    /// <summary>Gets or initializes the optional equipment name.</summary>
    public Optional<string?> Equipment { get; init; }

    /// <summary>Gets or initializes the liquid mix weight in grams.</summary>
    public Optional<decimal?> MixWeightGrams { get; init; }

    /// <summary>Gets or initializes the liquid mix volume in liters.</summary>
    public Optional<decimal?> MixVolumeLiters { get; init; }

    /// <summary>Gets or initializes the raw material and parent base lot consumptions.</summary>
    public Optional<IReadOnlyList<GelatoLotConsumptionInput>?> Consumptions { get; init; }
}
