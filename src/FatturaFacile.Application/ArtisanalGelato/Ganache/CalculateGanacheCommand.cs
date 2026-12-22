// <copyright file="CalculateGanacheCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Computes the Norrish water activity and shelf life of a ganache formulation.
/// </summary>
public sealed record CalculateGanacheCommand : ICommand<GanacheCalculationDto>
{
    /// <summary>Gets or initializes the optional recipe code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets or initializes the optional batch weight in grams.</summary>
    public Optional<decimal?> BatchWeightGrams { get; init; }

    /// <summary>Gets or initializes the draft ingredient/sub-recipe lines.</summary>
    public Optional<IReadOnlyList<GanacheLineInput>?> Lines { get; init; }

    /// <summary>Gets or initializes the optional chocolate type ("dark", "milk", "white").</summary>
    public Optional<string?> ChocolateType { get; init; }

    /// <summary>Gets or initializes the optional cocoa butter percentage.</summary>
    public Optional<decimal?> CocoaButterPercent { get; init; }

    /// <summary>Gets or initializes the optional cocoa mass percentage.</summary>
    public Optional<decimal?> CocoaMassPercent { get; init; }

    /// <summary>Gets or initializes the optional tempering temperatures.</summary>
    public Optional<GanacheTemperingInput?> Tempering { get; init; }
}
